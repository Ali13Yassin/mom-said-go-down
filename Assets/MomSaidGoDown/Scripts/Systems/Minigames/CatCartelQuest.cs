using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Quest 7 — «زعيم قطط الشارع» (Detailed Spaghetti-Western Standoff + Self-Explanatory RDR2 Deadeye!)
    /// 1. Pre-Attack Animation: All 5 3D cats visibly crouch low, arch their backs, hiss, and spring off the crates toward you.
    /// 2. Self-Explanatory Deadeye Mode (0.18x slow-mo):
    ///    - Aim the Deadeye crosshair (LS / WASD / Mouse) over each leaping 3D cat.
    ///    - A pulsing button prompt ([A]/[RB]/Click) appears right on the crosshair whenever hovering an unmarked cat!
    ///    - Stamping places a crisp, bold red crossed-bar RDR2 'X' (no Unicode glyph issues!) that tracks each marked cat.
    /// 3. Player Throw Execution Payoff:
    ///    - Camera frames the player turning toward each marked cat, physically swinging their arm, and hurling a 3D
    ///      shawarma wrap from their hand into each cat's mouth mid-air! Unmarked cats pounce & bonk you!
    /// </summary>
    public static class CatCartelQuest
    {
        class LeapingCat
        {
            public GameObject go;
            public Transform body, head, tail;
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
            CinematicQTE.Instance.RunSequence(qte => DeadeyeStandoffRoutine(qte, antarTransform, onWin));
        }

        static IEnumerator DeadeyeStandoffRoutine(CinematicQTE qte, Transform antarTransform, Action onWin)
        {
            var player = PlayerController.Instance;
            var camCtrl = CameraController.Instance;
            var cam = Camera.main;
            if (player == null || cam == null) yield break;

            // ---- 1. Stage the 3D Alley Standoff
            Vector3 alleyCenter = new Vector3(SandboxBuilder.EastStreetX - 5.2f, 0.15f, SandboxBuilder.BackAlleyZ);
            Vector3 playerSpot = alleyCenter + new Vector3(-7.6f, 0f, 0f);
            player.Teleport(playerSpot, 90f);

            if (camCtrl != null) camCtrl.enabled = false;
            var propRoot = new GameObject("CatStandoff_Props").transform;
            var cats = new List<LeapingCat>();

            var crateMat = MaterialLibrary.Get(Pal.H("#795548"), 0.2f);
            for (int i = 0; i < 5; i++)
            {
                float zOff = Mathf.Lerp(-3.5f, 3.5f, i / 4f) + UnityEngine.Random.Range(-0.3f, 0.3f);
                float xOff = UnityEngine.Random.Range(-0.9f, 1.4f);
                float perchH = (i == 2) ? 0.15f : UnityEngine.Random.Range(0.75f, 1.65f);
                Vector3 perch = alleyCenter + new Vector3(xOff, perchH, zOff);

                if (perchH > 0.3f)
                    WorldKit.Box(propRoot, "Crate_" + i, new Vector3(perch.x, perchH * 0.5f, perch.z), new Vector3(1.1f, perchH, 1.1f), crateMat, false);

                var cat = BuildCat3D(propRoot, "AlleyCat_" + i, perch, CatColors[i % CatColors.Length], isBoss: i == 2);
                cat.go.transform.LookAt(new Vector3(playerSpot.x, perch.y, playerSpot.z));
                cat.startPos = perch;
                cat.targetPos = playerSpot + new Vector3(0.75f, 1.15f, Mathf.Lerp(-1.1f, 1.1f, i / 4f));
                cat.arcHeight = UnityEngine.Random.Range(1.5f, 2.6f);
                cat.delay = UnityEngine.Random.Range(0f, 0.25f);
                cats.Add(cat);
            }

            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;

            // ---- 2. PRE-ATTACK ANIMATION! Show the cats crouching, hissing, and getting ready to attack you!
            AudioManager.Play("whoosh", 0.85f, 0.75f);
            UIManager.ComicPop("القطط هتهجم عليك!!", Pal.H("#FF6F00"));

            // Shot 1: Low-angle dolly showing all 5 cats crouching low, arching backs & swishing tails!
            Vector3 shotA = alleyCenter + new Vector3(-5.0f, 1.15f, -2.4f);
            Vector3 shotB = alleyCenter + new Vector3(-4.2f, 1.05f, 2.2f);
            for (float t = 0f; t < 1.25f; t += Time.unscaledDeltaTime)
            {
                float k = t / 1.25f;
                cam.transform.position = Vector3.Lerp(shotA, shotB, k);
                cam.transform.LookAt(alleyCenter + Vector3.up * 0.9f);

                // Animate cats crouching down aggressively & shaking tails before the pounce!
                float crouch = Mathf.Lerp(1f, 0.62f, Mathf.Clamp01(k * 1.4f));
                foreach (var c in cats)
                {
                    if (c.body != null) c.body.localScale = new Vector3(1.1f, crouch, 1.15f);
                    if (c.tail != null) c.tail.localRotation = Quaternion.Euler(-35f, Mathf.Sin(t * 24f) * 32f, 0f);
                }
                yield return null;
            }

            // Shot 2: Cats SPRING into the air toward you at full speed for 0.28s before Deadeye slows time!
            cam.transform.position = playerSpot + new Vector3(-2.6f, 1.85f, -1.35f);
            cam.transform.LookAt(alleyCenter + Vector3.up * 1.35f);
            AudioManager.Play("carhorn", 0.5f, 1.8f); // screech/hiss cue
            foreach (var c in cats)
                if (c.body != null) c.body.localScale = new Vector3(0.95f, 1.15f, 1.28f); // stretched leaping pose!

            for (float t = 0f; t < 0.26f; t += Time.unscaledDeltaTime)
            {
                float k = (t / 0.26f) * 0.16f;
                foreach (var c in cats)
                {
                    Vector3 p = Vector3.Lerp(c.startPos, c.targetPos, k);
                    p.y += Mathf.Sin(k * Mathf.PI) * c.arcHeight;
                    c.go.transform.position = p;
                }
                yield return null;
            }

            // ---- 3. RDR2 DEADEYE MODE! (0.18x slow-mo, amber filter, clear button prompt + real red X markers!)
            Time.timeScale = 0.16f;
            AudioManager.Play("ding", 0.85f, 0.65f);
            GameInput.Rumble(0.35f, 0.25f, 0.22f);

            var sepia = UIKit.Panel(stage, "DeadeyeTint", new Color(0.88f, 0.50f, 0.08f, 0.24f), false);
            UIKit.Stretch(sepia.rectTransform);

            // Clear 1-line instruction + live counter at top
            var topBar = UIKit.Bordered(stage, "DeadeyeHeader", UIKit.Dark, UIKit.Gold, 4f);
            UIKit.Place(topBar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(940, 56));
            var topLbl = UIKit.Label(topBar.transform, $"نشّن على القطط الطايرة {GameInput.Glyph("move")} ودوس {GameInput.Glyph("jump")} عشان تعلّم X!   (0 / 5)", 24, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)topLbl.transform, 10, 4, 10, 4);

            // Deadeye timer bar at bottom
            var barBg = UIKit.Bordered(stage, "DeadeyeBar", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 96), new Vector2(640, 26));
            var barFill = UIKit.Panel(barBg.transform, "Fill", Pal.H("#FF6F00"));
            barFill.rectTransform.anchorMin = Vector2.zero; barFill.rectTransform.anchorMax = Vector2.one;
            barFill.rectTransform.offsetMin = new Vector2(3, 3); barFill.rectTransform.offsetMax = new Vector2(-3, -3);

            // Deadeye Crosshair + Contextual Button Prompt Badge that pops up when hovering a cat!
            var crossRt = UIKit.Rect(stage, "DeadeyeCrosshair");
            UIKit.Place(crossRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96, 96));
            var crossRing = UIKit.Bordered(crossRt, "Ring", new Color(0, 0, 0, 0), UIKit.Cream, 5f);
            crossRing.sprite = UIKit.Circle; crossRing.type = Image.Type.Simple;
            var crf = crossRing.transform.Find("Fill"); if (crf != null) crf.gameObject.SetActive(false);
            UIKit.Stretch(crossRing.rectTransform);
            var crossDot = UIKit.Label(crossRt, "+", 48, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)crossDot.transform);

            // Hover Button Prompt right below the crosshair ("دوس [A] علّم!")
            var promptPill = UIKit.Bordered(crossRt, "HoverPrompt", UIKit.Red, UIKit.Gold, 3f);
            UIKit.Place(promptPill.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(180, 44));
            var promptLbl = UIKit.Label(promptPill.transform, $"علّم! {GameInput.Glyph("jump")}", 24, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)promptLbl.transform);
            promptPill.gameObject.SetActive(false);

            Vector2 crossPos = Vector2.zero;
            Vector2 lastMouse = GameInput.MousePosition;
            UIManager.ForceFreeCursor = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            float deadeyeDur = 5.4f;
            float elapsed = 0f;
            int markedCount = 0;

            while (elapsed < deadeyeDur && markedCount < cats.Count)
            {
                float udt = Time.unscaledDeltaTime;
                elapsed += udt;
                barFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(1f - elapsed / deadeyeDur), 1f);

                // Cats continue sailing smoothly through the air in slow-mo from 16% -> 82% of their leap!
                float flight01 = 0.16f + Mathf.Clamp01(elapsed / deadeyeDur) * 0.66f;
                foreach (var c in cats)
                {
                    float k = Mathf.Clamp01(flight01 - c.delay * 0.18f);
                    Vector3 p = Vector3.Lerp(c.startPos, c.targetPos, k);
                    p.y += Mathf.Sin(k * Mathf.PI) * c.arcHeight;
                    c.go.transform.position = p;

                    // Keep the bold red crossed-bar RDR2 'X' locked onto the marked cat!
                    if (c.marked && c.markUi != null)
                        c.markUi.anchoredPosition = WorldToCanvasPos(cam, stage, p + Vector3.up * 0.42f);
                }

                // Move Deadeye crosshair (Left Stick / Right Stick / WASD / Mouse)
                Vector2 move = GameInput.Move;
                if (move.sqrMagnitude < 0.02f) move = GameInput.RightStick;
                Vector2 curMouse = GameInput.MousePosition;
                if (move.sqrMagnitude > 0.02f)
                    crossPos += move * (udt * 1020f);
                else if ((curMouse - lastMouse).sqrMagnitude > 4f)
                {
                    lastMouse = curMouse;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, curMouse, null, out crossPos);
                }
                crossPos.x = Mathf.Clamp(crossPos.x, -860f, 860f);
                crossPos.y = Mathf.Clamp(crossPos.y, -420f, 420f);
                crossRt.anchoredPosition = crossPos;

                // Find nearest unmarked leaping cat
                LeapingCat hovered = null;
                float bestD = 135f;
                foreach (var c in cats)
                {
                    if (c.marked) continue;
                    Vector2 sp = WorldToCanvasPos(cam, stage, c.go.transform.position + Vector3.up * 0.42f);
                    float d = Vector2.Distance(crossPos, sp);
                    if (d < bestD) { bestD = d; hovered = c; }
                }

                // Show crystal-clear button prompt when hovering an unmarked cat!
                promptPill.gameObject.SetActive(hovered != null);
                crossRing.color = hovered != null ? UIKit.Red : UIKit.Cream;
                if (hovered != null)
                    crossRt.localScale = Vector3.one * (1.12f + Mathf.Sin(elapsed * 20f) * 0.06f);
                else
                    crossRt.localScale = Vector3.one;

                bool tagBtn = GameInput.JumpPressed || GameInput.RightBumperPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                if (tagBtn && hovered != null)
                {
                    hovered.marked = true;
                    markedCount++;
                    hovered.markUi = CreateRedDeadeyeX(stage, WorldToCanvasPos(cam, stage, hovered.go.transform.position + Vector3.up * 0.42f));
                    topLbl.Set($"نشّن على القطط الطايرة {GameInput.Glyph("move")} ودوس {GameInput.Glyph("jump")} عشان تعلّم X!   ({markedCount} / 5)");
                    AudioManager.Play("coin", 0.9f, 1.0f + markedCount * 0.14f);
                    GameInput.Rumble(0.3f, 0.65f, 0.08f);
                }
                yield return null;
            }

            // ---- 4. EXECUTION PAYOFF! Camera shows YOU physically turning & throwing 3D Shawarma at each X-marked cat!
            UIManager.ForceFreeCursor = false;
            Time.timeScale = 1.0f;
            crossRt.gameObject.SetActive(false);
            barBg.gameObject.SetActive(false);
            topBar.gameObject.SetActive(false);
            sepia.color = new Color(0.88f, 0.50f, 0.08f, 0.08f);

            // Hero side-angle camera framing BOTH the player throwing AND the airborne cats!
            cam.transform.position = playerSpot + new Vector3(-2.1f, 1.9f, -4.4f);
            cam.transform.LookAt(playerSpot + new Vector3(3.4f, 1.35f, 0.2f));

            var wrapMat = MaterialLibrary.Get(Pal.H("#E6C38E"), 0.2f);
            var chickenMat = MaterialLibrary.Emissive(UIKit.Gold, 1.2f);
            var lettuceMat = MaterialLibrary.Get(UIKit.Green, 0.25f);

            foreach (var c in cats)
            {
                if (!c.marked) continue;

                // Player physically turns toward this cat and swings their arm to throw!
                Vector3 toCat = c.go.transform.position - playerSpot;
                toCat.y = 0f;
                if (toCat.sqrMagnitude > 0.01f)
                    player.transform.rotation = Quaternion.LookRotation(toCat);
                if (player.rig != null) player.rig.InteractPose();

                AudioManager.Play("whoosh", 0.85f, 1.3f);

                // Build a recognizable 3D Shawarma wrap flying from the player's hand to the cat!
                Vector3 handPos = (player.rig != null && player.rig.handR != null)
                    ? player.rig.handR.position
                    : playerSpot + new Vector3(0.4f, 1.25f, 0.2f);

                var shawarma = WorldKit.Group(propRoot, "ShawarmaWrap");
                shawarma.position = handPos;
                WorldKit.Cyl(shawarma, "PitaWrap", Vector3.zero, 0.14f, 0.42f, wrapMat, false, Quaternion.Euler(90, 0, 0));
                WorldKit.Sphere(shawarma, "Chicken", new Vector3(0, 0, 0.20f), Vector3.one * 0.16f, chickenMat);
                WorldKit.Sphere(shawarma, "Garnish", new Vector3(0, 0.05f, 0.21f), Vector3.one * 0.10f, lettuceMat);

                Vector3 catTarget = c.go.transform.position + Vector3.up * 0.42f;
                for (float t = 0f; t < 0.22f; t += Time.deltaTime)
                {
                    float k = t / 0.22f;
                    Vector3 sp = Vector3.Lerp(handPos, catTarget, k);
                    sp.y += Mathf.Sin(k * Mathf.PI) * 0.55f;
                    shawarma.position = sp;
                    shawarma.Rotate(480f * Time.deltaTime, 360f * Time.deltaTime, 0);
                    yield return null;
                }

                // Cat chomps the shawarma mid-air, X vanishes, cat lands happily!
                UnityEngine.Object.Destroy(shawarma.gameObject);
                if (c.markUi != null) c.markUi.gameObject.SetActive(false);
                c.fed = true;
                c.go.transform.position = new Vector3(c.go.transform.position.x, 0.15f, c.go.transform.position.z);
                if (c.body != null) c.body.localScale = Vector3.one;
                AudioManager.Play("hit", 0.8f, 1.35f);
                GameInput.Rumble(0.25f, 0.55f, 0.08f);
                UIManager.ComicPop("مياو! شبع!!", UIKit.Gold);
                yield return new WaitForSeconds(0.12f);
            }

            // Any unmarked cats actually pounce & bonk the player so the consequence is crystal clear!
            foreach (var c in cats)
            {
                if (c.fed) continue;
                Vector3 from = c.go.transform.position;
                for (float t = 0f; t < 0.18f; t += Time.deltaTime)
                {
                    c.go.transform.position = Vector3.Lerp(from, playerSpot + Vector3.up * 1.1f, t / 0.18f);
                    yield return null;
                }
                AudioManager.Play("error", 0.8f);
                GameInput.Rumble(0.55f, 0.4f, 0.16f);
                UIManager.ComicPop("خربشة!!", UIKit.Red);
                yield return new WaitForSeconds(0.1f);
            }

            UIKit.Clear(stage);
            yield return new WaitForSeconds(0.4f);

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

                UIManager.MamaToast($"أكّلت {markedCount}/5 قطط! عنتر بيحرسك من ميدو!", null);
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

        /// <summary>Builds a crisp, guaranteed-visible RDR2 red 'X' out of two crossed rotated bars (no Unicode font issues!).</summary>
        static RectTransform CreateRedDeadeyeX(Transform parent, Vector2 pos)
        {
            var rt = UIKit.Rect(parent, "DeadeyeX");
            UIKit.Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(88, 88));

            void MakeBar(float angle)
            {
                var bar = UIKit.Bordered(rt, "Bar", Pal.H("#FF1744"), UIKit.Dark, 3f);
                UIKit.Place(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(86, 18));
                bar.rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
                bar.raycastTarget = false;
            }
            MakeBar(45f);
            MakeBar(-45f);
            return rt;
        }

        static LeapingCat BuildCat3D(Transform parent, string name, Vector3 pos, Color fur, bool isBoss)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            float s = isBoss ? 1.25f : 0.98f;
            var mat = MaterialLibrary.Get(fur, 0.25f);
            var dark = MaterialLibrary.Get(Pal.H("#212121"), 0.2f);
            var eye = MaterialLibrary.Emissive(UIKit.Gold, 1.9f);
            var body = WorldKit.Box(go.transform, "Body", new Vector3(0, 0.35f * s, 0), new Vector3(0.46f, 0.38f, 0.72f) * s, mat, false).transform;
            var head = WorldKit.Box(go.transform, "Head", new Vector3(0, 0.6f * s, 0.36f * s), new Vector3(0.38f, 0.34f, 0.36f) * s, mat, false).transform;
            WorldKit.Box(go.transform, "EarL", new Vector3(-0.12f * s, 0.84f * s, 0.38f * s), new Vector3(0.1f, 0.16f, 0.08f) * s, dark, false);
            WorldKit.Box(go.transform, "EarR", new Vector3(0.12f * s, 0.84f * s, 0.38f * s), new Vector3(0.1f, 0.16f, 0.08f) * s, dark, false);
            var tail = WorldKit.Box(go.transform, "Tail", new Vector3(0, 0.6f * s, -0.42f * s), new Vector3(0.1f, 0.45f, 0.1f) * s, dark, false, Quaternion.Euler(-30, 0, 0)).transform;
            WorldKit.Box(go.transform, "EyeR", new Vector3(0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.08f, 0.08f, 0.04f) * s, eye, false);
            if (isBoss)
                WorldKit.Box(go.transform, "Patch", new Vector3(-0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.11f, 0.09f, 0.04f) * s, dark, false);
            else
                WorldKit.Box(go.transform, "EyeL", new Vector3(-0.09f * s, 0.64f * s, 0.55f * s), new Vector3(0.08f, 0.08f, 0.04f) * s, eye, false);
            return new LeapingCat { go = go, body = body, head = head, tail = tail };
        }

        static Vector2 WorldToCanvasPos(Camera cam, RectTransform canvasRect, Vector3 worldPos)
        {
            Vector3 sp = cam.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, new Vector2(sp.x, sp.y), null, out var lp);
            return lp;
        }
    }
}
