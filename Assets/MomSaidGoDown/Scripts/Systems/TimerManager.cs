using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// No-Game-Over Arcade Stopwatch + Mama's Patience Escalation Meter:
    /// Calm -> Yellow (GTA HUD list upgrade) -> Orange (little brother Mido chases you!)
    /// -> Red (وضع الطوارئ: 2x Chaos Multiplier, faster hazards, electric comic border).
    /// </summary>
    public class TimerManager : MonoBehaviour
    {
        public static TimerManager Instance { get; private set; }

        public float Limit { get; private set; } = 360f;
        public float Remaining { get; private set; }
        public float Elapsed { get; private set; }
        public bool Running { get; private set; }

        /// <summary>0..1 Mama's Patience heat. Freezes when Bawab Alibi is active.</summary>
        public float Patience01 { get; private set; }
        public PatienceStage Stage { get; private set; } = PatienceStage.Calm;
        public float FrozenSeconds { get; private set; }

        const float YellowAt = 0.35f;
        const float OrangeAt = 0.68f;
        const float RedAt = 0.92f;

        void Awake() { Instance = this; }

        public void StartTimer(float parSeconds)
        {
            Limit = Mathf.Max(60f, parSeconds);
            Remaining = Limit;
            Elapsed = 0f;
            Patience01 = 0f;
            Stage = PatienceStage.Calm;
            FrozenSeconds = 0f;
            Running = true;
            if (GameManager.Instance != null) GameManager.Instance.Run.chaosMultiplier = 1f;
        }

        public void Stop() { Running = false; }
        public void Resume() { Running = true; }

        public void FreezePatience(float seconds)
        {
            FrozenSeconds = Mathf.Max(FrozenSeconds, seconds);
            UIManager.ComicPop("عم عبده غطّى عليك!", UIKit.Teal);
        }

        /// <summary>Increases Mama's impatience slightly (never causes Game Over).</summary>
        public void Penalty(float seconds)
        {
            Elapsed += seconds;
            if (FrozenSeconds <= 0f)
                Patience01 = Mathf.Clamp01(Patience01 + seconds / Mathf.Max(60f, Limit));
        }

        public void AddTime(float seconds)
        {
            Patience01 = Mathf.Clamp01(Patience01 - seconds / Mathf.Max(60f, Limit));
        }

        void Update()
        {
            if (!Running) return;
            float dt = Time.deltaTime;
            Elapsed += dt;
            Remaining = Mathf.Max(0f, Limit - Elapsed);

            if (FrozenSeconds > 0f)
            {
                FrozenSeconds -= dt;
                return;
            }

            Patience01 = Mathf.Clamp01(Patience01 + dt / Limit);

            PatienceStage next =
                Patience01 >= RedAt ? PatienceStage.Red :
                Patience01 >= OrangeAt ? PatienceStage.Orange :
                Patience01 >= YellowAt ? PatienceStage.Yellow :
                PatienceStage.Calm;

            if (next != Stage)
            {
                Stage = next;
                OnStageReached(Stage);
            }
        }

        void OnStageReached(PatienceStage s)
        {
            switch (s)
            {
                case PatienceStage.Yellow:
                    GameEvents.Raise("patience:yellow");
                    UIManager.MamaToast("إنت فين؟ هات كيس ملح!", "salt");
                    AudioManager.Play("notify");
                    break;
                case PatienceStage.Orange:
                    GameEvents.Raise("patience:orange");
                    UIManager.MamaToast("بعتلك ميدو يجيبك من قفاك!", null);
                    UIManager.ComicPop("ميدو نزل الشارع!", UIKit.Gold);
                    AudioManager.Play("whoosh");
                    GameInput.Rumble(0.35f, 0.45f, 0.25f);
                    break;
                case PatienceStage.Red:
                    if (GameManager.Instance != null) GameManager.Instance.Run.chaosMultiplier = Mathf.Max(2f, GameManager.Instance.Run.chaosMultiplier);
                    GameEvents.Raise("patience:red");
                    UIManager.MamaToast("وضع الطوارئ! ×2 سكور!", null);
                    UIManager.ComicPop("وضع الطوارئ!! ×2", UIKit.Red);
                    AudioManager.Play("carhorn");
                    GameInput.Rumble(0.6f, 0.7f, 0.35f);
                    break;
            }
        }

        public static string Format(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
    }
}
