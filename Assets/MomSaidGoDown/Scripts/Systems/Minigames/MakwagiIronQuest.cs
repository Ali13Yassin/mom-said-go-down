using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 9 — «إعصار المكوجي» (Inside Osta Fawzy's 3D Makwagi Shop + Fixed Controls + Smooth Microbus Dive-Catch!)
    /// - Stage 1 takes place INSIDE an enclosed 3D Makwagi shop room (hanging ironed shirts, tile floor, Osta Fawzy).
    /// - Camera looks straight down aligned to screen axes: Left/Right = X, Up/Down = Z (zero inverted controls!).
    /// - Stage 2 plays an un-rushed wind-gust cutscene into the street and disables CharacterController cleanly
    ///   for a smooth horizontal dive over the speeding 3D Microbus!
    /// </summary>
    public static class MakwagiIronQuest
    {
        static readonly Vector3 InteriorOrigin = new Vector3(600f, 0f, -100f);
        static readonly string[] DiveButtons = { "jump", "special", "interact" };

        public static void Launch(NPCController makwagi, Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => MakwagiRoutine(qte, makwagi, onWin));
        }

        static IEnumerator MakwagiRoutine(CinematicQTE qte, NPCController makwagi, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            Vector3 savedPos = player.transform.position;
            float savedYaw = player.transform.eulerAngles.y;
            if (camCtrl != null) camCtrl.enabled = false;

            // ---- 1. Build Enclosed 3D Indoor Makwagi Shop Room at (600, 0, -100)
            var roomRoot = new GameObject("Interior_Makwagi").transform;
            roomRoot.position = InteriorOrigin;

            var floorMat = MaterialLibrary.Get(Pal.H("#D7CCC8"), 0.35f);
            var wallMat = MaterialLibrary.Get(Pal.H("#FFF3E0"), 0.15f);
            var woodMat = MaterialLibrary.Get(Pal.H("#6D4C41"), 0.25f);
            var boardMat = MaterialLibrary.Get(Pal.H("#EFEBE9"), 0.2f);
            var shirtMat = MaterialLibrary.Get(Pal.H("#81D4FA"), 0.25f);
            var wrinkleMat = MaterialLibrary.Emissive(Pal.H("#1565C0"), 1.4f);
            var ironMat = MaterialLibrary.Get(Pal.H("#37474F"), 0.7f);
            var steamMat = MaterialLibrary.Emissive(Color.white, 1.5f);

            WorldKit.Box(roomRoot, "Floor", new Vector3(0, -0.1f, 0), new Vector3(8f, 0.2f, 8f), floorMat, false);
            WorldKit.Box(roomRoot, "WallBack", new Vector3(0, 2.2f, 3.8f), new Vector3(8f, 4.4f, 0.3f), wallMat, false);
            WorldKit.Box(roomRoot, "WallL", new Vector3(-3.8f, 2.2f, 0), new Vector3(0.3f, 4.4f, 8f), wallMat, false);
            WorldKit.Box(roomRoot, "WallR", new Vector3(3.8f, 2.2f, 0), new Vector3(0.3f, 4.4f, 8f), wallMat, false);
            WorldKit.Sign(roomRoot, "مكوجي الأسطى فوزي", new Vector3(0, 3.1f, 3.58f), Quaternion.Euler(0, 180, 0), 3.6f, 0.7f, Pal.H("#00695C"), Color.white, 0.05f);

            // Hanging ironed shirts rack along the back wall for unmistakable Makwagi atmosphere!
            WorldKit.Cyl(roomRoot, "RackBar", new Vector3(0, 2.3f, 3.0f), 0.05f, 5.2f, ironMat, false, Quaternion.Euler(0, 0, 90));
            Color[] rackCols = { Pal.H("#90CAF9"), Pal.H("#FFFFFF"), Pal.H("#A5D6A7"), Pal.H("#FFCC80"), Pal.H("#CE93D8") };
            for (int i = 0; i < 5; i++)
                WorldKit.Box(roomRoot, "HungShirt_" + i, new Vector3(-2.0f + i * 1.0f, 1.75f, 3.0f), new Vector3(0.55f, 0.9f, 0.14f), MaterialLibrary.Get(rackCols[i]), false);

            // Ironing Board centered horizontally (width along X, depth along Z) so Left/Right = X and Up/Down = Z!
            Vector3 boardWorld = InteriorOrigin + new Vector3(0f, 0f, 0.4f);
            WorldKit.Box(roomRoot, "BoardLegs", new Vector3(0, 0.5f, 0.4f), new Vector3(2.2f, 1.0f, 0.9f), woodMat, false);
            WorldKit.Box(roomRoot, "BoardTop", new Vector3(0, 1.04f, 0.4f), new Vector3(2.7f, 0.1f, 1.35f), boardMat, false);
            var shirt3D = WorldKit.Box(roomRoot, "DadsShirt", new Vector3(0, 1.12f, 0.4f), new Vector3(2.1f, 0.06f, 1.05f), shirtMat, false);

            // 4 clearly visible glowing blue 3D wrinkle patches across the shirt
            var wrinkles = new List<Transform>();
            var wrinkleProgress = new float[4];
            for (int i = 0; i < 4; i++)
            {
                float wx = Mathf.Lerp(-0.78f, 0.78f, i / 3f);
                float wz = UnityEngine.Random.Range(-0.30f, 0.30f);
                var w = WorldKit.Box(roomRoot, "Wrinkle_" + i, new Vector3(wx, 1.18f, 0.4f + wz), new Vector3(0.32f, 0.09f, 0.30f), wrinkleMat, false, Quaternion.Euler(0, UnityEngine.Random.Range(-25f, 25f), 0));
                wrinkles.Add(w.transform);
            }

            // Osta Fawzy's 3D Cast-Iron
            var iron = WorldKit.Group(roomRoot, "CastIron");
            iron.position = boardWorld + new Vector3(0f, 1.24f, 0f);
            WorldKit.Box(iron, "Plate", Vector3.zero, new Vector3(0.48f, 0.14f, 0.34f), ironMat, false);
            WorldKit.Box(iron, "Handle", new Vector3(0, 0.14f, 0), new Vector3(0.34f, 0.12f, 0.12f), MaterialLibrary.Get(UIKit.Red), false);

            // Brief 0.8s establishing shot of the Makwagi room -> smooth tilt down to aligned top-down board view!
            Vector3 estPos = InteriorOrigin + new Vector3(0f, 2.3f, -2.8f);
            Vector3 topPos = boardWorld + new Vector3(0f, 2.75f, -0.55f);
            cam.transform.position = estPos;
            cam.transform.LookAt(boardWorld + Vector3.up * 1.15f);
            UIManager.ComicPop("مكوجي الأسطى فوزي!", Pal.H("#00695C"));
            yield return new WaitForSecondsRealtime(0.75f);

            for (float t = 0f; t < 0.45f; t += Time.unscaledDeltaTime)
            {
                cam.transform.position = Vector3.Lerp(estPos, topPos, t / 0.45f);
                cam.transform.LookAt(boardWorld + Vector3.up * 1.12f);
                yield return null;
            }
            cam.transform.position = topPos;
            cam.transform.LookAt(boardWorld + Vector3.up * 1.12f);

            // Heat Gauge & Controls
            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;
            var heatBg = UIKit.Bordered(stage, "HeatGauge", UIKit.Dark, UIKit.Gold, 4f);
            UIKit.Place(heatBg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(520, 40));
            var heatFill = UIKit.Panel(heatBg.transform, "Fill", UIKit.Green);
            heatFill.rectTransform.anchorMin = Vector2.zero; heatFill.rectTransform.anchorMax = new Vector2(0.1f, 1f);
            heatFill.rectTransform.offsetMin = new Vector2(4, 4); heatFill.rectTransform.offsetMax = new Vector2(-4, -4);
            var heatLbl = UIKit.Label(heatBg.transform, "حرارة المكوة (سيب البخار لو احمرّت)", 20, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)heatLbl.transform);

            var hintBg = UIKit.Bordered(stage, "IronHint", new Color(0.08f, 0.06f, 0.14f, 0.85f), UIKit.Gold, 3f);
            UIKit.Place(hintBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 88), new Vector2(720, 46));
            var hintLbl = UIKit.Label(hintBg.transform, $"حرّك المكوة {GameInput.Glyph("move")}   |   بخار {GameInput.Glyph("run")} / {GameInput.Glyph("jump")}", 24, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)hintLbl.transform);

            // ---- 2. Stage 1: Non-inverted 1:1 Ironing Loop! (Right = +X, Up = +Z)
            Vector2 ironLocal = Vector2.zero;
            float heat = 0.2f;
            float steamPuffCd = 0f;
            int flatCount = 0;
            float ironTime = 14f;

            while (ironTime > 0f && flatCount < 4)
            {
                float dt = Time.unscaledDeltaTime;
                ironTime -= dt;

                Vector2 mv = GameInput.Move;
                ironLocal += new Vector2(mv.x, mv.y) * (dt * 2.1f);
                ironLocal.x = Mathf.Clamp(ironLocal.x, -1.05f, 1.05f);
                ironLocal.y = Mathf.Clamp(ironLocal.y, -0.50f, 0.50f);
                iron.position = boardWorld + new Vector3(ironLocal.x, 1.24f, ironLocal.y);

                bool steaming = GameInput.Run || GameInput.RightTrigger > 0.35f || GameInput.JumpPressed;
                if (steaming)
                {
                    heat = Mathf.Min(1f, heat + dt * 0.42f);
                    steamPuffCd -= dt;
                    if (steamPuffCd <= 0f)
                    {
                        steamPuffCd = 0.13f;
                        var puff = WorldKit.Cyl(roomRoot, "Steam", iron.position - InteriorOrigin + Vector3.up * 0.15f, 0.18f, 0.16f, steamMat, false);
                        UnityEngine.Object.Destroy(puff, 0.22f);
                        AudioManager.Play("whoosh", 0.25f, 1.8f);
                    }
                }
                else heat = Mathf.Max(0.1f, heat - dt * 0.72f);

                bool overheated = heat > 0.92f;
                iron.localRotation = overheated ? Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 40f) * 10f) : Quaternion.identity;
                if (overheated) GameInput.Rumble(0.45f, 0.35f, 0.05f);

                for (int i = 0; i < 4; i++)
                {
                    if (wrinkleProgress[i] >= 1f || wrinkles[i] == null) continue;
                    Vector3 wp = wrinkles[i].position;
                    float d = Vector2.Distance(new Vector2(iron.position.x, iron.position.z), new Vector2(wp.x, wp.z));
                    if (d < 0.44f && !overheated)
                    {
                        wrinkleProgress[i] += dt * (steaming ? 2.4f : 1.0f);
                        float rem = Mathf.Clamp01(1f - wrinkleProgress[i]);
                        wrinkles[i].localScale = new Vector3(1f, Mathf.Max(0.05f, rem), 1f);
                        if (wrinkleProgress[i] >= 1f)
                        {
                            flatCount++;
                            wrinkles[i].gameObject.SetActive(false);
                            AudioManager.Play("ding", 0.85f, 1.0f + flatCount * 0.12f);
                            GameInput.Rumble(0.25f, 0.5f, 0.1f);
                            UIManager.ComicPop("مكوي تمام!", UIKit.Green);
                        }
                    }
                }

                heatFill.rectTransform.anchorMax = new Vector2(heat, 1f);
                heatFill.color = overheated ? UIKit.Red : (heat > 0.65f ? UIKit.Gold : UIKit.Green);
                yield return null;
            }

            UIKit.Clear(stage);
            UnityEngine.Object.Destroy(roomRoot.gameObject);

            // ---- 3. Stage 2: Smooth, Un-rushed Street Microbus Dive-Catch!
            Vector3 streetBase = new Vector3(SandboxBuilder.EastStreetX, 0.15f, -52f);
            Vector3 playerStart = streetBase + new Vector3(-3.8f, 0f, 0f);
            player.Teleport(playerStart, 90f);

            var streetProps = new GameObject("MakwagiDive_Props").transform;
            var flyShirt = WorldKit.Box(streetProps, "FlyingShirt", playerStart + new Vector3(-1.5f, 1.6f, 0f), new Vector3(0.95f, 0.08f, 1.15f), shirtMat, false);

            var bus = WorldKit.Group(streetProps, "SpeedingMicrobus");
            bus.position = streetBase + new Vector3(0.5f, 0.1f, -22f);
            WorldKit.Box(bus, "Body", new Vector3(0, 1.25f, 0), new Vector3(2.3f, 2.2f, 5.2f), MaterialLibrary.Get(Pal.H("#ECEFF1")), false);
            WorldKit.Box(bus, "Stripe", new Vector3(0, 1.05f, 0), new Vector3(2.36f, 0.35f, 5.24f), MaterialLibrary.Get(Pal.H("#1565C0")), false);
            WorldKit.Box(bus, "Lights", new Vector3(0, 0.7f, 2.62f), new Vector3(1.8f, 0.3f, 0.1f), MaterialLibrary.Emissive(UIKit.Gold, 2.0f), false);

            // Clear wide side-shot so you SEE the shirt blow out + the Microbus approaching!
            cam.transform.position = streetBase + new Vector3(0f, 2.4f, 8.8f);
            cam.transform.LookAt(streetBase + Vector3.up * 1.4f);

            AudioManager.Play("whoosh", 1f, 0.7f);
            UIManager.ComicPop("هوا!! القميص طار في الشارع!!", UIKit.Red);
            AudioManager.Play("carhorn", 0.9f, 1.0f);

            Vector3 sFrom = playerStart + new Vector3(-1.2f, 1.6f, 0f);
            Vector3 sMid = streetBase + new Vector3(0.5f, 2.25f, 0f);
            for (float t = 0f; t < 1.05f; t += Time.deltaTime)
            {
                float k = t / 1.05f;
                flyShirt.transform.position = Vector3.Lerp(sFrom, sMid, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 1.2f);
                flyShirt.transform.Rotate(160f * Time.deltaTime, 240f * Time.deltaTime, 90f * Time.deltaTime);
                bus.position = Vector3.Lerp(streetBase + new Vector3(0.5f, 0.1f, -22f), streetBase + new Vector3(0.5f, 0.1f, -5.5f), k);
                yield return null;
            }

            // World-anchored zero-text timing ring locked onto the airborne shirt!
            string diveBtn = DiveButtons[UnityEngine.Random.Range(0, DiveButtons.Length)];
            QteGrade diveGrade = QteGrade.Miss;
            yield return qte.WorldRingPrompt(flyShirt.transform, Vector3.zero, diveBtn, 1.35f, g => diveGrade = g, 0.18f);

            // Cleanly disable CharacterController during the horizontal dive so the model never glitches!
            bool caught = diveGrade != QteGrade.Miss;
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            Vector3 pDiveTo = streetBase + new Vector3(3.6f, 0.15f, 0f);
            for (float t = 0f; t < 0.72f; t += Time.deltaTime)
            {
                float k = t / 0.72f;
                bus.position += Vector3.forward * (22f * Time.deltaTime);
                if (caught)
                {
                    Vector3 pp = Vector3.Lerp(playerStart, pDiveTo, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 2.3f);
                    player.transform.position = pp;
                    // Smooth superhero dive pitch & recovery!
                    float diveAngle = Mathf.Sin(k * Mathf.PI) * 65f;
                    player.transform.rotation = Quaternion.Euler(diveAngle, 90f, 0f);
                    flyShirt.transform.position = pp + Vector3.up * 1.2f;
                }
                yield return null;
            }
            player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            if (cc != null) cc.enabled = true;

            yield return new WaitForSeconds(0.35f);

            // Cleanup & restore camera
            UnityEngine.Object.Destroy(streetProps.gameObject);
            player.Teleport(savedPos, savedYaw);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (caught && flatCount >= 3)
            {
                AudioManager.Play("success", 0.95f);
                GameManager.Instance.Run.sideQuestsDone++;
                InventoryManager.Add("shirt", 1);
                MoneyManager.AddScore(2500, "إنقاذ القميص!!");
                UIManager.MamaToast("أنقذت قميص أبوك من تحت الميكروباص! +2500 نقطة!", "shirt");
                EdgarWrightDirector.SpawnCoinExplosion(savedPos, 22, "قميص بابا سليم!! +2500");
                GameEvents.Raise("bought:shirt");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(10f);
                UIManager.Toast("القميص طار منك! حاول تاني مع الأسطى فوزي!", UIKit.Red, 2.5f);
            }
        }
    }
}
