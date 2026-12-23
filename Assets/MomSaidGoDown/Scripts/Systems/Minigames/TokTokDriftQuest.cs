using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 2 — «دريفت التوك توك والمراية» (Bumper-Scrape Intro Cutscene + Authentic Egyptian Farah Sha'bi Chase!)
    /// - Visual 3-second intro animation: 3D Captain Sika + 3D Player ride in the blue Tok-Tok holding a giant mirror ->
    ///   Rival Red Tok-Tok swerves alongside and PHYSICALLY SCRAPES THE BUMPER with sparks -> both blast into the Farah!
    /// - Authentic Egyptian Farah Sha'bi environment modeled after real street weddings:
    ///   Red-and-yellow striped Siwan/Khayamiya stage skirts & canopies, blue/white/gold draped curtains, vertical LED
    ///   fairy-light strands, silver metal lighting trusses with purple/cyan spotlights, raised wooden stages with a
    ///   3D singer, tabla drummers, cameraman, and cheering dancing crowds on both sides!
    /// </summary>
    public static class TokTokDriftQuest
    {
        static readonly Vector3 SetpieceOrigin = new Vector3(900f, 0f, -300f);

        public static void Launch(Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            AudioManager.PushMusic("music_wedding");
            CinematicQTE.Instance.RunSequence(qte => DriftRoutine(qte, onWin), onComplete: () => AudioManager.PopMusic());
        }

        static IEnumerator DriftRoutine(CinematicQTE qte, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            Vector3 savedPos = player.transform.position;
            float savedYaw = player.transform.eulerAngles.y;
            if (camCtrl != null) camCtrl.enabled = false;

            // ---- 1. Build Authentic Egyptian Farah Sha'bi Street Wedding Tunnel at (900, 0, -300)
            var root = new GameObject("Setpiece_TokTokDrift").transform;
            root.position = SetpieceOrigin;

            // Play amb_wedding starting from the middle of the song (wedding already in full swing!)
            var wedClip = Resources.Load<AudioClip>("Audio/amb_wedding");
            if (wedClip != null)
            {
                var wedSrc = root.gameObject.AddComponent<AudioSource>();
                wedSrc.clip = wedClip;
                wedSrc.loop = true;
                wedSrc.spatialBlend = 0f;
                wedSrc.volume = 0.34f * SaveManager.Settings.sfx;
                if (wedClip.length > 1f) wedSrc.time = wedClip.length * 0.5f;
                wedSrc.Play();
            }

            var roadMat = MaterialLibrary.Get(Pal.H("#221E2C"), 0.45f);
            var woodStage = MaterialLibrary.Get(Pal.H("#6D4C41"), 0.25f);
            var siwanRed = MaterialLibrary.Get(Pal.H("#D32F2F"), 0.2f);
            var siwanYellow = MaterialLibrary.Get(Pal.H("#FBC02D"), 0.2f);
            var curtainBlue = MaterialLibrary.Get(Pal.H("#1E88E5"), 0.2f);
            var curtainGold = MaterialLibrary.Get(Pal.H("#FFD54F"), 0.25f);
            var trussSilver = MaterialLibrary.Get(Pal.H("#CFD8DC"), 0.8f);
            var fairyLight = MaterialLibrary.Emissive(Pal.H("#FFF59D"), 2.1f);
            var spotPurple = MaterialLibrary.Emissive(Pal.H("#D500F9"), 2.2f);
            var spotCyan = MaterialLibrary.Emissive(Pal.H("#00E5FF"), 2.2f);
            var spotPink = MaterialLibrary.Emissive(Pal.H("#FF1744"), 2.1f);
            var mirrorMat = MaterialLibrary.Emissive(Pal.H("#E0F7FA"), 1.35f);

            WorldKit.Box(root, "Road", new Vector3(0, -0.25f, 45f), new Vector3(15f, 0.5f, 150f), roadMat, false);

            // Scrolling Authentic Farah Sha'bi Sections (Siwan red/yellow skirts, blue/gold curtains, trusses, stages, crowds!)
            var sections = new List<Transform>();
            for (int i = 0; i < 8; i++)
            {
                var sec = WorldKit.Group(root, "FarahSec_" + i);
                sec.localPosition = new Vector3(0, 0, i * 16f - 12f);

                // Overhead silver metal lighting truss + purple/cyan wedding spotlights!
                WorldKit.Box(sec, "TrussTop", new Vector3(0, 6.2f, 0), new Vector3(15.2f, 0.35f, 0.35f), trussSilver, false);
                WorldKit.Box(sec, "TrussL", new Vector3(-7.4f, 3.1f, 0), new Vector3(0.35f, 6.2f, 0.35f), trussSilver, false);
                WorldKit.Box(sec, "TrussR", new Vector3(7.4f, 3.1f, 0), new Vector3(0.35f, 6.2f, 0.35f), trussSilver, false);
                WorldKit.Box(sec, "SpotL", new Vector3(-4.2f, 5.9f, 0), new Vector3(0.7f, 0.35f, 0.5f), spotPurple, false);
                WorldKit.Box(sec, "SpotC", new Vector3(0f, 5.9f, 0), new Vector3(0.7f, 0.35f, 0.5f), spotCyan, false);
                WorldKit.Box(sec, "SpotR", new Vector3(4.2f, 5.9f, 0), new Vector3(0.7f, 0.35f, 0.5f), spotPink, false);

                // Red & Yellow Siwan canopy stripes overhead
                for (int s = -3; s <= 3; s++)
                    WorldKit.Box(sec, "SiwanRoof_" + s, new Vector3(s * 2.1f, 6.6f, 4f), new Vector3(2.05f, 0.14f, 15.6f), (s % 2 == 0) ? siwanRed : siwanYellow, false);

                // Side draped blue/gold satin curtains + hanging vertical LED fairy-light strands
                for (int side = -1; side <= 1; side += 2)
                {
                    float sx = side * 8.1f;
                    WorldKit.Box(sec, "CurtainA_" + side, new Vector3(sx, 3.2f, -3f), new Vector3(0.2f, 6.2f, 7.5f), side < 0 ? curtainBlue : curtainGold, false);
                    WorldKit.Box(sec, "CurtainB_" + side, new Vector3(sx, 3.2f, 4.5f), new Vector3(0.2f, 6.2f, 7.5f), side < 0 ? curtainGold : curtainBlue, false);
                    for (int f = 0; f < 4; f++)
                        WorldKit.Box(sec, $"Fairy_{side}_{f}", new Vector3(sx - side * 0.25f, 3.4f, -5f + f * 3.5f), new Vector3(0.08f, 5.2f, 0.08f), fairyLight, false);

                    // Raised wooden Farah stage + Red/Yellow geometric Siwan stage skirt!
                    float stX = side * 6.8f;
                    WorldKit.Box(sec, "Stage_" + side, new Vector3(stX, 0.55f, 2f), new Vector3(2.4f, 1.1f, 9f), woodStage, false);
                    for (int k = 0; k < 4; k++)
                        WorldKit.Box(sec, $"Skirt_{side}_{k}", new Vector3(stX - side * 1.22f, 0.55f, -1.5f + k * 2.3f), new Vector3(0.08f, 1.05f, 2.25f), (k % 2 == 0) ? siwanYellow : siwanRed, false);

                    // Band / Dancing Crowd silhouettes waving on the stages!
                    for (int g = 0; g < 3; g++)
                    {
                        var guest = CharacterBuilder.Build($"Guest_{i}_{side}_{g}", CharacterStyle.Random(new System.Random(900 + i * 10 + g)));
                        guest.transform.SetParent(sec, false);
                        guest.transform.localPosition = new Vector3(stX - side * 0.3f, 1.1f, -1.5f + g * 2.5f);
                        guest.transform.localRotation = Quaternion.Euler(0, side < 0 ? 90 : -90, 0);
                        var gr = guest.GetComponent<CharacterRig>();
                        if (gr != null) gr.waving = true;
                    }
                }
                sections.Add(sec);
            }

            // Sika's Blue Tok-Tok (with 3D Captain Sika driving + 3D Player riding in back holding the giant 3D Mirror!)
            var sikaTok = BuildTokTok3D(root, "SikaTokTok", new Vector3(0, 0.1f, 0), Pal.H("#0288D1"), spotCyan);
            var sikaDriver = CharacterBuilder.Build("SikaDriver", new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#00E5FF"), hairStyle = HairStyle.Cap, glasses = true });
            sikaDriver.transform.SetParent(sikaTok, false);
            sikaDriver.transform.localPosition = new Vector3(0f, 0.55f, 0.45f);

            var mirrorPivot = WorldKit.Group(sikaTok, "GiantMirror");
            mirrorPivot.localPosition = new Vector3(0f, 1.55f, 1.65f);
            WorldKit.Box(mirrorPivot, "Frame", Vector3.zero, new Vector3(2.05f, 1.48f, 0.14f), curtainGold, false);
            WorldKit.Box(mirrorPivot, "Glass", new Vector3(0, 0, 0.06f), new Vector3(1.86f, 1.30f, 0.08f), mirrorMat, false);

            // Rival Red Tok-Tok!
            var rivalTok = BuildTokTok3D(root, "RivalTokTok", new Vector3(4.2f, 0.1f, -2.5f), Pal.H("#D32F2F"), spotPink);

            void ScrollFarah(float dt, float spd = 28f)
            {
                foreach (var s in sections)
                {
                    var lp = s.localPosition;
                    lp.z -= spd * dt;
                    if (lp.z < -20f) lp.z += 128f;
                    s.localPosition = lp;
                }
            }

            // ---- 2. VISUAL 2.8s STORY INTRO CUTSCENE (Bumper Scrape -> Enter Farah!)
            cam.transform.position = SetpieceOrigin + new Vector3(-5.2f, 2.1f, 3.6f);
            cam.transform.LookAt(SetpieceOrigin + new Vector3(0.5f, 1.2f, 0.5f));
            UIManager.ComicPop("دريفت التوك توك في الفرح!!", Pal.H("#FF1744"));

            // Beat 1 (1.1s): Rival Red Tok-Tok pulls up alongside & PHYSICALLY SCRAPES Sika's bumper!
            for (float t = 0f; t < 1.05f; t += Time.unscaledDeltaTime)
            {
                float dt = Time.unscaledDeltaTime;
                ScrollFarah(dt, 18f);
                float k = t / 1.05f;
                rivalTok.localPosition = Vector3.Lerp(new Vector3(4.2f, 0.1f, -3.5f), new Vector3(1.65f, 0.1f, 0.5f), k);
                yield return null;
            }

            // BUMPER SCRAPE IMPACT! Sparks burst + horn + shake!
            AudioManager.Play("hit", 0.95f, 0.85f);
            AudioManager.Play("carhorn", 0.9f, 1.2f);
            GameInput.Rumble(0.6f, 0.7f, 0.25f);
            UIManager.ComicPop("خبط الإكصدام!! طاااخ!", UIKit.Gold);
            for (int sp = 0; sp < 8; sp++)
            {
                var spark = WorldKit.Box(root, "Spark_" + sp, new Vector3(0.9f + UnityEngine.Random.Range(-0.4f, 0.4f), 0.7f + UnityEngine.Random.Range(0f, 0.8f), 0.4f), Vector3.one * 0.18f, fairyLight, false);
                UnityEngine.Object.Destroy(spark, 0.45f);
            }

            // Beat 2 (1.1s): Rival speeds ahead into the neon Farah spotlights while camera swings behind Sika's mirror!
            Vector3 cFrom = cam.transform.position;
            Vector3 cTo = SetpieceOrigin + new Vector3(0f, 3.35f, -6.0f);
            for (float t = 0f; t < 1.05f; t += Time.unscaledDeltaTime)
            {
                float dt = Time.unscaledDeltaTime;
                ScrollFarah(dt, 30f);
                float k = t / 1.05f;
                rivalTok.localPosition = Vector3.Lerp(new Vector3(1.65f, 0.1f, 0.5f), new Vector3(0f, 0.1f, 17f), k);
                cam.transform.position = Vector3.Lerp(cFrom, cTo, k);
                cam.transform.LookAt(SetpieceOrigin + new Vector3(0f, 1.6f, 16f));
                yield return null;
            }

            // ---- 3. Gameplay HUD & Laser Deflection Loop (well-paced 1.25s telegraph + 0.85s reflect window!)
            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;
            var hpBg = UIKit.Bordered(stage, "RivalHP", UIKit.Dark, Pal.H("#FF1744"), 4f);
            UIKit.Place(hpBg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(520, 42));
            var hpFill = UIKit.Panel(hpBg.transform, "Fill", Pal.H("#FF1744"));
            hpFill.rectTransform.anchorMin = Vector2.zero; hpFill.rectTransform.anchorMax = Vector2.one;
            hpFill.rectTransform.offsetMin = new Vector2(4, 4); hpFill.rectTransform.offsetMax = new Vector2(-4, -4);
            var hpLbl = UIKit.Label(hpBg.transform, "التوك توك المنافس", 22, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)hpLbl.transform);

            var hintBg = UIKit.Bordered(stage, "MirrorHint", new Color(0.08f, 0.06f, 0.14f, 0.88f), UIKit.Gold, 3f);
            UIKit.Place(hintBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 88), new Vector2(720, 46));
            var hintLbl = UIKit.Label(hintBg.transform, $"اقف قصاد الليزر {GameInput.Glyph("move")}   |   اعكسه بالمراية {GameInput.Glyph("special")}/{GameInput.Glyph("jump")}", 23, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)hintLbl.transform);

            var laserBeam = WorldKit.Box(root, "LaserBeam", new Vector3(0, 1.55f, 9f), new Vector3(0.24f, 0.24f, 16f), spotPurple, false);
            laserBeam.SetActive(false);
            var reflectBeam = WorldKit.Box(root, "ReflectBeam", new Vector3(0, 1.55f, 9f), new Vector3(0.42f, 0.42f, 17f), spotCyan, false);
            reflectBeam.SetActive(false);

            var ringRt = UIKit.Rect(stage, "MirrorRing");
            UIKit.Place(ringRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(180, 180));
            var ringImg = UIKit.Bordered(ringRt, "Ring", new Color(0, 0, 0, 0), UIKit.Gold, 8f);
            ringImg.sprite = UIKit.Circle; ringImg.type = Image.Type.Simple;
            var rf = ringImg.transform.Find("Fill"); if (rf != null) rf.gameObject.SetActive(false);
            UIKit.Stretch(ringImg.rectTransform);
            var ringGlyph = UIKit.Label(ringRt, GameInput.Glyph("special"), 36, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)ringGlyph.transform);
            ringRt.gameObject.SetActive(false);

            int mirrorLane = 0;
            float sikaX = 0f, rivalX = 0f, laneCd = 0f;
            int hitsLanded = 0;
            float rivalHp = 100f;

            void UpdateMirrorControl(float dt)
            {
                if (laneCd > 0f) laneCd -= dt;
                float hx = GameInput.Move.x;
                if (Mathf.Abs(hx) < 0.1f) hx = GameInput.RightStick.x;
                if (laneCd <= 0f && Mathf.Abs(hx) > 0.45f)
                {
                    mirrorLane = Mathf.Clamp(mirrorLane + (hx > 0 ? 1 : -1), -1, 1);
                    laneCd = 0.18f;
                    AudioManager.Play("whoosh", 0.35f, 1.4f);
                }
                sikaX = Mathf.Lerp(sikaX, mirrorLane * 3.4f, dt * 14f);
                sikaTok.localPosition = new Vector3(sikaX, 0.1f, 0f);
                sikaTok.localRotation = Quaternion.Euler(0, 0, -(sikaX - mirrorLane * 3.4f) * 4f);
                mirrorPivot.localRotation = Quaternion.Euler(0, (rivalX - sikaX) * 1.4f, 0);
            }

            for (int v = 0; v < 5; v++)
            {
                int targetLane = UnityEngine.Random.Range(-1, 2);
                float targetX = targetLane * 3.4f;

                laserBeam.SetActive(true);
                laserBeam.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
                AudioManager.Play("notify", 0.6f, 1.3f);

                for (float t = 0f; t < 1.20f; t += Time.unscaledDeltaTime)
                {
                    float dt = Time.unscaledDeltaTime;
                    ScrollFarah(dt);
                    UpdateMirrorControl(dt);
                    rivalX = Mathf.Lerp(rivalX, targetX, dt * 7f);
                    rivalTok.localPosition = new Vector3(rivalX, 0.1f, 17f);
                    rivalTok.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 14f) * 8f, (rivalX - targetX) * 5f);
                    laserBeam.transform.localPosition = new Vector3(rivalX, 1.55f, 8.8f);
                    yield return null;
                }

                laserBeam.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
                AudioManager.Play("honk", 0.6f, 1.7f);
                ringRt.gameObject.SetActive(true);
                bool deflected = false;

                for (float t = 0f; t < 0.85f; t += Time.unscaledDeltaTime)
                {
                    float dt = Time.unscaledDeltaTime;
                    ScrollFarah(dt * 0.4f);
                    UpdateMirrorControl(dt);

                    Vector3 sp = cam.WorldToScreenPoint(mirrorPivot.position);
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, new Vector2(sp.x, sp.y), null, out var lp))
                        ringRt.anchoredPosition = lp;
                    float sz = Mathf.Lerp(210f, 86f, t / 0.85f);
                    ringRt.sizeDelta = new Vector2(sz, sz);

                    bool aligned = mirrorLane == targetLane;
                    ringImg.color = aligned ? UIKit.Green : UIKit.Red;

                    bool deflectBtn = GameInput.RightBumperPressed || GameInput.JumpPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                    if (aligned && deflectBtn) { deflected = true; break; }
                    yield return null;
                }

                ringRt.gameObject.SetActive(false);
                laserBeam.SetActive(false);

                if (deflected)
                {
                    hitsLanded++;
                    rivalHp = Mathf.Max(0f, rivalHp - 25f);
                    hpFill.rectTransform.anchorMax = new Vector2(rivalHp / 100f, 1f);
                    reflectBeam.transform.localPosition = new Vector3(rivalX, 1.55f, 8.8f);
                    reflectBeam.SetActive(true);
                    AudioManager.Play("hit", 0.95f, 1.3f);
                    GameInput.Rumble(0.55f, 0.85f, 0.18f);
                    UIManager.ComicPop("عكست الليزر!! بوووم!", spotCyan.color);

                    for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
                    {
                        ScrollFarah(Time.unscaledDeltaTime);
                        rivalTok.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 45f) * 32f, Mathf.Cos(t * 45f) * 18f);
                        yield return null;
                    }
                    reflectBeam.SetActive(false);
                    if (rivalHp <= 0f) break;
                }
                else
                {
                    AudioManager.Play("error", 0.85f);
                    GameInput.Rumble(0.5f, 0.3f, 0.2f);
                    UIManager.ComicPop("الليزر خبطنا!", UIKit.Red);
                    for (float t = 0f; t < 0.28f; t += Time.unscaledDeltaTime)
                    {
                        ScrollFarah(Time.unscaledDeltaTime);
                        sikaTok.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 50f) * 16f);
                        yield return null;
                    }
                }
            }

            // Cleanup & Return to Cairo
            UnityEngine.Object.Destroy(root.gameObject);
            player.Teleport(savedPos, savedYaw);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (hitsLanded >= 3)
            {
                AudioManager.Play("success", 0.95f);
                var run = GameManager.Instance.Run;
                run.sideQuestsDone++;
                run.chaosMultiplier = Mathf.Max(run.chaosMultiplier, 3.0f);
                MoneyManager.Add(45, "sika_drift");
                MoneyManager.AddScore(1800, "دريفت أسطوري!!");
                UIManager.MamaToast("فزت في سباق الفرح! ×3 فوضى + 45 جنيه!", null);
                EdgarWrightDirector.SpawnCoinExplosion(savedPos, 24, "×3 فوضى!! +45ج");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(10f);
                UIManager.Toast("التوك توك المنافس هرب! حاول تاني مع سيكا!", UIKit.Red, 2.5f);
            }
        }

        static Transform BuildTokTok3D(Transform parent, string name, Vector3 pos, Color bodyCol, Material ledMat)
        {
            var t = WorldKit.Group(parent, name);
            t.localPosition = pos;
            var body = MaterialLibrary.Get(bodyCol, 0.5f);
            var dark = MaterialLibrary.Get(Pal.H("#1C1C1C"), 0.25f);
            WorldKit.Box(t, "Base", new Vector3(0, 0.65f, 0), new Vector3(1.65f, 0.85f, 2.5f), body, false);
            WorldKit.Box(t, "Roof", new Vector3(0, 1.85f, -0.15f), new Vector3(1.6f, 0.22f, 2.2f), dark, false);
            WorldKit.Box(t, "PillarL", new Vector3(-0.74f, 1.4f, 0.85f), new Vector3(0.12f, 0.9f, 0.12f), ledMat, false);
            WorldKit.Box(t, "PillarR", new Vector3(0.74f, 1.4f, 0.85f), new Vector3(0.12f, 0.9f, 0.12f), ledMat, false);
            WorldKit.Box(t, "Underglow", new Vector3(0, 0.18f, 0), new Vector3(1.75f, 0.08f, 2.6f), ledMat, false);
            return t;
        }
    }
}
