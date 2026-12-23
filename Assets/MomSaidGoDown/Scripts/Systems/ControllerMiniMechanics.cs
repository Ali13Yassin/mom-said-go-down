using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Reusable, zero-button-mashing controller mini-mechanics shared across the 12 quests:
    /// 1. AnalogDialRoutine: Find the rumble sweet-spot with Left Stick (haggling, dish tuning, radio).
    /// 2. PendulumRoutine: Swing left/right with momentum and press RB/Space to release (balcony basket).
    /// 3. ShoulderWeaveHelper: Dual-stick torso twist helper for slipping through packed crowds.
    /// </summary>
    public static class ControllerMiniMechanics
    {
        /// <summary>
        /// Runs a tactile Analog Dial sweet-spot mini-game inside parent.
        /// Sets resultOut[0] = true on win, false on timeout.
        /// </summary>
        public static IEnumerator AnalogDialRoutine(RectTransform parent, string titleAr, string hintAr, float duration, bool[] resultOut)
        {
            var win = UIKit.Bordered(parent, "DialWin", UIKit.Cream, UIKit.Dark, 6f);
            UIKit.Place(win.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920, 560));

            var title = UIKit.Label(win.transform, titleAr, 44, UIKit.DeepTeal, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(840, 60));

            var hint = UIKit.Label(win.transform, hintAr, 24, UIKit.Brown, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)hint.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(840, 40));

            // Track bar
            var track = UIKit.Bordered(win.transform, "Track", UIKit.Dark, UIKit.Gold, 4f);
            UIKit.Place(track.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(760, 64));

            float target = Random.Range(0.22f, 0.78f);
            var zone = UIKit.Panel(track.transform, "SweetZone", new Color(0.25f, 0.85f, 0.35f, 0.75f));
            zone.rectTransform.anchorMin = new Vector2(target - 0.08f, 0.1f);
            zone.rectTransform.anchorMax = new Vector2(target + 0.08f, 0.9f);
            zone.rectTransform.offsetMin = Vector2.zero; zone.rectTransform.offsetMax = Vector2.zero;

            var needle = UIKit.Panel(track.transform, "Needle", UIKit.Gold);
            needle.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            needle.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            needle.rectTransform.sizeDelta = new Vector2(18f, 18f);

            var lockBar = UIKit.Panel(win.transform, "LockFill", UIKit.Green);
            UIKit.Place(lockBar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -86), new Vector2(560, 28));
            lockBar.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);

            var timeLbl = UIKit.Label(win.transform, "", 28, UIKit.Red, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)timeLbl.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -140), new Vector2(300, 44));

            float cur = 0.5f, lockTime = 0f, rem = duration;
            bool won = false;
            while (rem > 0f && !won)
            {
                float dt = Time.unscaledDeltaTime;
                rem -= dt;
                float move = GameInput.Move.x;
                if (Mathf.Abs(move) < 0.01f) move = GameInput.RightStick.x;
                cur = Mathf.Clamp01(cur + move * dt * 0.65f);

                needle.rectTransform.anchorMin = new Vector2(cur, 0f);
                needle.rectTransform.anchorMax = new Vector2(cur, 1f);

                float dist = Mathf.Abs(cur - target);
                bool inside = dist <= 0.085f;
                if (inside)
                {
                    lockTime += dt;
                    GameInput.Rumble(0.15f, 0.55f, 0.06f);
                }
                else
                {
                    lockTime = Mathf.Max(0f, lockTime - dt * 0.6f);
                }
                lockBar.rectTransform.sizeDelta = new Vector2(560f * Mathf.Clamp01(lockTime / 1.1f), 28f);
                lockBar.color = inside ? UIKit.Green : UIKit.Gold;
                timeLbl.Set(rem.ToString("0.0") + " ث");

                if (lockTime >= 1.1f) won = true;
                yield return null;
            }

            if (resultOut != null && resultOut.Length > 0) resultOut[0] = won;
            AudioManager.Play(won ? "success" : "fail", 0.85f);
            UIManager.ComicPop(won ? "تمام! ظبطتها!" : "راحت عليك!", won ? UIKit.Green : UIKit.Red);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        /// <summary>
        /// Runs a Pendulum Swing release mini-game (Left Stick momentum + RB/A/Space to release inside the green zone).
        /// </summary>
        public static IEnumerator PendulumRoutine(RectTransform parent, string titleAr, float duration, bool[] resultOut)
        {
            var win = UIKit.Bordered(parent, "PendulumWin", UIKit.Cream, UIKit.Dark, 6f);
            UIKit.Place(win.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920, 620));

            var title = UIKit.Label(win.transform, titleAr, 42, UIKit.DeepTeal, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(840, 56));

            var hint = UIKit.Label(win.transform, $"دوس {GameInput.Glyph("special")} أو {GameInput.Glyph("jump")} لما السبت يدخل المنطقة الخضرا!", 24, UIKit.Brown, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)hint.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(840, 40));

            var zone = UIKit.Panel(win.transform, "TargetZone", new Color(0.2f, 0.85f, 0.35f, 0.45f));
            UIKit.Place(zone.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180, -30), new Vector2(140, 140));

            var pivot = UIKit.Rect(win.transform, "Pivot");
            UIKit.Place(pivot, new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), new Vector2(0, -110), new Vector2(20, 20));
            var rope = UIKit.Panel(pivot, "Rope", UIKit.Brown);
            UIKit.Place(rope.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(12, 310));
            var basket = UIKit.Bordered(rope.transform, "Basket", UIKit.Gold, UIKit.Dark, 4f);
            UIKit.Place(basket.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96, 68));

            float t = 0f, rem = duration;
            bool won = false, released = false;
            while (rem > 0f && !released)
            {
                float dt = Time.unscaledDeltaTime;
                rem -= dt;
                t += dt * 3.1f + GameInput.Move.x * dt * 1.4f;
                float angle = Mathf.Sin(t) * 52f;
                pivot.localRotation = Quaternion.Euler(0, 0, angle);

                if (GameInput.RightBumperPressed || GameInput.JumpPressed)
                {
                    released = true;
                    won = angle > 20f && angle < 48f;
                }
                yield return null;
            }

            if (resultOut != null && resultOut.Length > 0) resultOut[0] = won;
            AudioManager.Play(won ? "success" : "fail", 0.85f);
            GameInput.Rumble(won ? 0.2f : 0.5f, won ? 0.5f : 0.3f, 0.18f);
            UIManager.ComicPop(won ? "السبت وصل!!" : "وقّع الملوخية!", won ? UIKit.Green : UIKit.Red);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        /// <summary>Dual-stick torso twist angle (degrees) for weaving through packed crowds.</summary>
        public static float GetShoulderTwistAngle()
        {
            float rsX = GameInput.RightStick.x;
            return Mathf.Clamp(rsX * 65f, -65f, 65f);
        }
    }
}
