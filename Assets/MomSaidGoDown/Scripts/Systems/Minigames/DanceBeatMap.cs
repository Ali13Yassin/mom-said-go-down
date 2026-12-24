using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    public enum DanceMoveType
    {
        None = 0,
        Spin = 1,          // Left Stick Circle (↻ LS)
        ShoulderShake = 2, // Right Stick Flick (⇄ RS)
        Footwork = 3,      // Alternating LT / RT
        SharpFreeze = 4    // Hold Both LT + RT
    }

    /// <summary>
    /// Editable beat map & swappable song loader for «رقص عريس الجنة إسكندراني».
    /// Drop any Alexandrian shaabi / mahraganat track at Resources/Audio/alex_dance_song.mp3
    /// and adjust bpm / firstBeatOffset here to sync perfectly!
    /// </summary>
    [Serializable]
    public class DanceBeatMap
    {
        public string songResourceName = "alex_dance_song";
        public float bpm = 124f;
        public float firstBeatOffset = 0.0f;
        public int beatsPerMove = 2; // 1 dance move every 2 beats (groovy, readable pace)
        public float perfectWindowSec = 0.18f;
        public float goodWindowSec = 0.34f;

        public float SecondsPerBeat => 60f / Mathf.Max(40f, bpm);

        /// <summary>Editable combo definitions per round (Round 1 = 3 moves, Round 2 = 4, Round 3 = 5).</summary>
        public List<DanceMoveType[]> roundCombos = new List<DanceMoveType[]>
        {
            new[] { DanceMoveType.ShoulderShake, DanceMoveType.Footwork, DanceMoveType.Spin },
            new[] { DanceMoveType.Footwork, DanceMoveType.ShoulderShake, DanceMoveType.Spin, DanceMoveType.SharpFreeze },
            new[] { DanceMoveType.Spin, DanceMoveType.Footwork, DanceMoveType.ShoulderShake, DanceMoveType.Footwork, DanceMoveType.SharpFreeze }
        };

        /// <summary>Loads the user's swappable song from Resources/Audio/alex_dance_song, or creates a crisp tabla+clap rhythm loop at bpm.</summary>
        public AudioClip LoadOrSynthesizeTrack()
        {
            var custom = Resources.Load<AudioClip>("Audio/" + songResourceName);
            if (custom != null) return custom;
            return SynthesizeShaabiBeatLoop(bpm);
        }

        /// <summary>Clean rhythmic Alexandrian tabla + crowd-clap fallback loop synced to exact BPM when no external song is present.</summary>
        static AudioClip SynthesizeShaabiBeatLoop(float bpm)
        {
            int sr = 44100;
            float spb = 60f / bpm;
            int totalBeats = 16;
            int len = Mathf.RoundToInt(sr * spb * totalBeats);
            var data = new float[len];

            for (int b = 0; b < totalBeats; b++)
            {
                int start = Mathf.RoundToInt(b * spb * sr);
                bool dum = (b % 4 == 0 || b % 4 == 2); // Deep darbuka Dum
                bool tak = (b % 4 == 1 || b % 4 == 3); // Sharp Tak + crowd clap

                int hitLen = Mathf.Min(len - start, sr / 5);
                for (int i = 0; i < hitLen; i++)
                {
                    float t = i / (float)sr;
                    float env = Mathf.Exp(-t * (dum ? 16f : 28f));
                    float sig = 0f;
                    if (dum)
                    {
                        float freq = Mathf.Lerp(135f, 58f, Mathf.Clamp01(t * 18f));
                        sig = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.55f;
                    }
                    if (tak)
                    {
                        float noise = (Mathf.Sin(i * 12.9898f) * 43758.5453f);
                        noise = (noise - Mathf.Floor(noise)) * 2f - 1f;
                        sig += noise * env * 0.28f + Mathf.Sin(2f * Mathf.PI * 420f * t) * env * 0.22f;
                    }
                    data[start + i] = Mathf.Clamp(data[start + i] + sig, -0.95f, 0.95f);
                }
            }

            var clip = AudioClip.Create("ShaabiBeatFallback", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static string MoveNameAr(DanceMoveType m)
        {
            switch (m)
            {
                case DanceMoveType.Spin:          return "اللفة!";
                case DanceMoveType.ShoulderShake: return "هزّة الكتف!";
                case DanceMoveType.Footwork:      return "الخُطوة السريعة!";
                case DanceMoveType.SharpFreeze:   return "وقفة ثابتة!";
                default:                          return "";
            }
        }

        public static string MoveGlyph(DanceMoveType m)
        {
            bool pad = GameInput.UsingGamepad;
            switch (m)
            {
                case DanceMoveType.Spin:          return pad ? "↻ LS" : "[E]";
                case DanceMoveType.ShoulderShake: return pad ? "⇄ RS" : "[J/L]";
                case DanceMoveType.Footwork:      return pad ? "LT↔RT" : "[Q↔Shift]";
                case DanceMoveType.SharpFreeze:   return pad ? "LT+RT" : "[Space]";
                default:                          return "";
            }
        }

        public static Color MoveColor(DanceMoveType m)
        {
            switch (m)
            {
                case DanceMoveType.Spin:          return Pal.H("#00ACC1");
                case DanceMoveType.ShoulderShake: return Pal.H("#FF6F00");
                case DanceMoveType.Footwork:      return UIKit.Green;
                case DanceMoveType.SharpFreeze:   return Pal.H("#D500F9");
                default:                          return UIKit.Gold;
            }
        }
    }
}
