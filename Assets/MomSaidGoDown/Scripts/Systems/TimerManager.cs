using UnityEngine;

namespace MomGame
{
    /// <summary>Level countdown: low-time warning + mom's nag call, last-seconds ticking, failure at zero.</summary>
    public class TimerManager : MonoBehaviour
    {
        public static TimerManager Instance { get; private set; }
        public float Limit { get; private set; }
        public float Remaining { get; private set; }
        public float Elapsed { get; private set; }
        public bool Running { get; private set; }
        bool _warned;
        int _lastTick = -1;

        void Awake() { Instance = this; }

        public void StartTimer(float limit)
        {
            Limit = limit; Remaining = limit; Elapsed = 0f; Running = true; _warned = false;
        }

        public void Stop() { Running = false; }
        public void Resume() { Running = true; }

        public void Penalty(float seconds)
        {
            Remaining = Mathf.Max(0f, Remaining - seconds);
            Elapsed += seconds;
        }

        public void AddTime(float seconds) { Remaining += seconds; }

        void Update()
        {
            if (!Running) return;
            float dt = Time.deltaTime;
            Remaining -= dt;
            Elapsed += dt;
            if (!_warned && Remaining <= 60f && Limit > 90f)
            {
                _warned = true;
                GameEvents.Raise("timer_low");
                UIManager.Toast("الوقت قرب يخلص! ماما هتتصل...", UIKit.Red);
                PhoneCallManager.Instance?.Call("nag");
            }
            if (Remaining <= 10f && Remaining > 0f)
            {
                int s = Mathf.CeilToInt(Remaining);
                if (s != _lastTick) { _lastTick = s; AudioManager.Play("tick", 0.7f); }
            }
            if (Remaining <= 0f)
            {
                Remaining = 0f;
                Running = false;
                GameEvents.Raise("timer_out");
                LevelManager.Instance?.Fail("الوقت خلص! ماما قفلت الباب بالترباس... ونزلت هي تجيب العيش.");
            }
        }

        public static string Format(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
    }
}
