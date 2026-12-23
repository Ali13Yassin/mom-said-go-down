using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 7 — «زعيم قطط الشارع» (REAL Spaghetti-Western Standoff + RDR2 DEADEYE MODE!)
    /// - Teleports player into the East Alley facing Antar & 5 real 3D alley cats perched on crates
    /// - Custom cinematic camera: low-angle Western dolly -> whip-pan across cats -> over-the-shoulder Deadeye view
    /// - Real RDR2 Deadeye mechanic: all 5 cats leap through the air in 3D at 0.18x slow-motion with sepia filter;
    ///   aim the Deadeye crosshair (LS / WASD / Mouse) over each leaping 3D cat and stamp red 'X' marks ([A]/[RB]/Click)
    /// - Execution payoff: time snaps to 1.0x and spinning 3D shawarma pieces fire rapidly at every X-marked cat mid-air!
    /// </summary>
    public static class CatCartelQuest
    {
        class LeapingCat
        {
            public GameObject go;
            public Vector3 startPos;
            public Vector3 targetPos;
            public float arcHeight;
            public float delay;
            public bool marked;
            public bool fed;
            public RectTransform markUi;
        }

        static readonly Color[] CatColors =
        {
            Pal.H("#EF6C00"), Pal.H("#212121"), Pal.H("#F5F5F5"), Pal.H("#8D6E63"), Pal.H("#FFA726")
        };

        public static void Launch(Transform antarTransform, Action onWin = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            AudioManager.PushMusic("music_western");
            CinematicQTE.Instance.RunSequence(qte => DeadeyeStandoffRoutine(qte, antarTransform, onWin), onComplete: () => AudioManager.PopMusic());
        }

        static IEnumerator DeadeyeStandoffRoutine(CinematicQTE qte, Transform antarTransform, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            // ---- 1. Stage the actual 3D Alley Standoff (works even when launched from Debug Menu!)
            Vector3 alleyCenter = new Vector3(SandboxBuilder.EastStreetX - 5.2f, 0.15f, SandboxBuilder.BackAlleyZ);
            Vector3 playerSpot = alleyCenter + new Vector3(-7.5f, 0f, 0f);
            player.Teleport(playerSpot, 90f);

            if (camCtrl != null) camCtrl.enabled = false;
            var propRoot = new GameObject("CatStandoff_Props").transform;
            var cats = new List<LeapingCat>();

            // Build 5 randomized 3D alley cats perched on crates/dumpsters + Antar front-and-center!
            var crateMat = MaterialLibrary.Get(Pal.H("#795548"), 0.2f);
            for (int i = 0; i < 5; i++)
            {
                float zOff = Mathf.Lerp(-3.6f, 3.6f, i / 4f) + UnityEngine.Random.Range(-0.4f, 0.4f);
                float xOff = UnityEngine.Random.Range(-1.2f, 1.8f);
                float perchH = (i == 2) ? 0.15f : UnityEngine.Random.Range(0.75f, 1.75f);
                Vector3 perch = alleyCenter + new Vector3(xOff, perchH, zOff);

                if (perchH > 0.3f)
                    WorldKit.Box(propRoot, "Crate_" + i, new Vector3(perch.x, perchH * 0.5f, perch.z), new Vector3(1.1f, perchH, 1.1f), crateMat, false);

                var catGo = BuildCat3D(propRoot, "AlleyCat_" + i, perch, CatColors[i % CatColors.Length], isBoss: i == 2);
                catGo.transform.LookAt(new Vector3(playerSpot.x, perch.y, playerSpot.z));

                cats.Add(new LeapingCat
                {
                    go = catGo,
                    startPos = perch,
                    targetPos = playerSpot + new Vector3(0.9f, 1.15f, UnityEngine.Random.Range(-0.9f, 0.9f)),
                    arcHeight = UnityEngine.Random.Range(1.4f, 2.8f),
                    delay = UnityEngine.Random.Range(0f, 0.35f)
                });
            }

            // ---- 2. Custom Spaghetti-Western Camera Choreography
            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;

            // Shot 1: Low-angle Western dolly-in on Boss Antar
            AudioManager.Play("whoosh", 0.85f, 0.75f);
            UIManager.ComicPop("مواجهة عصابة عنتر!!", Pal.H("#FF6F00"));
            Vector3 shot1A = alleyCenter + new Vector3(-4.2f, 0.85f, 1.4f);
            Vector3 shot1B = alleyCenter + new Vector3(-2.1f, 0.72f, 0.35f);
            for (float t = 0f; t < 1.05f; t += Time.unscaledDeltaTime)
            {
                float k = t / 1.05f;
                cam.transform.position = Vector3.Lerp(shot1A, shot1B, k);
                cam.transform.LookAt(alleyCenter + Vector3.up * 0.75f);
                yield return null;
            }

            // Shot 2: Whip-pan across the perched cats
            Vector3 shot2A = alleyCenter + new Vector3(-4.8f, 1.8f, -3.5f);
            Vector3 shot2B = alleyCenter + new Vector3(-4.8f, 1.8f, 3.5f);
            AudioManager.Play("whoosh", 0.7f, 1.25f);
            for (float t = 0f; t < 0.75f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.75f;
                cam.transform.position = Vector3.Lerp(shot2A, shot2B, k);
                cam.transform.LookAt(alleyCenter + Vector3.up * 1.1f);
                yield return null;
            }

            // ---- 3. RDR2 DEADEYE MODE! (Over-the-shoulder camera, warm amber tint, 0.18x slow-mo leaping 3D cats!)
            cam.transform.position = playerSpot + new Vector3(-2.4f, 1.75f, -1.1f);
            cam.transform.LookAt(alleyCenter + Vector3.up * 1.35f);
            Time.timeScale = 0.18f;
            AudioManager.Play("ding", 0.9f, 0.65f);
            GameInput.Rumble(0.35f, 0.25f, 0.22f);

            // Sepia / Amber Deadeye screen filter + Crosshair + Deadeye meter
            var sepia = UIKit.Panel(stage, "DeadeyeTint", new Color(0.85f, 0.48f, 0.08f, 0.24f), false);
            UIKit.Stretch(sepia.rectTransform);

            var banner = UIKit.Bordered(stage, "DeadeyeHeader", UIKit.Dark, UIKit.Gold, 4f);
            UIKit.Place(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -102), new Vector2(960, 58));
            var bLbl = UIKit.Label(banner.transform, $"وضع الـ DEADEYE! نشّن {GameInput.Glyph("move")} وعلّم على القطط الطايرة بـ {GameInput.Glyph("jump")}/{GameInput.Glyph("special")}!", 25, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)bLbl.transform, 10, 4, 10, 4);

            var barBg = UIKit.Bordered(stage, "DeadeyeBar", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 96), new Vector2(640, 26));
            var barFill = UIKit.Panel(barBg.transform, "Fill", Pal.H("#FF6F00"));
            barFill.rectTransform.anchorMin = Vector2.zero; barFill.rectTransform.anchorMax = Vector2.one;
            barFill.rectTransform.offsetMin = new Vector2(3, 3); barFill.rectTransform.offsetMax = new Vector2(-3, -3);

            // Deadeye Crosshair
            var crossRt = UIKit.Rect(stage, "DeadeyeCrosshair");
            UIKit.Place(crossRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96, 96));
            var crossRing = UIKit.Bordered(crossRt, "Ring", new Color(0, 0, 0, 0), UIKit.Red, 5f);
            crossRing.sprite = UIKit.Circle; crossRing.type = Image.Type.Simple;
            var crf = crossRing.transform.Find("Fill"); if (crf != null) crf.gameObject.SetActive(false);
            UIKit.Stretch(crossRing.rectTransform);
            var crossDot = UIKit.Label(crossRt, "+", 52, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)crossDot.transform);

            Vector2 crossPos = Vector2.zero;
            Vector2 lastMouse = GameInput.MousePosition;
            float deadeyeDur = 4.8f;
            float elapsed = 0f;
            int markedCount = 0;

            while (elapsed < deadeyeDur && markedCount < cats.Count)
            {
                float udt = Time.unscaledDeltaTime;
                elapsed += udt;
                barFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(1f - elapsed / deadeyeDur), 1f);

                // Animate all 5 3D cats leaping through the air in dramatic slow-mo!
                float flight01 = Mathf.Clamp01(elapsed / deadeyeDur);
                foreach (var c in cats)
                {
                    float k = Mathf.Clamp01((flight01 - c.delay * 0.25f) / 0.85f);
                    Vector3 p = Vector3.Lerp(c.startPos, c.targetPos, k);
                    p.y += Mathf.Sin(k * Mathf.PI) * c.arcHeight;
                    c.go.transform.position = p;
                    c.go.transform.Rotate(0, 0, Mathf.Sin(elapsed * 8f) * 20f * udt);

                    // Keep red 'X' Deadeye mark locked onto the airborne 3D cat!
                    if (c.marked && c.markUi != null)
                        c.markUi.anchoredPosition = WorldToCanvasPos(cam, stage, p + Vector3.up * 0.45f);
                }

                // Move Deadeye crosshair (Left Stick / Right Stick / WASD / Mouse)
                Vector2 move = GameInput.Move;
                if (move.sqrMagnitude < 0.02f) move = GameInput.RightStick;
                Vector2 curMouse = GameInput.MousePosition;
                if (move.sqrMagnitude > 0.02f)
                    crossPos += move * (udt * 980f);
                else if ((curMouse - lastMouse).sqrMagnitude > 4f)
                {
                    lastMouse = curMouse;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, curMouse, null, out crossPos);
                }
                crossPos.x = Mathf.Clamp(crossPos.x, -860f, 860f);
                crossPos.y = Mathf.Clamp(crossPos.y, -420f, 420f);
                crossRt.anchoredPosition = crossPos;

                // Check hover over any unmarked leaping cat
                LeapingCat hovered = null;
                float bestD = 125f;
                foreach (var c in cats)
                {
                    if (c.marked) continue;
                    Vector2 sp = WorldToCanvasPos(cam, stage, c.go.transform.position + Vector3.up * 0.45f);
                    float d = Vector2.Distance(crossPos, sp);
                    if (d < bestD) { bestD = d; hovered = c; }
                }
                crossRing.color = hovered != null ? UIKit.Gold : UIKit.Red;

                // Stamp red 'X' mark on tap ([A] / [RB] / [X] / Click)
                bool tagBtn = GameInput.JumpPressed || GameInput.RightBumperPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                if (tagBtn && hovered != null)
                {
                    hovered.marked = true;
                    markedCount++;
                    var xRt = UIKit.Rect(stage, "DeadeyeX_" + markedCount);
                    UIKit.Place(xRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), WorldToCanvasPos(cam, stage, hovered.go.transform.position + Vector3.up * 0.45f), new Vector2(84, 84));
                    var xLbl = UIKit.Label(xRt, "✖", 64, UIKit.Red, TextAnchor.MiddleCenter, true, true);
                    UIKit.Stretch((RectTransform)xLbl.transform);
                    hovered.markUi = xRt;
                    AudioManager.Play("coin", 0.9f, 1.0f + markedCount * 0.15f);
                    GameInput.Rumble(0.3f, 0.65f, 0.08f);
                }
                yield return null;
            }

            // ---- 4. EXECUTION PAYOFF! Time snaps to 1.0x and 3D shawarma scraps fire rapidly at every X-marked cat!
            Time.timeScale = 1.0f;
            UIKit.Clear(stage);
            var shawarmaMat = MaterialLibrary.Emissive(UIKit.Gold, 1.6f);

            foreach (var c in cats)
            {
                if (!c.marked) continue;
                AudioManager.Play("whoosh", 0.8f, 1.35f);
                var meat = WorldKit.Box(propRoot, "Shawarma", playerSpot + Vector3.up * 1.25f, new Vector3(0.35f, 0.18f, 0.35f), shawarmaMat, false);
                Vector3 from = meat.transform.position;
                Vector3 to = c.go.transform.position + Vector3.up * 0.4f;
                for (float t = 0f; t < 0.14f; t += Time.deltaTime)
                {
                    meat.transform.position = Vector3.Lerp(from, to, t / 0.14f);
                    meat.transform.Rotate(540f * Time.deltaTime, 360f * Time.deltaTime, 0);
                    yield return null;
                }
                UnityEngine.Object.Destroy(meat);
                c.fed = true;
                c.go.transform.position = new Vector3(c.go.transform.position.x, 0.15f, c.go.transform.position.z);
                AudioManager.Play("hit", 0.7f, 1.4f);
                GameInput.Rumble(0.25f, 0.5f, 0.07f);
                UIManager.ComicPop("مياو! شبع!!", UIKit.Gold);
                yield return new WaitForSeconds(0.08f);
            }

            yield return new WaitForSeconds(0.45f);

            // Cleanup & restore camera
            UnityEngine.Object.Destroy(propRoot.gameObject);
            if (camCtrl != null) { camCtrl.enabled = true; camCtrl.SnapBehind(); }

            if (markedCount >= 3)
            {
                AudioManager.Play("success", 0.95f);
                var run = GameManager.Instance.Run;
                run.SetFlag("cat_escort");
                run.sideQuestsDone++;
                MoneyManager.Add(30, "cat_cartel_favor");
                MoneyManager.AddScore(markedCount == 5 ? 1800 : 1300, markedCount == 5 ? "DEADEYE مثالي!!" : "حراسة عنتر!");

                var mido = UnityEngine.Object.FindFirstObjectByType<MidoChaser>();
                if (mido != null && mido.active)
                {
                    mido.active = false;
                    mido.gameObject.SetActive(false);
                    UIManager.ComicPop("القطط طفّشت ميدو!!", UIKit.Green);
                }

                UIManager.MamaToast($"علّمت على {markedCount}/5 قطط! عنتر بيحرسك من ميدو!", null);
                EdgarWrightDirector.SpawnCoinExplosion(alleyCenter, 22, "عصابة عنتر معاك!!");
                onWin?.Invoke();
            }
            else
            {
                AudioManager.Play("fail", 0.9f);
                TimerManager.Instance?.Penalty(10f);
                UIManager.Toast($"علّمت على {markedCount}/5 بس! حاول تاني مع عصابة عنتر!", UIKit.Red, 2.5f);
            }
        }

        static GameObject BuildCat3D(Transform parent, string name, Vector3 pos, Color fur, bool isBoss)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            float s = isBoss ? 1.25f : 0.95f;
            var mat = MaterialLibrary.Get(fur, 0.25f);
            var dark = MaterialLibrary.Get(Pal.H("#212121"), 0.2f);
            var eye = MaterialLibrary.Emissive(UIKit.Gold, 1.8f);
            WorldKit.Box(go.transform, "Body", new Vector3(0, 0.35f * s, 0), new Vector3(0.46f, 0.38f, 0.72f) * s, mat, false);
            WorldKit.Box(go.transform, "Head", new Vector3(0, 0.6f * s, 0.36f * s), new Vector3(0.38f, 0.34f, 0.36f) * s, mat, false);
            WorldKit.Box(go.transform, "EarL", new Vector3(-0.12f * s, 0.84f * s, 0.38f * s), new Vector3(0.1f, 0.16f, 0.08f) * s, dark, false);
            WorldKit.Box(go.transform, "EarR", new Vector3(0.12f * s, 0.84f * s, 0.38f * s), new Vector3(0.1f, 0.16f, 0.08f) * s, dark, false);
            WorldKit.Box(go.transform, "Tail", new Vector3(0, 0.6f * s, -0.42f * s), new Vector3(0.1f, 0.45f, 0.1f) * s, dark, false, Quaternion.Euler(-30, 0, 0));
            WorldKit.Box(go.transform, "EyeR", new Vector3(0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.08f, 0.08f, 0.04f) * s, eye, false);
            if (isBoss)
                WorldKit.Box(go.transform, "Patch", new Vector3(-0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.11f, 0.09f, 0.04f) * s, dark, false);
            else
                WorldKit.Box(go.transform, "EyeL", new Vector3(-0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.08f, 0.08f, 0.04f) * s, eye, false);
            return go;
        }

        static Vector2 WorldToCanvasPos(Camera cam, RectTransform canvasRect, Vector3 worldPos)
        {
            Vector3 sp = cam.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, new Vector2(sp.x, sp.y), null, out var lp);
            return lp;
        }
    }
}
