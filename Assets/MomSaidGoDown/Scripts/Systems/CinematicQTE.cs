using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public enum QteGrade { Miss = 0, Good = 1, Perfect = 2 }
    public enum QteDirection { Left, Right, Up, Down }

    /// <summary>
    /// Detroit: Become Human / Until Dawn style 3D Cinematic QTE Engine.
    /// Runs directly over the live 3D world with smooth slow-motion time dilation,
    /// letterbox bars, hitstop, haptic rumble, and crystal-clear dynamic controller glyphs:
    /// - TimingRing: Shrinking outer ring onto a button badge (Perfect / Good / Miss)
    /// - StickFlick: Slow-mo directional flick prompt (LS / WASD)
    /// - HoldSteady: Until Dawn "Don't Move" drifting reticle check
    /// - DualTriggerGauge: Twin LT/RT pressure balance check (reusable in Phases D-E)
    /// </summary>
    public class CinematicQTE : MonoBehaviour
    {
        public static CinematicQTE Instance { get; private set; }
        public bool Active { get; private set; }

        Canvas _canvas;
        RectTransform _root, _topBar, _botBar, _stage;

        void Awake()
        {
            Instance = this;
            BuildCanvas();
        }

        void BuildCanvas()
        {
            var go = new GameObject("CinematicQTE_UI", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 48;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920, 1080);
            sc.matchWidthOrHeight = 0.5f;

            _root = UIKit.Stretch(UIKit.Rect((RectTransform)go.transform, "Root"));
            _topBar = UIKit.Panel(_root, "LetterTop", UIKit.Dark, false).rectTransform;
            UIKit.Place(_topBar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1920, 74));
            _botBar = UIKit.Panel(_root, "LetterBot", UIKit.Dark, false).rectTransform;
            UIKit.Place(_botBar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1920, 74));
            _stage = UIKit.Stretch(UIKit.Rect(_root, "Stage"));
            _root.gameObject.SetActive(false);
        }

        /// <summary>Runs a custom multi-beat QTE coroutine with automatic locking, letterboxing, and time-scale restoration.</summary>
        public void RunSequence(Func<CinematicQTE, IEnumerator> sequence, Action onComplete = null)
        {
            if (Active || sequence == null) return;
            StartCoroutine(SequenceWrapper(sequence, onComplete));
        }

        IEnumerator SequenceWrapper(Func<CinematicQTE, IEnumerator> sequence, Action onComplete)
        {
            Active = true;
            GameManager.Instance?.Lock(this);
            _root.gameObject.SetActive(true);
            UIKit.Clear(_stage);

            yield return StartCoroutine(sequence(this));

            Time.timeScale = 1f;
            UIKit.Clear(_stage);
            _root.gameObject.SetActive(false);
            GameManager.Instance?.Unlock(this);
            Active = false;
            onComplete?.Invoke();
        }

        // ------------------------------------------------------------- 1. Shrinking Timing Ring QTE
        public IEnumerator TimingRing(string promptAr, string actionKey, float duration, Vector2 screenOffset, Action<QteGrade> onResult, float slowMoScale = 0.25f)
        {
            UIKit.Clear(_stage);
            Time.timeScale = slowMoScale;
            AudioManager.Play("whoosh", 0.55f, 1.2f);

            var holder = UIKit.Rect(_stage, "TimingRing");
            UIKit.Place(holder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), screenOffset, new Vector2(360, 360));

            // Shrinking outer timing ring
            var outer = UIKit.Bordered(holder, "OuterRing", new Color(0, 0, 0, 0), UIKit.Gold, 9f);
            outer.sprite = UIKit.Circle; outer.type = Image.Type.Simple;
            var outerFill = outer.transform.Find("Fill");
            if (outerFill != null) outerFill.gameObject.SetActive(false);
            UIKit.Place(outer.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 320));

            // Target sweet-spot ring (inner gold circle)
            var target = UIKit.Bordered(holder, "TargetRing", new Color(0.08f, 0.12f, 0.18f, 0.88f), UIKit.Cream, 6f);
            target.sprite = UIKit.Circle; target.type = Image.Type.Simple;
            var tf = target.transform.Find("Fill")?.GetComponent<Image>();
            if (tf != null) { tf.sprite = UIKit.Circle; tf.type = Image.Type.Simple; }
            UIKit.Place(target.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(146, 146));

            var glyph = UIKit.Label(target.transform, GameInput.Glyph(actionKey), 42, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)glyph.transform);

            var lblBg = UIKit.Bordered(holder, "PromptBg", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(lblBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, -16), new Vector2(520, 56));
            var lbl = UIKit.Label(lblBg.transform, promptAr, 28, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)lbl.transform, 10, 4, 10, 4);

            QteGrade grade = QteGrade.Miss;
            float elapsed = 0f;
            float guard = 0.08f;

            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                float k = Mathf.Clamp01(elapsed / duration);
                float size = Mathf.Lerp(320f, 128f, k);
                outer.rectTransform.sizeDelta = new Vector2(size, size);
                bool inPerfect = k >= 0.55f && k <= 0.92f;
                outer.color = inPerfect ? UIKit.Green : UIKit.Gold;

                if (elapsed > guard && ActionPressed(actionKey))
                {
                    grade = inPerfect ? QteGrade.Perfect : (k >= 0.30f ? QteGrade.Good : QteGrade.Miss);
                    break;
                }
                yield return null;
            }

            yield return ShowFeedbackFlash(holder, grade);
            Time.timeScale = 1f;
            onResult?.Invoke(grade);
        }

        // ------------------------------------------------------------- 2. Directional Stick Flick QTE
        public IEnumerator StickFlick(string promptAr, QteDirection dir, float duration, Vector2 screenOffset, Action<QteGrade> onResult, float slowMoScale = 0.25f)
        {
            UIKit.Clear(_stage);
            Time.timeScale = slowMoScale;
            AudioManager.Play("whoosh", 0.55f, 1.1f);

            var holder = UIKit.Rect(_stage, "StickFlick");
            UIKit.Place(holder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), screenOffset, new Vector2(460, 280));

            var badge = UIKit.Bordered(holder, "DirBadge", Pal.H("#151C28"), UIKit.Gold, 6f);
            UIKit.Place(badge.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 26), new Vector2(180, 180));

            string arrow = dir == QteDirection.Left ? "←" : dir == QteDirection.Right ? "→" : dir == QteDirection.Up ? "↑" : "↓";
            string keyHint = dir == QteDirection.Left ? "A / ←" : dir == QteDirection.Right ? "D / →" : dir == QteDirection.Up ? "W / ↑" : "S / ↓";
            var arrowLbl = UIKit.Label(badge.transform, arrow, 88, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)arrowLbl.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 14), new Vector2(160, 110));
            var subLbl = UIKit.Label(badge.transform, GameInput.UsingGamepad ? "LS " + arrow : keyHint, 22, UIKit.Cream, TextAnchor.LowerCenter, true, true);
            UIKit.Place((RectTransform)subLbl.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(160, 34));

            // Countdown timer bar
            var barBg = UIKit.Bordered(holder, "TimerBar", UIKit.Dark, UIKit.Cream, 3f);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(420, 24));
            var barFill = UIKit.Panel(barBg.transform, "Fill", UIKit.Gold);
            barFill.rectTransform.anchorMin = Vector2.zero; barFill.rectTransform.anchorMax = Vector2.one;
            barFill.rectTransform.offsetMin = new Vector2(3, 3); barFill.rectTransform.offsetMax = new Vector2(-3, -3);

            var promptBg = UIKit.Bordered(holder, "PromptBg", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(promptBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, -42), new Vector2(540, 52));
            var promptLbl = UIKit.Label(promptBg.transform, promptAr, 28, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)promptLbl.transform, 10, 4, 10, 4);

            Vector2 wanted = dir == QteDirection.Left ? Vector2.left : dir == QteDirection.Right ? Vector2.right : dir == QteDirection.Up ? Vector2.up : Vector2.down;
            QteGrade grade = QteGrade.Miss;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                float rem01 = Mathf.Clamp01(1f - elapsed / duration);
                barFill.rectTransform.anchorMax = new Vector2(rem01, 1f);
                barFill.color = rem01 < 0.35f ? UIKit.Red : UIKit.Gold;

                // Pulse arrow toward the wanted direction
                float pulse = Mathf.Sin(elapsed * 18f) * 10f;
                ((RectTransform)arrowLbl.transform).anchoredPosition = new Vector2(wanted.x * pulse, 14f + wanted.y * pulse);

                Vector2 inp = GameInput.Move;
                if (inp.sqrMagnitude < 0.1f) inp = GameInput.RightStick;
                if (Vector2.Dot(inp, wanted) > 0.62f)
                {
                    grade = rem01 > 0.35f ? QteGrade.Perfect : QteGrade.Good;
                    break;
                }
                yield return null;
            }

            yield return ShowFeedbackFlash(holder, grade);
            Time.timeScale = 1f;
            onResult?.Invoke(grade);
        }

        // ------------------------------------------------------------- 3. Until Dawn "Hold Steady" Reticle
        public IEnumerator HoldSteady(string promptAr, float duration, float driftSpeed, Action<bool> onResult, RectTransform customBackdrop = null)
        {
            if (customBackdrop == null) UIKit.Clear(_stage);
            Transform host = customBackdrop != null ? (Transform)customBackdrop : _stage;

            var zone = UIKit.Bordered(host, "SteadyZone", new Color(0.05f, 0.15f, 0.12f, 0.45f), UIKit.Green, 6f);
            zone.sprite = UIKit.Circle; zone.type = Image.Type.Simple;
            var zf = zone.transform.Find("Fill")?.GetComponent<Image>();
            if (zf != null) { zf.sprite = UIKit.Circle; zf.type = Image.Type.Simple; }
            UIKit.Place(zone.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(210, 210));

            var cursor = UIKit.Bordered(host, "SteadyCursor", new Color(1f, 0.85f, 0.2f, 0.85f), UIKit.Dark, 4f);
            cursor.sprite = UIKit.Circle; cursor.type = Image.Type.Simple;
            var cf = cursor.transform.Find("Fill")?.GetComponent<Image>();
            if (cf != null) { cf.sprite = UIKit.Circle; cf.type = Image.Type.Simple; }
            UIKit.Place(cursor.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(56, 56));

            var pBg = UIKit.Bordered(host, "SteadyPrompt", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(pBg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -104), new Vector2(780, 56));
            var pLbl = UIKit.Label(pBg.transform, promptAr + $"  ({GameInput.Glyph("move")})", 26, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)pLbl.transform, 10, 4, 10, 4);

            var barBg = UIKit.Bordered(host, "SteadyBar", UIKit.Dark, UIKit.Cream, 3f);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 104), new Vector2(520, 26));
            var barFill = UIKit.Panel(barBg.transform, "Fill", UIKit.Green);
            barFill.rectTransform.anchorMin = Vector2.zero; barFill.rectTransform.anchorMax = new Vector2(0.02f, 1f);
            barFill.rectTransform.offsetMin = new Vector2(3, 3); barFill.rectTransform.offsetMax = new Vector2(-3, -3);

            Vector2 curPos = Vector2.zero;
            float elapsed = 0f, insideTime = 0f;
            float phase = UnityEngine.Random.Range(0f, 6.28f);

            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                Vector2 targetPos = new Vector2(
                    Mathf.Sin(elapsed * driftSpeed + phase) * 165f,
                    Mathf.Cos(elapsed * driftSpeed * 0.72f + phase) * 95f);
                zone.rectTransform.anchoredPosition = targetPos;

                Vector2 inp = GameInput.Move;
                if (inp.sqrMagnitude < 0.02f) inp = GameInput.RightStick;
                curPos += inp * (dt * 440f);
                curPos.x = Mathf.Clamp(curPos.x, -260f, 260f);
                curPos.y = Mathf.Clamp(curPos.y, -170f, 170f);
                cursor.rectTransform.anchoredPosition = curPos;

                float d = Vector2.Distance(curPos, targetPos);
                bool inside = d < 96f;
                if (inside)
                {
                    insideTime += dt;
                    zone.color = UIKit.Green;
                }
                else
                {
                    zone.color = UIKit.Red;
                    GameInput.Rumble(0.28f, 0.45f, 0.05f);
                }

                barFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(insideTime / (duration * 0.62f)), 1f);
                yield return null;
            }

            bool won = insideTime >= duration * 0.60f;
            AudioManager.Play(won ? "success" : "fail", 0.85f);
            onResult?.Invoke(won);
        }

        // ------------------------------------------------------------- 4. Curved / Twin Dual-Trigger Pressure Gauge
        public IEnumerator DualTriggerGauge(string promptAr, float duration, Action<bool> onResult)
        {
            UIKit.Clear(_stage);
            var panel = UIKit.Bordered(_stage, "DualTrigger", Pal.H("#141A24"), UIKit.Gold, 5f);
            UIKit.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -140), new Vector2(720, 210));
            var title = UIKit.Label(panel.transform, promptAr + "  (LT / RT  أو  Q / Shift)", 26, UIKit.Gold, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(680, 42));

            Image MakeMeter(float y, string lbl)
            {
                var bg = UIKit.Bordered(panel.transform, "M_" + lbl, UIKit.Dark, UIKit.Cream, 2f);
                UIKit.Place(bg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(580, 34));
                var sweet = UIKit.Panel(bg.transform, "Sweet", new Color(0.2f, 0.85f, 0.35f, 0.35f), false);
                UIKit.Place(sweet.rectTransform, new Vector2(0.62f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(140, 28));
                var fill = UIKit.Panel(bg.transform, "Fill", UIKit.Teal);
                fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(0.05f, 1f);
                fill.rectTransform.offsetMin = new Vector2(2, 2); fill.rectTransform.offsetMax = new Vector2(-2, -2);
                return fill;
            }
            var lFill = MakeMeter(14f, "LT");
            var rFill = MakeMeter(-36f, "RT");

            float lVal = 0f, rVal = 0f, elapsed = 0f, sweetTime = 0f;
            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                float lt = GameInput.LeftTrigger;
                float rt = GameInput.RightTrigger;
                lVal = Mathf.MoveTowards(lVal, lt, dt * 2.2f);
                rVal = Mathf.MoveTowards(rVal, rt, dt * 2.2f);
                lFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(lVal), 1f);
                rFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(rVal), 1f);

                bool lOk = lVal >= 0.45f && lVal <= 0.80f;
                bool rOk = rVal >= 0.45f && rVal <= 0.80f;
                lFill.color = lOk ? UIKit.Green : UIKit.Teal;
                rFill.color = rOk ? UIKit.Green : UIKit.Gold;
                if (lOk && rOk) { sweetTime += dt; GameInput.Rumble(0.15f, 0.3f, 0.04f); }
                yield return null;
            }

            bool won = sweetTime >= duration * 0.45f;
            AudioManager.Play(won ? "success" : "fail", 0.85f);
            onResult?.Invoke(won);
        }

        // ------------------------------------------------------------- 5. Zero-Text World-Anchored Timing Ring (tracks a 3D object!)
        public IEnumerator WorldRingPrompt(Transform trackTarget, Vector3 worldOffset, string actionKey, float duration, Action<QteGrade> onResult, float slowMoScale = 0.22f)
        {
            UIKit.Clear(_stage);
            Time.timeScale = slowMoScale;
            var cam = Camera.main;

            var holder = UIKit.Rect(_stage, "WorldRing");
            UIKit.Place(holder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(280, 280));

            var outer = UIKit.Bordered(holder, "OuterRing", new Color(0, 0, 0, 0), UIKit.Gold, 9f);
            outer.sprite = UIKit.Circle; outer.type = Image.Type.Simple;
            var of = outer.transform.Find("Fill"); if (of != null) of.gameObject.SetActive(false);
            UIKit.Place(outer.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 260));

            var inner = UIKit.Bordered(holder, "InnerRing", new Color(0.08f, 0.12f, 0.18f, 0.88f), UIKit.Cream, 6f);
            inner.sprite = UIKit.Circle; inner.type = Image.Type.Simple;
            var inf = inner.transform.Find("Fill")?.GetComponent<Image>();
            if (inf != null) { inf.sprite = UIKit.Circle; inf.type = Image.Type.Simple; }
            UIKit.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(124, 124));

            var glyph = UIKit.Label(inner.transform, GameInput.Glyph(actionKey), 40, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)glyph.transform);

            QteGrade grade = QteGrade.Miss;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                if (cam != null && trackTarget != null)
                {
                    Vector3 sp = cam.WorldToScreenPoint(trackTarget.position + worldOffset);
                    if (sp.z > 0.1f && RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, new Vector2(sp.x, sp.y), null, out var lp))
                        holder.anchoredPosition = new Vector2(Mathf.Clamp(lp.x, -760f, 760f), Mathf.Clamp(lp.y, -380f, 380f));
                }
                float k = Mathf.Clamp01(elapsed / duration);
                float sz = Mathf.Lerp(260f, 110f, k);
                outer.rectTransform.sizeDelta = new Vector2(sz, sz);
                bool perf = k >= 0.48f && k <= 0.92f;
                outer.color = perf ? UIKit.Green : UIKit.Gold;

                if (elapsed > 0.06f && ActionPressed(actionKey))
                {
                    grade = perf ? QteGrade.Perfect : (k >= 0.25f ? QteGrade.Good : QteGrade.Miss);
                    break;
                }
                yield return null;
            }

            yield return ShowFeedbackFlash(holder, grade);
            Time.timeScale = 1f;
            onResult?.Invoke(grade);
        }

        static bool ActionPressed(string actionKey)
        {
            switch (actionKey)
            {
                case "jump":     return GameInput.JumpPressed;
                case "interact": return GameInput.InteractPressed;
                case "cancel":   return GameInput.CancelPressed;
                case "special":  return GameInput.RightBumperPressed;
                case "guard":    return GameInput.LeftBumperPressed;
                default:         return GameInput.JumpPressed || GameInput.InteractPressed;
            }
        }

        IEnumerator ShowFeedbackFlash(RectTransform holder, QteGrade grade)
        {
            string txt = grade == QteGrade.Perfect ? "PERFECT!!" : grade == QteGrade.Good ? "تمام!" : "راحت عليك!";
            Color col = grade == QteGrade.Perfect ? UIKit.Gold : grade == QteGrade.Good ? UIKit.Green : UIKit.Red;
            AudioManager.Play(grade == QteGrade.Miss ? "fail" : "hit", 0.85f, grade == QteGrade.Perfect ? 1.3f : 1.0f);
            GameInput.Rumble(grade == QteGrade.Miss ? 0.5f : 0.25f, grade == QteGrade.Perfect ? 0.7f : 0.35f, 0.14f);

            var pop = UIKit.Bordered(holder, "GradePop", col, UIKit.Dark, 5f);
            UIKit.Place(pop.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 86));
            pop.rectTransform.localRotation = Quaternion.Euler(0, 0, -4f);
            var lbl = UIKit.Label(pop.transform, txt, 42, col == UIKit.Gold ? UIKit.Dark : Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)lbl.transform);
            yield return new WaitForSecondsRealtime(0.32f);
        }
    }
}
