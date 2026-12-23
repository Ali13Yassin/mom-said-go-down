using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Mama's 2 rare, punchy visual interrupts — rebuilt from scratch using the live 3D CinematicQTE engine
    /// (Detroit: Become Human / Until Dawn style, zero abstract 2D slider boxes!):
    /// 1. «فيديو كول على غفلة!» — Live 3D selfie frame + Until Dawn "Hold Steady" check for 3.6s.
    /// 2. «اكتم الدوشة!» — Snappy 3-beat Detroit slow-mo QTE chain right in the 3D Cairo street!
    /// </summary>
    public static class MamaSkillChecks
    {
        public static void TriggerRandomCheck(string contextLabel = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            if (ModeSwitchManager.Instance != null && ModeSwitchManager.Instance.Active) return;
            if (Random.value < 0.5f)
                TriggerVideoCall(contextLabel);
            else
                TriggerMuteNoise();
        }

        public static void TriggerVideoCall(string chaosLabel = null)
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(qte => VideoCall3DRoutine(qte, chaosLabel ?? "دوشة الشارع!"));
        }

        public static void TriggerMuteNoise()
        {
            if (CinematicQTE.Instance == null || CinematicQTE.Instance.Active) return;
            CinematicQTE.Instance.RunSequence(MuteNoiseDetroitRoutine);
        }

        static IEnumerator VideoCall3DRoutine(CinematicQTE qte, string chaosLabel)
        {
            AudioManager.Play("ring", 0.85f);
            UIManager.MamaToast("فيديو كول على غفلة! إنت فين يا واد؟!", null);

            // Live 3D phone-call bezel over the actual Cairo/Alexandria street!
            var stage = qte.transform.Find("CinematicQTE_UI/Root/Stage") as RectTransform;
            if (stage != null)
            {
                var pip = UIKit.Bordered(stage, "MamaPiP", Pal.H("#123C38"), UIKit.Gold, 5f);
                UIKit.Place(pip.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-46, -110), new Vector2(280, 140));
                var pipLbl = UIKit.Label(pip.transform, "ماما (فيديو لايف)\n«إيه اللي وراك ده؟»", 22, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
                UIKit.Stretch((RectTransform)pipLbl.transform, 8, 8, 8, 8);
            }

            bool won = false;
            yield return qte.HoldSteady("خبّي «" + chaosLabel + "» وراك برغيف العيش!", 3.6f, 2.0f, r => won = r, stage);

            if (won)
            {
                MoneyManager.AddScore(500, "صدّقتك ماما!");
                UIManager.MamaToast("ماشي يا حبيبي، متتأخرش!", null);
            }
            else
            {
                TimerManager.Instance?.Penalty(16f);
                UIManager.MamaToast("هو إيه اللي وراك ده؟! 👀", null);
            }
            yield return new WaitForSecondsRealtime(0.45f);
        }

        static IEnumerator MuteNoiseDetroitRoutine(CinematicQTE qte)
        {
            AudioManager.Play("carhorn", 0.75f);
            UIManager.MamaToast("إيه الزمارة والدوشة دي كلها؟!", null);
            yield return new WaitForSecondsRealtime(0.25f);

            int hits = 0;

            // Beat 1: Duck under awning (Stick Flick Down)
            QteGrade g1 = QteGrade.Miss;
            yield return qte.StickFlick("وطّي ورا التندة!", QteDirection.Down, 1.45f, new Vector2(-180, 40), g => g1 = g, 0.28f);
            if (g1 != QteGrade.Miss) hits++;

            // Beat 2: Slam hand over phone mic (Timing Ring RB / F)
            QteGrade g2 = QteGrade.Miss;
            yield return qte.TimingRing("اكتم المايك بإيدك!", "special", 1.35f, new Vector2(190, 20), g => g2 = g, 0.24f);
            if (g2 != QteGrade.Miss) hits++;

            // Beat 3: Yell "Signal is breaking up!" (Timing Ring A / Space)
            QteGrade g3 = QteGrade.Miss;
            yield return qte.TimingRing("قول: «آلو؟ الشبكة بتقطع!»", "jump", 1.25f, new Vector2(0, -30), g => g3 = g, 0.22f);
            if (g3 != QteGrade.Miss) hits++;

            if (hits >= 2)
            {
                AudioManager.Play("success", 0.9f);
                MoneyManager.AddScore(hits == 3 ? 650 : 400, hits == 3 ? "تمثيل أوسكار!!" : "عدّت على خير!");
                UIManager.MamaToast("طيب طيب الشبكة وحشة... هات العيش وتعالى!", null);
            }
            else
            {
                AudioManager.Play("fail", 0.85f);
                TimerManager.Instance?.Penalty(16f);
                UIManager.MamaToast("أنا سامعة فرح شعبي وتوك توك!!", null);
            }
            yield return new WaitForSecondsRealtime(0.4f);
        }
    }
}
