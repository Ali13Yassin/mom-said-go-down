using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 5 — «مشوار إسكندرية — معركة النورس الزعيم!»
    /// Fleshed-out Out-of-Bounds 3D Alexandria Corniche Setpiece + Real 3D Boss Fight!
    /// - Environment: Mediterranean Sea with animated waves & fishing boats, stone Corniche seawall,
    ///   palm trees, beach umbrellas, moving Yellow Alexandria Tram, 3am Fallah's Kibda Cart, and the Coca-Cola fridge portal.
    /// - Story Cutscene: You burst out of the fridge on the Corniche just as the Giant Seagull King swoops down
    ///   and steals the last Golden Alexandrian Kibda Sandwich!
    /// - Real 3D Boss Combat: Move freely (LS/WASD), Jump (A/Space), Dash-Dodge (RT/Shift), Melee Strike (X/J/Click),
    ///   and Throw Shibshib (RB/F) to dodge telegraphed Dive-Bombs & Feather Barrages, stun the Seagull King, and reclaim the Kibda!
    /// </summary>
    public class AlexandriaRunner : MonoBehaviour
    {
        public GameObject arenaRoot;
        public float duration = 60f;
        public float laneWidth = 3.2f;
        public float forwardSpeed = 16f;

        bool _running;
        Vector3 _origin;
        Transform _propsRoot;
        readonly List<GameObject> _feathers = new List<GameObject>();

        public void Launch(Vector3 arenaOrigin)
        {
            if (_running) return;
            _running = true;
            _origin = arenaOrigin;
            AlexandriaDanceDuel.Launch(arenaOrigin, arenaRoot, () => _running = false);
        }

        IEnumerator AlexandriaBossRoutine()
        {
            _running = true;
            var gm = GameManager.Instance;
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) { _running = false; yield break; }

            if (arenaRoot != null) arenaRoot.SetActive(true);
            BuildCornicheArena();

            // Place player right outside the Corniche Coca-Cola Fridge Portal
            Vector3 arenaCenter = _origin + new Vector3(0f, 0.15f, 12f);
            Vector3 startSpot = _origin + new Vector3(0f, 0.15f, 3.5f);
            player.Teleport(startSpot, 0f);

            // Build the Giant 3D Seagull King Boss («النورس الزعيم») & Golden Kibda Sandwich!
            var seagull = BuildSeagullBoss(_propsRoot, arenaCenter + new Vector3(0f, 11f, 12f), out var wingL, out var wingR, out var beakKibda);
            var tram = BuildYellowTram(_propsRoot, _origin + new Vector3(11.5f, 0.15f, -30f));

            // ---- 1. INTRO CUTSCENE (2.2s): Burst out of fridge -> Seagull King swoops down and steals the Golden Kibda!
            gm?.Lock(this);
            if (camCtrl != null) camCtrl.enabled = false;

            cam.transform.position = _origin + new Vector3(-5.5f, 3.2f, 2.5f);
            cam.transform.LookAt(arenaCenter + new Vector3(0f, 1.8f, 6f));
            UIManager.ComicPop("إسكندرية — الكورنيش!!", Pal.H("#00ACC1"));
            AudioManager.Play("whoosh", 0.9f, 1.0f);

            // Seagull King swoops down onto 3am Fallah's Kibda Cart, grabs the Golden Kibda, and rises squawking!
            Vector3 cartSpot = arenaCenter + new Vector3(0f, 1.6f, 8.5f);
            Vector3 perchSpot = arenaCenter + new Vector3(0f, 4.8f, 6.5f);
            for (float t = 0f; t < 1.15f; t += Time.deltaTime)
            {
                float k = t / 1.15f;
                seagull.position = Vector3.Lerp(arenaCenter + new Vector3(0f, 11f, 18f), cartSpot, k);
                FlapWings(wingL, wingR, Time.time * 16f, 40f);
                tram.position += Vector3.forward * (14f * Time.deltaTime);
                yield return null;
            }

            beakKibda.SetActive(true);
            AudioManager.Play("carhorn", 0.7f, 1.9f); // loud seagull screech!
            GameInput.Rumble(0.45f, 0.65f, 0.2f);
            UIManager.ComicPop("النورس خطف ساندوتش الكبدة!!", UIKit.Red);

            for (float t = 0f; t < 0.95f; t += Time.deltaTime)
            {
                float k = t / 0.95f;
                seagull.position = Vector3.Lerp(cartSpot, perchSpot, k);
                seagull.LookAt(new Vector3(startSpot.x, seagull.position.y, startSpot.z));
                FlapWings(wingL, wingR, Time.time * 18f, 45f);
                tram.position += Vector3.forward * (14f * Time.deltaTime);
                yield return null;
            }

            // ---- 2. BUILD CLEAN BOSS FIGHT HUD (Boss HP Bar, Player Hearts, Clear Controls Strip!)
            var hudCanvas = new GameObject("AlexBossHUD", typeof(RectTransform));
            hudCanvas.transform.SetParent(_propsRoot, false);
            var cv = hudCanvas.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = 42;
            var sc = hudCanvas.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920, 1080);
            sc.matchWidthOrHeight = 0.5f;

            var hudRoot = (RectTransform)hudCanvas.transform;
            var bossFrame = UIKit.Bordered(hudRoot, "BossHP", UIKit.Dark, UIKit.Gold, 5f);
            UIKit.Place(bossFrame.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(820, 52));
            var bossFill = UIKit.Panel(bossFrame.transform, "Fill", UIKit.Red);
            bossFill.rectTransform.anchorMin = Vector2.zero; bossFill.rectTransform.anchorMax = Vector2.one;
            bossFill.rectTransform.offsetMin = new Vector2(4, 4); bossFill.rectTransform.offsetMax = new Vector2(-4, -4);
            var bossLbl = UIKit.Label(bossFrame.transform, "النورس الزعيم — ملك كورنيش إسكندرية", 26, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)bossLbl.transform);

            var hpLbl = UIKit.Label(hudRoot, "♥ ♥ ♥", 46, UIKit.Red, TextAnchor.UpperLeft, true, true);
            UIKit.Place((RectTransform)hpLbl.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(42, -26), new Vector2(260, 60));

            var ctrlBg = UIKit.Bordered(hudRoot, "Controls", new Color(0.06f, 0.08f, 0.14f, 0.88f), UIKit.Gold, 3f);
            UIKit.Place(ctrlBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 18), new Vector2(1180, 48));
            var ctrlLbl = UIKit.Label(ctrlBg.transform, $"حركة {GameInput.Glyph("move")}  |  نُط {GameInput.Glyph("jump")}  |  تفادي {GameInput.Glyph("run")}  |  ضربة قريبة [X/J]  |  ارمي شبشب {GameInput.Glyph("special")}", 22, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)ctrlLbl.transform);

            // Unlock player for REAL 3D BOSS COMBAT!
            gm?.Unlock(this);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            // Telegraphed red 3D danger ring for Seagull Dive-Bomb!
            var dangerRing = WorldKit.Cyl(_propsRoot, "DiveDangerRing", arenaCenter, 2.2f, 0.06f, MaterialLibrary.Emissive(UIKit.Red, 2.0f), false);
            dangerRing.SetActive(false);
            var featherMat = MaterialLibrary.Emissive(Color.white, 1.5f);
            var shibMat = MaterialLibrary.Emissive(Pal.H("#1E88E5"), 1.6f);

            // ---- 3. REAL 3D BOSS FIGHT LOOP!
            float bossHp = 100f;
            int playerHearts = 3;
            float playerInvuln = 0f, atkCd = 0f, throwCd = 0f;
            // Boss state machine: 0 = Circle Overhead, 1 = Telegraph Dive-Bomb, 2 = Dive Slam, 3 = Dizzy Stunned (PUNISH!), 4 = Feather Barrage
            int bState = 0;
            float bTimer = 2.2f;
            Vector3 diveTarget = arenaCenter;
            Vector3 diveStart = perchSpot;
            float orbitAngle = 0f;

            var activeShibshibs = new List<(Transform t, Vector3 vel, float life)>();
            var activeFeathers = new List<(Transform t, Vector3 vel, float life)>();

            while (bossHp > 0f && playerHearts > 0)
            {
                float dt = Time.deltaTime;
                if (playerInvuln > 0f) playerInvuln -= dt;
                if (atkCd > 0f) atkCd -= dt;
                if (throwCd > 0f) throwCd -= dt;

                // Keep player inside the Corniche combat arena
                Vector3 pPos = player.transform.position;
                Vector3 clamped = new Vector3(
                    Mathf.Clamp(pPos.x, _origin.x - 5.2f, _origin.x + 5.2f),
                    Mathf.Max(0.15f, pPos.y),
                    Mathf.Clamp(pPos.z, _origin.z + 1.5f, _origin.z + 22f));
                if ((clamped - pPos).sqrMagnitude > 0.01f) player.Teleport(clamped, player.transform.eulerAngles.y);

                // Animate background Yellow Alexandria Tram gliding past!
                tram.position += Vector3.forward * (12f * dt);
                if (tram.position.z > _origin.z + 55f) tram.position = _origin + new Vector3(11.5f, 0.15f, -35f);

                // ---- Player Combat Inputs (Melee Strike [X/J/Click] & Throw Shibshib [RB/F]!)
                bool meleeBtn = GameInput.LightAttackPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                bool throwBtn = GameInput.RightBumperPressed || GameInput.HeavyAttackPressed || GameInput.MouseRightDown;

                if (meleeBtn && atkCd <= 0f)
                {
                    atkCd = 0.35f;
                    if (player.rig != null) player.rig.InteractPose();
                    AudioManager.Play("whoosh", 0.65f, 1.3f);
                    float dToBoss = Vector3.Distance(player.transform.position + Vector3.up, seagull.position);
                    if (dToBoss < 3.5f)
                    {
                        float dmg = bState == 3 ? 20f : 12f;
                        bossHp = Mathf.Max(0f, bossHp - dmg);
                        AudioManager.Play("hit", 0.9f, 1.15f);
                        GameInput.Rumble(0.45f, 0.75f, 0.14f);
                        UIManager.ComicPop(bState == 3 ? "ضربة جامدة!! طاخ!" : "طاخ!", UIKit.Gold);
                        SpawnFeatherBurst(_propsRoot, seagull.position, featherMat, 6);
                    }
                }
                else if (throwBtn && throwCd <= 0f)
                {
                    throwCd = 0.75f;
                    if (player.rig != null) player.rig.InteractPose();
                    AudioManager.Play("whoosh", 0.75f, 1.1f);
                    Vector3 spawnP = player.transform.position + Vector3.up * 1.3f;
                    Vector3 dir = (seagull.position - spawnP).normalized;
                    var sh = WorldKit.Box(_propsRoot, "ThrownShib", spawnP, new Vector3(0.24f, 0.08f, 0.45f), shibMat, false);
                    activeShibshibs.Add((sh.transform, dir * 24f, 1.6f));
                }

                // Update thrown Shibshibs
                for (int i = activeShibshibs.Count - 1; i >= 0; i--)
                {
                    var s = activeShibshibs[i];
                    s.life -= dt;
                    s.t.position += s.vel * dt;
                    s.t.Rotate(0, 780f * dt, 0);
                    bool hitBoss = Vector3.Distance(s.t.position, seagull.position) < 1.65f;
                    if (hitBoss)
                    {
                        bossHp = Mathf.Max(0f, bossHp - 10f);
                        AudioManager.Play("hit", 0.85f, 1.3f);
                        GameInput.Rumble(0.3f, 0.6f, 0.1f);
                        UIManager.ComicPop("شبشب في النورس!!", Pal.H("#00E5FF"));
                        SpawnFeatherBurst(_propsRoot, seagull.position, featherMat, 5);
                    }
                    if (hitBoss || s.life <= 0f)
                    {
                        Destroy(s.t.gameObject);
                        activeShibshibs.RemoveAt(i);
                    }
                    else activeShibshibs[i] = s;
                }

                // ---- Giant Seagull King AI State Machine
                bTimer -= dt;
                switch (bState)
                {
                    case 0: // Circle overhead looking for an opening
                        orbitAngle += dt * 1.45f;
                        Vector3 orb = arenaCenter + new Vector3(Mathf.Cos(orbitAngle) * 4.5f, 4.6f + Mathf.Sin(Time.time * 3f) * 0.4f, Mathf.Sin(orbitAngle) * 5.0f);
                        seagull.position = Vector3.Lerp(seagull.position, orb, dt * 4f);
                        seagull.LookAt(new Vector3(pPos.x, seagull.position.y, pPos.z));
                        FlapWings(wingL, wingR, Time.time * 12f, 38f);
                        if (bTimer <= 0f)
                        {
                            // Alternate between Dive-Bomb and Feather Barrage!
                            if (Random.value < 0.6f)
                            {
                                bState = 1; bTimer = 1.05f;
                                diveTarget = new Vector3(pPos.x, 0.2f, pPos.z);
                                diveStart = seagull.position;
                                dangerRing.transform.position = diveTarget + Vector3.up * 0.05f;
                                dangerRing.SetActive(true);
                                AudioManager.Play("carhorn", 0.55f, 1.95f);
                                UIManager.ComicPop("انقضاض!! ابعد عن الدايرة!", UIKit.Red);
                            }
                            else
                            {
                                bState = 4; bTimer = 1.6f;
                                AudioManager.Play("whoosh", 0.8f, 1.5f);
                                UIManager.ComicPop("رشاش ريش!! نُط!", UIKit.Gold);
                                // Fire 5 fan-spread glowing feathers toward the player!
                                Vector3 baseDir = (pPos + Vector3.up * 0.8f - seagull.position).normalized;
                                for (int f = -2; f <= 2; f++)
                                {
                                    Vector3 fDir = Quaternion.Euler(0, f * 14f, 0) * baseDir;
                                    var fg = WorldKit.Box(_propsRoot, "RazorFeather", seagull.position, new Vector3(0.18f, 0.12f, 0.85f), featherMat, false, Quaternion.LookRotation(fDir));
                                    activeFeathers.Add((fg.transform, fDir * 14.5f, 2.5f));
                                }
                            }
                        }
                        break;

                    case 1: // Hover & Telegraph Dive-Bomb (red ring pulses on ground!)
                        seagull.position = diveStart + Vector3.up * Mathf.Sin(Time.time * 24f) * 0.2f;
                        seagull.LookAt(diveTarget);
                        FlapWings(wingL, wingR, Time.time * 24f, 52f);
                        float pulse = 1f + Mathf.Sin(Time.time * 22f) * 0.14f;
                        dangerRing.transform.localScale = new Vector3(pulse, 1f, pulse);
                        if (bTimer <= 0f) { bState = 2; bTimer = 0.34f; AudioManager.Play("whoosh", 1f, 0.7f); }
                        break;

                    case 2: // Dive-Bomb Slam straight into the ground!
                        float dk = 1f - Mathf.Clamp01(bTimer / 0.34f);
                        seagull.position = Vector3.Lerp(diveStart, diveTarget + Vector3.up * 0.8f, dk);
                        FlapWings(wingL, wingR, 0f, -25f);
                        if (bTimer <= 0f)
                        {
                            dangerRing.SetActive(false);
                            AudioManager.Play("hit", 0.95f, 0.7f);
                            GameInput.Rumble(0.6f, 0.5f, 0.2f);
                            if (Vector3.Distance(pPos, diveTarget) < 2.5f && playerInvuln <= 0f)
                            {
                                playerHearts--;
                                playerInvuln = 1.4f;
                                UIManager.ComicPop("خبطك النورس!!", UIKit.Red);
                            }
                            else
                            {
                                UIManager.ComicPop("النورس دايخ! اضربه دلوقتي!!", UIKit.Green);
                            }
                            bState = 3; bTimer = 2.6f; // Dizzy punish window!
                        }
                        break;

                    case 3: // Dizzy Stunned on the pavement — rush in and whack it!
                        seagull.position = diveTarget + Vector3.up * 0.75f;
                        seagull.Rotate(0, 140f * dt, 0);
                        FlapWings(wingL, wingR, Time.time * 6f, 15f);
                        if (bTimer <= 0f) { bState = 0; bTimer = 2.0f; }
                        break;

                    case 4: // Post-barrage recovery
                        FlapWings(wingL, wingR, Time.time * 14f, 40f);
                        if (bTimer <= 0f) { bState = 0; bTimer = 1.8f; }
                        break;
                }

                // Update razor feathers
                for (int i = activeFeathers.Count - 1; i >= 0; i--)
                {
                    var f = activeFeathers[i];
                    f.life -= dt;
                    f.t.position += f.vel * dt;
                    bool hitP = playerInvuln <= 0f && Vector3.Distance(f.t.position, pPos + Vector3.up * 0.9f) < 0.95f;
                    if (hitP)
                    {
                        playerHearts--;
                        playerInvuln = 1.3f;
                        AudioManager.Play("error", 0.85f);
                        GameInput.Rumble(0.55f, 0.4f, 0.18f);
                        UIManager.ComicPop("ريشة حادة!!", UIKit.Red);
                    }
                    if (hitP || f.life <= 0f)
                    {
                        Destroy(f.t.gameObject);
                        activeFeathers.RemoveAt(i);
                    }
                    else activeFeathers[i] = f;
                }

                // Update Boss HUD
                bossFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(bossHp / 100f), 1f);
                hpLbl.Set(playerHearts == 3 ? "♥ ♥ ♥" : playerHearts == 2 ? "♥ ♥" : playerHearts == 1 ? "♥" : "");
                yield return null;
            }

            // ---- 4. VICTORY / DEFEAT PAYOFF & PORTAL BACK TO CAIRO!
            bool won = bossHp <= 0f;
            if (won)
            {
                AudioManager.Play("success", 1f);
                GameInput.Rumble(0.65f, 0.95f, 0.35f);
                UIManager.ComicPop("K.O.!! الكبدة الإسكندراني ليك!!", UIKit.Gold);
                SpawnFeatherBurst(_propsRoot, seagull.position, featherMat, 18);
                EdgarWrightDirector.SpawnCoinExplosion(seagull.position, 26, "كبدة إسكندراني!! +60ج");
                Destroy(seagull.gameObject);
                yield return new WaitForSeconds(1.3f);

                GameManager.Instance.Run.sideQuestsDone++;
                MoneyManager.Break200("alexandria_boss");
                MoneyManager.Add(60, "alexandria_kibda");
                MoneyManager.AddScore(3000, "بطل إسكندرية!");
                player.SpeedMultiplier = Mathf.Max(player.SpeedMultiplier, 1.18f);
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(15f);
                UIManager.ComicPop("النورس هرب بالكبدة! حاول تاني!", UIKit.Red);
                yield return new WaitForSeconds(1.0f);
            }

            // Cleanup & return through the Fridge Portal back into Cairo!
            if (_propsRoot != null) Destroy(_propsRoot.gameObject);
            ModeSwitchManager.Instance?.ExitSetpiece3D("رجعت شارع المحطة!", arenaRoot, () =>
            {
                if (won) UIManager.MamaToast("جبت الكبدة الإسكندراني! +60 جنيه + 3000 نقطة!", "foul");
            });

            _running = false;
        }

        void BuildCornicheArena()
        {
            if (_propsRoot != null) Destroy(_propsRoot.gameObject);
            _propsRoot = new GameObject("AlexCorniche_Props").transform;

            var stoneMat = MaterialLibrary.Get(Pal.H("#EDE0C8"), 0.25f);
            var seaMat = MaterialLibrary.Get(Pal.H("#00838F"), 0.85f);
            var foamMat = MaterialLibrary.Emissive(Pal.H("#E0F7FA"), 0.9f);
            var palmTrunk = MaterialLibrary.Get(Pal.H("#6D4C41"), 0.2f);
            var palmLeaf = MaterialLibrary.Get(Pal.H("#2E7D32"), 0.25f);
            var lampMat = MaterialLibrary.Get(Pal.H("#263238"), 0.6f);
            var bulbMat = MaterialLibrary.Emissive(UIKit.Gold, 1.8f);

            // Wide Corniche Promenade Floor + Mediterranean Sea + White Foaming Waves
            WorldKit.Box(_propsRoot, "Promenade", _origin + new Vector3(0, -0.2f, 12f), new Vector3(13f, 0.4f, 34f), stoneMat, true);
            WorldKit.Box(_propsRoot, "Sea", _origin + new Vector3(-42f, -0.5f, 12f), new Vector3(72f, 0.4f, 110f), seaMat, false);
            for (int w = 0; w < 5; w++)
                WorldKit.Box(_propsRoot, "Wave_" + w, _origin + new Vector3(-9.5f - w * 5.5f, -0.25f, 12f), new Vector3(0.6f, 0.08f, 70f), foamMat, false);

            // Iconic Alexandria Corniche Stone Seawall (سور الكورنيش) along the West edge!
            WorldKit.Box(_propsRoot, "Seawall", _origin + new Vector3(-6.2f, 0.65f, 12f), new Vector3(0.65f, 1.3f, 34f), stoneMat, true);
            for (int i = 0; i < 6; i++)
            {
                float z = _origin.z - 2f + i * 6f;
                // Vintage Corniche streetlamps
                WorldKit.Cyl(_propsRoot, "LampPost_" + i, new Vector3(_origin.x - 6.2f, 2.6f, z), 0.10f, 3.2f, lampMat, false);
                WorldKit.Sphere(_propsRoot, "LampBulb_" + i, new Vector3(_origin.x - 6.2f, 4.3f, z), Vector3.one * 0.38f, bulbMat);
                // Palm trees on the East sidewalk
                WorldKit.Cyl(_propsRoot, "Palm_" + i, new Vector3(_origin.x + 6.4f, 2.2f, z + 1.5f), 0.22f, 4.4f, palmTrunk, false);
                WorldKit.Sphere(_propsRoot, "Leaves_" + i, new Vector3(_origin.x + 6.4f, 4.6f, z + 1.5f), new Vector3(2.4f, 0.9f, 2.4f), palmLeaf);
            }

            // Wooden fishing boats bobbing on the sea
            for (int b = 0; b < 3; b++)
            {
                var boat = WorldKit.Group(_propsRoot, "Boat_" + b);
                boat.position = _origin + new Vector3(-16f - b * 7f, -0.1f, 4f + b * 9f);
                WorldKit.Box(boat, "Hull", Vector3.zero, new Vector3(1.6f, 0.6f, 4.2f), MaterialLibrary.Get(b % 2 == 0 ? Pal.H("#1565C0") : UIKit.Red), false);
                WorldKit.Box(boat, "Trim", new Vector3(0, 0.35f, 0), new Vector3(1.7f, 0.14f, 4.3f), MaterialLibrary.Get(Color.white), false);
            }

            // Red Coca-Cola Fridge Portal behind spawn + 3am Fallah's Kibda Cart at the far end!
            WorldKit.Box(_propsRoot, "FridgePortal", _origin + new Vector3(0f, 1.25f, 0.6f), new Vector3(1.4f, 2.5f, 1.0f), MaterialLibrary.Get(Pal.H("#C62828")), true);
            WorldKit.Box(_propsRoot, "FridgeGlow", _origin + new Vector3(0f, 1.25f, 1.12f), new Vector3(1.1f, 2.1f, 0.08f), MaterialLibrary.Emissive(Pal.H("#00E5FF"), 1.6f), false);

            var cart = WorldKit.Group(_propsRoot, "FallahKibdaCart");
            cart.position = _origin + new Vector3(0f, 0.15f, 20.5f);
            WorldKit.Box(cart, "Base", new Vector3(0, 0.65f, 0), new Vector3(2.8f, 1.2f, 1.4f), MaterialLibrary.Get(Pal.H("#F9A825")), true);
            WorldKit.Sign(cart, "كبدة عم فلاح الإسكندراني", new Vector3(0, 2.3f, 0), Quaternion.Euler(0, 180, 0), 3.4f, 0.7f, Pal.H("#006064"), UIKit.Gold, 0.05f);
        }

        static Transform BuildSeagullBoss(Transform parent, Vector3 pos, out Transform wingL, out Transform wingR, out GameObject beakKibda)
        {
            var g = WorldKit.Group(parent, "SeagullBoss");
            g.position = pos;
            var white = MaterialLibrary.Get(Color.white, 0.3f);
            var grey = MaterialLibrary.Get(Pal.H("#90A4AE"), 0.3f);
            var beakMat = MaterialLibrary.Emissive(Pal.H("#FF8F00"), 1.2f);
            var eyeMat = MaterialLibrary.Emissive(UIKit.Red, 2.0f);

            WorldKit.Sphere(g, "Body", Vector3.zero, new Vector3(1.5f, 1.2f, 2.2f), white);
            WorldKit.Sphere(g, "Head", new Vector3(0, 0.75f, 1.1f), new Vector3(0.95f, 0.88f, 0.95f), white);
            WorldKit.Box(g, "Beak", new Vector3(0, 0.65f, 1.85f), new Vector3(0.32f, 0.24f, 0.9f), beakMat, false);
            WorldKit.Sphere(g, "EyeL", new Vector3(-0.32f, 0.92f, 1.42f), Vector3.one * 0.18f, eyeMat);
            WorldKit.Sphere(g, "EyeR", new Vector3(0.32f, 0.92f, 1.42f), Vector3.one * 0.18f, eyeMat);
            // Tiny golden crown on the Seagull King!
            WorldKit.Cyl(g, "Crown", new Vector3(0, 1.28f, 1.1f), 0.32f, 0.28f, MaterialLibrary.Emissive(UIKit.Gold, 1.8f), false);

            beakKibda = WorldKit.Box(g, "StolenKibda", new Vector3(0, 0.52f, 2.25f), new Vector3(0.75f, 0.26f, 0.34f), MaterialLibrary.Emissive(UIKit.Gold, 1.5f), false);
            beakKibda.SetActive(false);

            wingL = WorldKit.Group(g, "WingL"); wingL.localPosition = new Vector3(-0.75f, 0.25f, 0f);
            WorldKit.Box(wingL, "Feathers", new Vector3(-1.35f, 0, 0), new Vector3(2.7f, 0.14f, 1.15f), grey, false);

            wingR = WorldKit.Group(g, "WingR"); wingR.localPosition = new Vector3(0.75f, 0.25f, 0f);
            WorldKit.Box(wingR, "Feathers", new Vector3(1.35f, 0, 0), new Vector3(2.7f, 0.14f, 1.15f), grey, false);

            return g;
        }

        static Transform BuildYellowTram(Transform parent, Vector3 pos)
        {
            var t = WorldKit.Group(parent, "YellowAlexTram");
            t.position = pos;
            var yellow = MaterialLibrary.Get(Pal.H("#FBC02D"), 0.55f);
            var roof = MaterialLibrary.Get(Pal.H("#ECEFF1"), 0.3f);
            var win = MaterialLibrary.Emissive(Pal.H("#B3E5FC"), 0.7f);
            WorldKit.Box(t, "Body", new Vector3(0, 1.7f, 0), new Vector3(2.8f, 3.2f, 13f), yellow, false);
            WorldKit.Box(t, "Roof", new Vector3(0, 3.4f, 0), new Vector3(2.9f, 0.28f, 13.2f), roof, false);
            WorldKit.Box(t, "Windows", new Vector3(0, 2.2f, 0), new Vector3(2.88f, 1.0f, 11.2f), win, false);
            return t;
        }

        static void FlapWings(Transform wingL, Transform wingR, float phase, float angle)
        {
            float a = Mathf.Sin(phase) * angle;
            if (wingL != null) wingL.localRotation = Quaternion.Euler(0, 0, a);
            if (wingR != null) wingR.localRotation = Quaternion.Euler(0, 0, -a);
        }

        static void SpawnFeatherBurst(Transform parent, Vector3 origin, Material mat, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var f = WorldKit.Box(parent, "FeatherPop_" + i, origin + Random.insideUnitSphere * 0.9f, new Vector3(0.18f, 0.06f, 0.42f), mat, false, Random.rotation);
                Destroy(f, 0.55f);
            }
        }
    }
}
