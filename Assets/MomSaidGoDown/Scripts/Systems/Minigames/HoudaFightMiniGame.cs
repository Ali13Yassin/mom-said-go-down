using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 12 — «حودة السايس – راوند ١» (V2: Exclusively 2D Full-Screen Arcade Fighter!)
    /// - Full-screen 1920x1080 2D stage with dynamic camera pan, hit-zoom, screen shake, and 60ms hitstop
    /// - Uses all 10 poses for both Boy (player.png + player_extra.png) and Houda (houda.png + houda_extra.png)
    /// - Uses hand-drawn fight_props.png (Traffic Cone, Sonic Whistle Wave, Spinning Shibshib, 1-EGP Coin!)
    /// - Real 2D fighting gameplay: free left/right movement, dash, jump, crouch, 3-hit melee combo,
    ///   Heavy guard-breaker, Block + slow-mo Flash Parry, Super Shibshib finisher, and 2D coin explosion K.O.!
    /// </summary>
    public static class HoudaFightMiniGame
    {
        const float SheetW = 2688f, SheetH = 1512f;

        // Sheet 1 (player.png / houda.png)
        static readonly Vector2[] PlayerBase = { new(95, 535), new(602, 1032), new(1032, 1614), new(1614, 2124), new(2178, 2618) };
        const float PB_Top = 398f, PB_Bot = 1152f;
        // Sheet 2 (player_extra.png): 0 Run, 1 Block, 2 Crouch, 3 Hurt, 4 Shibshib Super
        static readonly Vector2[] PlayerExtra = { new(100, 600), new(650, 1072), new(1132, 1562), new(1605, 2098), new(2098, 2595) };
        const float PE_Top = 314f, PE_Bot = 1150f;

        // Sheet 1 (houda.png)
        static readonly Vector2[] HoudaBase = { new(82, 522), new(582, 1022), new(1064, 1640), new(1642, 2170), new(2168, 2608) };
        const float HB_Top = 420f, HB_Bot = 1152f;
        // Sheet 2 (houda_extra.png): 0 Walk, 1 Block, 2 Whistle Blast, 3 Cone Throw, 4 Hurt
        static readonly Vector2[] HoudaExtra = { new(82, 544), new(580, 1005), new(1072, 1580), new(1580, 2050), new(2050, 2616) };
        const float HE_Top = 445f, HE_Bot = 1152f;

        // fight_props.png: 0 Traffic Cone, 1 Sonic Whistle Wave, 2 Spinning Shibshib, 3 1-EGP Coin
        static readonly Vector2[] PropSpans = { new(60, 675), new(718, 1335), new(1410, 1975), new(2100, 2578) };
        const float Pr_Top = 430f, Pr_Bot = 1045f;

        class ActiveProj
        {
            public bool fromPlayer;
            public int propIdx; // 0 cone, 1 whistle, 2 shibshib
            public float x, y, vx, damage;
            public RectTransform rt;
            public RawImage raw;
        }

        static void SetSpritePose(RawImage img, Texture2D baseTex, Texture2D extraTex, int poseIndex,
            Vector2[] baseSpans, float bTop, float bBot, Vector2[] extraSpans, float eTop, float eBot,
            float heightPx, bool flipX)
        {
            if (img == null) return;
            bool useExtra = poseIndex >= 5 && extraTex != null;
            Texture2D tex = useExtra ? extraTex : baseTex;
            if (tex == null) return;

            int idx = useExtra ? Mathf.Clamp(poseIndex - 5, 0, extraSpans.Length - 1) : Mathf.Clamp(poseIndex % 5, 0, baseSpans.Length - 1);
            Vector2 span = useExtra ? extraSpans[idx] : baseSpans[idx];
            float yTop = useExtra ? eTop : bTop;
            float yBot = useExtra ? eBot : bBot;

            img.texture = tex;
            float u = span.x / SheetW;
            float w = (span.y - span.x) / SheetW;
            float v = (SheetH - yBot) / SheetH;
            float h = (yBot - yTop) / SheetH;
            img.uvRect = new Rect(u, v, w, h);
            float aspect = (span.y - span.x) / (yBot - yTop);
            img.rectTransform.sizeDelta = new Vector2(heightPx * aspect, heightPx);
            img.rectTransform.localScale = new Vector3(flipX ? -1f : 1f, 1f, 1f);
        }

        static void SetPropSlice(RawImage img, Texture2D propsTex, int idx, float heightPx, bool flipX)
        {
            if (img == null || propsTex == null) return;
            idx = Mathf.Clamp(idx, 0, PropSpans.Length - 1);
            var span = PropSpans[idx];
            img.texture = propsTex;
            img.uvRect = new Rect(span.x / SheetW, (SheetH - Pr_Bot) / SheetH, (span.y - span.x) / SheetW, (Pr_Bot - Pr_Top) / SheetH);
            float aspect = (span.y - span.x) / (Pr_Bot - Pr_Top);
            img.rectTransform.sizeDelta = new Vector2(heightPx * aspect, heightPx);
            img.rectTransform.localScale = new Vector3(flipX ? -1f : 1f, 1f, 1f);
        }

        public static void Launch(Action onWin = null)
        {
            if (ModeSwitchManager.Instance == null || ModeSwitchManager.Instance.Active) return;
            AudioManager.PushMusic("music_fight");
            ModeSwitchManager.Instance.Run2D("راوند ١ — فاييييت!!", ModeSwitchStyle.RoundFight,
                root => FightRoutine(root, onWin),
                onComplete: () => AudioManager.PopMusic());
        }

        static IEnumerator FightRoutine(RectTransform parent, Action onWin)
        {
            var arenaTex = ModeSwitchManager.LoadTexture("houda_fight", "arena");
            var pBase = ModeSwitchManager.LoadTexture("houda_fight", "player");
            var pExtra = ModeSwitchManager.LoadTexture("houda_fight", "player_extra");
            var hBase = ModeSwitchManager.LoadTexture("houda_fight", "houda");
            var hExtra = ModeSwitchManager.LoadTexture("houda_fight", "houda_extra");
            var propsTex = ModeSwitchManager.LoadTexture("houda_fight", "fight_props");

            // ---- 1. FULL-SCREEN 1920x1080 2D Stage with dynamic camera container!
            var viewport = UIKit.Stretch(UIKit.Rect(parent, "FightViewport"));
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var vpImg = viewport.gameObject.AddComponent<Image>();
            vpImg.color = Color.black;

            var camLayer = UIKit.Rect(viewport, "CameraLayer");
            UIKit.Place(camLayer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2240, 1260));

            if (arenaTex != null)
            {
                var bgRt = UIKit.Stretch(UIKit.Rect(camLayer, "ArenaBG"));
                var bgRaw = bgRt.gameObject.AddComponent<RawImage>();
                bgRaw.texture = arenaTex;
                bgRaw.raycastTarget = false;
            }
            else
            {
                var bg = UIKit.Panel(camLayer, "FallbackBG", Pal.H("#241236"), false);
                UIKit.Stretch(bg.rectTransform);
            }

            // Ground shadows under fighters
            Image MakeShadow(string name)
            {
                var sh = UIKit.Panel(camLayer, name, new Color(0f, 0f, 0f, 0.48f), false);
                sh.sprite = UIKit.Circle; sh.type = Image.Type.Simple;
                UIKit.Place(sh.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0, 155), new Vector2(240, 44));
                return sh;
            }
            var hShadow = MakeShadow("HoudaShadow");
            var pShadow = MakeShadow("PlayerShadow");

            // Fighter containers
            var houdaRt = UIKit.Rect(camLayer, "Houda");
            UIKit.Place(houdaRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-380f, 140f), new Vector2(300, 440));
            var houdaRaw = houdaRt.gameObject.AddComponent<RawImage>();
            houdaRaw.raycastTarget = false;

            var playerRt = UIKit.Rect(camLayer, "Player");
            UIKit.Place(playerRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(380f, 140f), new Vector2(300, 440));
            var playerRaw = playerRt.gameObject.AddComponent<RawImage>();
            playerRaw.raycastTarget = false;

            var projLayer = UIKit.Stretch(UIKit.Rect(camLayer, "ProjLayer"));
            var fxLayer = UIKit.Stretch(UIKit.Rect(camLayer, "FxLayer"));

            // ---- 2. Arcade HUD (Health Bars, Super Meter, Combo Counter, Controls)
            Image MakeHpBar(float xAnchor, Vector2 pivot, Color fillCol, string name, out Image barFill)
            {
                var frame = UIKit.Bordered(parent, "HP_" + name, UIKit.Dark, UIKit.Gold, 5f);
                UIKit.Place(frame.rectTransform, new Vector2(xAnchor, 1f), pivot, new Vector2(xAnchor < 0.5f ? 42 : -42, -32), new Vector2(680, 56));
                barFill = UIKit.Panel(frame.transform, "Fill", fillCol);
                barFill.rectTransform.anchorMin = Vector2.zero; barFill.rectTransform.anchorMax = Vector2.one;
                barFill.rectTransform.offsetMin = new Vector2(5, 5); barFill.rectTransform.offsetMax = new Vector2(-5, -5);
                var lbl = UIKit.Label(frame.transform, name, 30, Color.white, TextAnchor.MiddleCenter, true, true);
                UIKit.Stretch((RectTransform)lbl.transform);
                return frame;
            }
            MakeHpBar(0f, new Vector2(0f, 1f), UIKit.Red, "حودة السايس", out var houdaHpFill);
            MakeHpBar(1f, new Vector2(1f, 1f), UIKit.Green, "إنت", out var playerHpFill);

            // Player Super Meter («شريط الشبشب!») under Player HP bar
            var superFrame = UIKit.Bordered(parent, "SuperBar", UIKit.Dark, UIKit.Cream, 3f);
            UIKit.Place(superFrame.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-42, -98), new Vector2(440, 32));
            var superFill = UIKit.Panel(superFrame.transform, "Fill", UIKit.Gold);
            superFill.rectTransform.anchorMin = Vector2.zero; superFill.rectTransform.anchorMax = new Vector2(0.01f, 1f);
            superFill.rectTransform.offsetMin = new Vector2(3, 3); superFill.rectTransform.offsetMax = new Vector2(-3, -3);
            var superLbl = UIKit.Label(superFrame.transform, "سوبر الشبشب", 19, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)superLbl.transform);

            var vs = UIKit.Label(parent, "VS", 64, UIKit.Gold, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)vs.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(180, 80));

            var comboLbl = UIKit.Label(parent, "", 48, UIKit.Gold, TextAnchor.MiddleRight, true, true);
            UIKit.Place((RectTransform)comboLbl.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-48, -162), new Vector2(420, 64));

            // Clear bottom controls strip
            string controls = $"حركة {GameInput.Glyph("move")}  |  نُط {GameInput.Glyph("jump")}  |  خفيف [X/J]  |  قوي (يكسر الصد) [Y/K]  |  صد/بارّي {GameInput.Glyph("guard")}  |  سوبر {GameInput.Glyph("special")}";
            var ctrlBg = UIKit.Bordered(parent, "Controls", new Color(0.08f, 0.06f, 0.12f, 0.88f), UIKit.Gold, 3f);
            UIKit.Place(ctrlBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(1740, 48));
            var ctrlLbl = UIKit.Label(ctrlBg.transform, controls, 22, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)ctrlLbl.transform);

            // ---- 3. Fighting State Variables
            float pHp = 100f, hHp = 120f, pSuper = 30f;
            float pX = 360f, pY = 0f, pVx = 0f, pVy = 0f;
            float hX = -360f, hY = 0f, hVx = 0f, hVy = 0f;
            int pPose = 0, hPose = 0;
            float pStateT = 0f, hStateT = 0f, pHitstop = 0f, shake = 0f, camZoom = 1f;
            float pAtkCd = 0f, pParryWin = 0f, pDashCd = 0f, hStunT = 0f, hBlockT = 0f;
            int pCombo = 0, pLightSpam = 0;
            float pComboDecay = 0f;
            float hThinkT = 0.7f, hWindupT = 0f;
            int hNextMove = 0; // 0 melee punch, 1 melee kick, 2 whistle wave, 3 cone throw
            var projs = new List<ActiveProj>();

            void SpawnProj(bool fromPlayer, int propIdx, float x, float y, float vx, float dmg, float height)
            {
                var rt = UIKit.Rect(projLayer, "Proj_" + propIdx);
                UIKit.Place(rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(x, 140f + y), new Vector2(height, height));
                var raw = rt.gameObject.AddComponent<RawImage>();
                raw.raycastTarget = false;
                if (propsTex != null) SetPropSlice(raw, propsTex, propIdx, height, vx < 0f);
                else { raw.color = propIdx == 1 ? Pal.H("#00E5FF") : propIdx == 2 ? UIKit.Gold : Pal.H("#FF6D00"); }
                projs.Add(new ActiveProj { fromPlayer = fromPlayer, propIdx = propIdx, x = x, y = y, vx = vx, damage = dmg, rt = rt, raw = raw });
            }

            // ---- 4. Main 2D Fighting Loop
            while (pHp > 0f && hHp > 0f)
            {
                float dt = Time.unscaledDeltaTime;
                if (pHitstop > 0f)
                {
                    pHitstop -= dt;
                    // Micro-shake during hitstop for crisp arcade punch
                    camLayer.anchoredPosition = new Vector2(UnityEngine.Random.Range(-12f, 12f), UnityEngine.Random.Range(-10f, 10f));
                    yield return null;
                    continue;
                }

                // Cooldowns
                if (pStateT > 0f) pStateT -= dt;
                if (hStateT > 0f) hStateT -= dt;
                if (pAtkCd > 0f) pAtkCd -= dt;
                if (pParryWin > 0f) pParryWin -= dt;
                if (pDashCd > 0f) pDashCd -= dt;
                if (hStunT > 0f) hStunT -= dt;
                if (hBlockT > 0f) hBlockT -= dt;
                if (pComboDecay > 0f) { pComboDecay -= dt; if (pComboDecay <= 0f) { pCombo = 0; comboLbl.Set(""); } }

                bool playerOnRight = pX >= hX;
                float dist = Mathf.Abs(pX - hX);

                // ---- Player Input & Movement
                Vector2 move = GameInput.Move;
                bool crouching = move.y < -0.55f && pY <= 1f && pStateT <= 0f;
                bool guardHeld = GameInput.LeftTrigger > 0.35f || GameInput.LeftBumperPressed;
                if (GameInput.LeftBumperPressed) pParryWin = 0.22f;

                if (pStateT <= 0f)
                {
                    if (!crouching && !guardHeld)
                    {
                        float speed = 560f;
                        if (GameInput.Run && pDashCd <= 0f && Mathf.Abs(move.x) > 0.3f)
                        {
                            pVx = Mathf.Sign(move.x) * 1150f;
                            pDashCd = 0.45f;
                            AudioManager.Play("whoosh", 0.45f, 1.35f);
                        }
                        pX += move.x * speed * dt;
                    }
                    if (GameInput.JumpPressed && pY <= 1f)
                    {
                        pVy = 1120f;
                        AudioManager.Play("jump", 0.6f);
                    }
                }

                // Player Attacks (Light Combo, Heavy Guard-Break, Super Shibshib!)
                bool lightBtn = GameInput.LightAttackPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                bool heavyBtn = GameInput.HeavyAttackPressed || GameInput.MouseRightDown;
                bool superBtn = GameInput.RightBumperPressed && pSuper >= 100f;

                if (pAtkCd <= 0f && pStateT <= 0.05f)
                {
                    if (superBtn)
                    {
                        pSuper = 0f;
                        pPose = 9; // Shibshib Super!
                        pStateT = 0.48f; pAtkCd = 0.55f;
                        camZoom = 1.14f; shake = 0.35f;
                        float dir = playerOnRight ? -1f : 1f;
                        SpawnProj(true, 2, pX + dir * 90f, pY + 180f, dir * 1050f, 38f, 165f);
                        AudioManager.Play("whoosh", 0.95f, 0.85f);
                        GameInput.Rumble(0.55f, 0.85f, 0.24f);
                        UIManager.ComicPop("ضربة الشبشب القاضية!!", UIKit.Gold);
                    }
                    else if (lightBtn || heavyBtn)
                    {
                        bool isHeavy = heavyBtn;
                        pPose = isHeavy ? 3 : ((pCombo % 2 == 0) ? 2 : 3);
                        pStateT = isHeavy ? 0.34f : 0.22f;
                        pAtkCd = isHeavy ? 0.42f : 0.24f;
                        float reach = isHeavy ? 300f : 255f;
                        float dir = playerOnRight ? -1f : 1f;
                        pVx += dir * (isHeavy ? 420f : 200f);
                        AudioManager.Play("whoosh", 0.55f, isHeavy ? 0.9f : 1.25f);

                        if (dist < reach && Mathf.Abs(pY - hY) < 160f)
                        {
                            bool houdaBlocked = hBlockT > 0f && hStunT <= 0f && !isHeavy;
                            if (houdaBlocked)
                            {
                                hHp = Mathf.Max(1f, hHp - 3f);
                                hVx += dir * 180f;
                                AudioManager.Play("clunk", 0.7f);
                                UIManager.ComicPop("صدّها! اكسر صدّه بـ [Y/K]!", UIKit.Teal);
                            }
                            else
                            {
                                float dmg = isHeavy ? 18f : 10f;
                                if (hBlockT > 0f && isHeavy) { dmg = 22f; hBlockT = 0f; hStunT = 0.75f; UIManager.ComicPop("كسر الصد!! طاخ!", UIKit.Gold); }
                                else UIManager.ComicPop(isHeavy ? "بوووم!!" : "طاخ!", isHeavy ? UIKit.Gold : UIKit.Cream);

                                hHp = Mathf.Max(0f, hHp - dmg);
                                hPose = 9; hStateT = isHeavy ? 0.38f : 0.24f;
                                hVx = dir * (isHeavy ? 620f : 320f);
                                houdaRaw.color = new Color(1f, 0.35f, 0.35f, 1f);
                                pHitstop = isHeavy ? 0.085f : 0.055f;
                                shake = isHeavy ? 0.25f : 0.12f;
                                camZoom = isHeavy ? 1.08f : 1.03f;
                                pCombo++; pComboDecay = 2.0f;
                                comboLbl.Set(pCombo >= 2 ? pCombo + " HIT COMBO!!" : "");
                                pSuper = Mathf.Min(100f, pSuper + (isHeavy ? 22f : 16f));
                                pLightSpam = isHeavy ? 0 : pLightSpam + 1;
                                if (pLightSpam >= 3) { hBlockT = 1.1f; pLightSpam = 0; }
                                AudioManager.Play("hit", 0.9f, isHeavy ? 0.85f : 1.15f);
                                GameInput.Rumble(isHeavy ? 0.55f : 0.25f, isHeavy ? 0.8f : 0.45f, 0.12f);
                            }
                        }
                    }
                }

                // ---- Houda Reactive Fighting AI
                float hDir = playerOnRight ? 1f : -1f;
                if (hStunT > 0f)
                {
                    hPose = 9;
                }
                else if (hBlockT > 0f)
                {
                    hPose = 6;
                }
                else if (hWindupT > 0f)
                {
                    hWindupT -= dt;
                    if (hWindupT <= 0f)
                    {
                        if (hNextMove <= 1) // Melee punch / kick
                        {
                            hPose = hNextMove == 0 ? 2 : 3;
                            hStateT = 0.36f;
                            hVx = hDir * 440f;
                            if (dist < 260f && Mathf.Abs(pY - hY) < 140f)
                                ApplyHitToPlayer(14f, hDir * 480f, guardHeld, pParryWin > 0f, ref pHp, ref pSuper, ref pPose, ref pStateT, ref pVx, ref hStunT, ref pHitstop, ref shake, playerRaw);
                        }
                        else if (hNextMove == 2) // Whistle Sonic Wave
                        {
                            hPose = 7; hStateT = 0.45f;
                            SpawnProj(false, 1, hX + hDir * 110f, 185f, hDir * 720f, 15f, 140f);
                            AudioManager.Play("honk", 0.8f, 1.35f);
                        }
                        else // Flying Traffic Cone (high arc — crouch or parry!)
                        {
                            hPose = 8; hStateT = 0.45f;
                            SpawnProj(false, 0, hX + hDir * 110f, 255f, hDir * 790f, 16f, 130f);
                            AudioManager.Play("whoosh", 0.8f, 0.85f);
                        }
                        hThinkT = UnityEngine.Random.Range(0.75f, 1.25f);
                    }
                }
                else if (hStateT <= 0f)
                {
                    hThinkT -= dt;
                    // Approach / footsies movement
                    if (dist > 340f) { hX += hDir * 310f * dt; hPose = 5; }
                    else if (dist < 170f) { hX -= hDir * 180f * dt; hPose = 5; }
                    else { hPose = (Time.unscaledTime % 0.7f < 0.35f) ? 0 : 1; }

                    if (hThinkT <= 0f)
                    {
                        if (dist < 270f) hNextMove = UnityEngine.Random.value < 0.65f ? 0 : 1;
                        else hNextMove = UnityEngine.Random.value < 0.5f ? 2 : 3;
                        hWindupT = 0.34f;
                        houdaRaw.color = UIKit.Gold; // clear visual telegraph flash!
                        AudioManager.Play("notify", 0.45f, 1.4f);
                    }
                }

                // ---- Physics & Bounds
                pVy -= 2900f * dt; pY = Mathf.Max(0f, pY + pVy * dt); if (pY <= 0f && pVy < 0f) pVy = 0f;
                pX = Mathf.Clamp(pX + pVx * dt, -760f, 760f); pVx = Mathf.Lerp(pVx, 0f, dt * 11f);
                hX = Mathf.Clamp(hX + hVx * dt, -760f, 760f); hVx = Mathf.Lerp(hVx, 0f, dt * 11f);

                // ---- Update Projectiles (Cones, Sonic Whistles, Shibshib Super!)
                for (int i = projs.Count - 1; i >= 0; i--)
                {
                    var pr = projs[i];
                    pr.x += pr.vx * dt;
                    pr.rt.anchoredPosition = new Vector2(pr.x, 140f + pr.y);
                    if (pr.propIdx == 2) pr.rt.Rotate(0, 0, -720f * dt);

                    bool remove = Mathf.Abs(pr.x) > 1050f;
                    if (!remove && pr.fromPlayer)
                    {
                        if (Mathf.Abs(pr.x - hX) < 120f)
                        {
                            hHp = Mathf.Max(0f, hHp - pr.damage);
                            hPose = 9; hStateT = 0.55f; hVx = Mathf.Sign(pr.vx) * 760f;
                            houdaRaw.color = new Color(1f, 0.3f, 0.3f, 1f);
                            pHitstop = 0.11f; shake = 0.4f; camZoom = 1.15f;
                            AudioManager.Play("hit", 1f, 0.8f);
                            GameInput.Rumble(0.7f, 0.9f, 0.25f);
                            remove = true;
                        }
                    }
                    else if (!remove && !pr.fromPlayer)
                    {
                        if (Mathf.Abs(pr.x - pX) < 105f)
                        {
                            bool duckedCone = pr.propIdx == 0 && crouching;
                            bool jumpedWave = pr.propIdx == 1 && pY > 115f;
                            if (duckedCone || jumpedWave)
                            {
                                pSuper = Mathf.Min(100f, pSuper + 14f);
                                UIManager.ComicPop("تفادي نظيف! +سوبر", UIKit.Green);
                                remove = true;
                            }
                            else if (pParryWin > 0f)
                            {
                                // FLASH PARRY reflects the projectile right back at Houda!
                                pr.fromPlayer = true;
                                pr.vx = -pr.vx * 1.35f;
                                pr.damage = 22f;
                                SetPropSlice(pr.raw, propsTex, pr.propIdx, 145f, pr.vx < 0f);
                                pHitstop = 0.09f; pSuper = Mathf.Min(100f, pSuper + 25f);
                                AudioManager.Play("ding", 0.95f, 1.4f);
                                GameInput.Rumble(0.4f, 0.85f, 0.18f);
                                UIManager.ComicPop("FLASH PARRY!!", Pal.H("#00E5FF"));
                            }
                            else
                            {
                                ApplyHitToPlayer(pr.damage, Mathf.Sign(pr.vx) * 420f, guardHeld, false, ref pHp, ref pSuper, ref pPose, ref pStateT, ref pVx, ref hStunT, ref pHitstop, ref shake, playerRaw);
                                remove = true;
                            }
                        }
                    }
                    if (remove) { UnityEngine.Object.Destroy(pr.rt.gameObject); projs.RemoveAt(i); }
                }

                // ---- Update Fighter Sprites, Facing & Shadows
                if (pStateT <= 0f)
                {
                    if (guardHeld) pPose = 6;
                    else if (crouching) pPose = 7;
                    else if (pY > 10f) pPose = 3;
                    else if (Mathf.Abs(move.x) > 0.15f) pPose = 5;
                    else pPose = (Time.unscaledTime % 0.65f < 0.32f) ? 0 : 1;
                }

                playerRt.anchoredPosition = new Vector2(pX, 140f + pY);
                houdaRt.anchoredPosition = new Vector2(hX, 140f + hY);
                pShadow.rectTransform.anchoredPosition = new Vector2(pX, 155f);
                hShadow.rectTransform.anchoredPosition = new Vector2(hX, 155f);

                // Player base sheet faces LEFT (so flipX = !playerOnRight); Houda base sheet faces RIGHT (so flipX = !playerOnRight)
                SetSpritePose(playerRaw, pBase, pExtra, pPose, PlayerBase, PB_Top, PB_Bot, PlayerExtra, PE_Top, PE_Bot, crouching ? 350f : 430f, flipX: !playerOnRight);
                SetSpritePose(houdaRaw, hBase, hExtra, hPose, HoudaBase, HB_Top, HB_Bot, HoudaExtra, HE_Top, HE_Bot, 440f, flipX: !playerOnRight);
                playerRaw.color = Color.Lerp(playerRaw.color, Color.white, dt * 9f);
                houdaRaw.color = Color.Lerp(houdaRaw.color, Color.white, dt * 9f);

                // ---- Dynamic 2D Camera Pan, Zoom & Shake!
                float midX = Mathf.Clamp((pX + hX) * 0.25f, -150f, 150f);
                camZoom = Mathf.Lerp(camZoom, 1.0f, dt * 5f);
                Vector2 shakeOff = Vector2.zero;
                if (shake > 0f) { shake = Mathf.Max(0f, shake - dt); shakeOff = UnityEngine.Random.insideUnitCircle * (shake * 42f); }
                camLayer.anchoredPosition = Vector2.Lerp(camLayer.anchoredPosition, new Vector2(-midX, 0f), dt * 7f) + shakeOff;
                camLayer.localScale = Vector3.one * camZoom;

                // ---- Update Bars
                playerHpFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(pHp / 100f), 1f);
                houdaHpFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(hHp / 120f), 1f);
                superFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(pSuper / 100f), 1f);
                superFill.color = pSuper >= 100f ? Color.Lerp(UIKit.Gold, Color.white, Mathf.PingPong(Time.unscaledTime * 8f, 1f)) : Pal.H("#00ACC1");
                superLbl.Set(pSuper >= 100f ? $"سوبر الشبشب جاهز! {GameInput.Glyph("special")}" : "سوبر الشبشب");

                yield return null;
            }

            // ---- 5. K.O. Finale + 2D Scott Pilgrim 1-EGP Coin Shower!
            bool won = hHp <= 0f;
            if (won)
            {
                SetSpritePose(playerRaw, pBase, pExtra, 4, PlayerBase, PB_Top, PB_Bot, PlayerExtra, PE_Top, PE_Bot, 450f, flipX: pX < hX);
                SetSpritePose(houdaRaw, hBase, hExtra, 9, HoudaBase, HB_Top, HB_Bot, HoudaExtra, HE_Top, HE_Bot, 420f, flipX: pX < hX);
                AudioManager.Play("success");
                GameInput.Rumble(0.65f, 0.95f, 0.35f);
                UIManager.ComicPop("K.O.!! الباشا الصغير!", UIKit.Gold);
                GameManager.Instance.Run.sideQuestsDone++;
                MoneyManager.AddScore(2500, "K.O.!");
                yield return CoinShower2D(fxLayer, propsTex, new Vector2(hX, 340f), 22);
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail");
                TimerManager.Instance?.Penalty(15f);
                UIManager.ComicPop("حودة كسب... حاول تاني!", UIKit.Red);
                yield return new WaitForSecondsRealtime(1.0f);
            }
        }

        static void ApplyHitToPlayer(float dmg, float knockVx, bool blocking, bool parry,
            ref float pHp, ref float pSuper, ref int pPose, ref float pStateT, ref float pVx,
            ref float hStunT, ref float hitstop, ref float shake, RawImage playerRaw)
        {
            if (parry)
            {
                hStunT = 1.15f;
                pSuper = Mathf.Min(100f, pSuper + 28f);
                hitstop = 0.09f;
                AudioManager.Play("ding", 0.95f, 1.4f);
                GameInput.Rumble(0.35f, 0.8f, 0.16f);
                UIManager.ComicPop("FLASH PARRY!!", Pal.H("#00E5FF"));
                return;
            }
            if (blocking)
            {
                pHp = Mathf.Max(1f, pHp - dmg * 0.25f);
                pVx = knockVx * 0.4f;
                pPose = 6; pStateT = 0.16f;
                AudioManager.Play("clunk", 0.7f);
                UIManager.ComicPop("صدّ!", UIKit.Teal);
                return;
            }
            pHp = Mathf.Max(0f, pHp - dmg);
            pPose = 8; pStateT = 0.28f;
            pVx = knockVx;
            hitstop = 0.06f; shake = 0.22f;
            playerRaw.color = new Color(1f, 0.35f, 0.35f, 1f);
            AudioManager.Play("hit", 0.9f);
            GameInput.Rumble(0.55f, 0.45f, 0.2f);
            UIManager.ComicPop("طاخ!", UIKit.Red);
        }

        /// <summary>Scott Pilgrim-style 2D bouncing 1-EGP coin burst right inside the arena on K.O.!</summary>
        static IEnumerator CoinShower2D(RectTransform fxLayer, Texture2D propsTex, Vector2 origin, int count)
        {
            var rts = new RectTransform[count];
            var pos = new Vector2[count];
            var vel = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                var rt = UIKit.Rect(fxLayer, "Coin2D_" + i);
                UIKit.Place(rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), origin, new Vector2(72, 72));
                var raw = rt.gameObject.AddComponent<RawImage>();
                raw.raycastTarget = false;
                if (propsTex != null) SetPropSlice(raw, propsTex, 3, 72f, false);
                else raw.color = UIKit.Gold;
                rts[i] = rt;
                pos[i] = origin;
                vel[i] = new Vector2(UnityEngine.Random.Range(-520f, 520f), UnityEngine.Random.Range(480f, 960f));
            }
            for (float t = 0f; t < 1.25f; t += Time.unscaledDeltaTime)
            {
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < count; i++)
                {
                    vel[i].y -= 2100f * dt;
                    pos[i] += vel[i] * dt;
                    if (pos[i].y < 145f) { pos[i].y = 145f; vel[i].y = Mathf.Abs(vel[i].y) * 0.45f; vel[i].x *= 0.8f; }
                    rts[i].anchoredPosition = pos[i];
                    rts[i].Rotate(0, 0, 360f * dt);
                }
                yield return null;
            }
        }
    }
}
