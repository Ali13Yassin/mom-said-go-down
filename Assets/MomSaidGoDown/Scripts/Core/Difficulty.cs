using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Difficulty presets (سهل / عادي / صعب). Scales the timers, traffic speed and aggression,
    /// sprint stamina, random-event frequency and how much the shopping bags slow you down.
    /// </summary>
    public static class Difficulty
    {
        public static int Level => Mathf.Clamp(SaveManager.Settings.difficulty, 0, 2);
        public static string NameAr => Level == 0 ? "سهل" : Level == 1 ? "عادي" : "صعب";

        static float Pick(float easy, float normal, float hard) => Level == 0 ? easy : Level == 1 ? normal : hard;

        public static float TimeMul => Pick(1.35f, 1f, 0.8f);
        public static float TrafficSpeed => Pick(0.85f, 1.1f, 1.35f);
        /// <summary>Fraction of speed a vehicle keeps when the player is in front of it (1 = doesn't brake).</summary>
        public static float TrafficBrake => Pick(0.3f, 0.5f, 0.8f);
        public static float StaminaDrain => Pick(0.10f, 0.16f, 0.22f);
        public static float StaminaRegen => Pick(0.35f, 0.26f, 0.2f);
        public static float EventGapMul => Pick(1.4f, 1f, 0.7f);
        public static float BagWeightPerItem => Pick(0.006f, 0.011f, 0.016f);
        public static float HitPenalty => Pick(3f, 5f, 8f);
        public static int ShortChange => Level == 2 ? 20 : 10;

        public static void Cycle()
        {
            SaveManager.Settings.difficulty = (Level + 1) % 3;
            SaveManager.SaveSettings();
        }
    }
}
