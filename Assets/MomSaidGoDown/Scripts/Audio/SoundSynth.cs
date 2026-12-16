using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Procedural sound design: every clip in the game can be synthesised here. The editor
    /// builder exports these as WAV files into Resources/Audio, so they can be replaced by real
    /// recordings with the same file names.
    /// </summary>
    public static class SoundSynth
    {
        public const int Rate = 22050;

        public static readonly string[] AllClipNames =
        {
            "click", "interact", "coin", "step", "jump", "land", "ring", "honk", "carhorn", "hit", "success",
            "fail", "ding", "clunk", "bark", "error", "pickup", "whoosh", "tick", "door", "momvoice", "npcvoice",
            "amb_street", "amb_home", "amb_shop", "music_menu", "music_game", "kick", "notify"
        };

        public static float[] Generate(string name)
        {
            var rng = new System.Random(name.GetHashCode());
            switch (name)
            {
                case "click": return Tone(1200, 0.05f, 0.4f, Wave.Sine, 40f);
                case "interact": return Concat(Tone(660, 0.07f, 0.4f, Wave.Triangle, 20f), Tone(990, 0.1f, 0.4f, Wave.Triangle, 18f));
                case "coin": return Mix(Tone(1318, 0.35f, 0.35f, Wave.Sine, 9f), Delay(Tone(1760, 0.3f, 0.3f, Wave.Sine, 9f), 0.07f));
                case "pickup": return Concat(Tone(520, 0.06f, 0.4f, Wave.Square, 25f), Tone(780, 0.09f, 0.35f, Wave.Square, 20f));
                case "step": return Noise(0.07f, 0.35f, rng, 45f, 0.15f);
                case "jump": return Sweep(300, 700, 0.18f, 0.35f, Wave.Triangle);
                case "land": return Mix(Noise(0.12f, 0.4f, rng, 30f, 0.08f), Tone(90, 0.12f, 0.5f, Wave.Sine, 25f));
                case "kick": return Mix(Noise(0.08f, 0.5f, rng, 50f, 0.2f), Tone(140, 0.1f, 0.6f, Wave.Sine, 30f));
                case "ring": return Ring();
                case "notify": return Concat(Tone(880, 0.09f, 0.35f, Wave.Sine, 12f), Tone(1175, 0.16f, 0.35f, Wave.Sine, 10f));
                case "honk": return Vibrato(Tone(420, 0.38f, 0.45f, Wave.Square, 3f), 7f, 0.04f);
                case "carhorn": return Mix(Tone(350, 0.45f, 0.3f, Wave.Square, 2f), Tone(440, 0.45f, 0.3f, Wave.Square, 2f));
                case "hit": return Mix(Noise(0.25f, 0.6f, rng, 14f, 0.3f), Sweep(400, 80, 0.3f, 0.5f, Wave.Square));
                case "success": return Concat(Tone(523, 0.1f, 0.35f, Wave.Triangle, 8f), Tone(659, 0.1f, 0.35f, Wave.Triangle, 8f), Tone(784, 0.1f, 0.35f, Wave.Triangle, 8f), Tone(1046, 0.35f, 0.4f, Wave.Triangle, 5f));
                case "fail": return Concat(Sweep(392, 370, 0.3f, 0.4f, Wave.Saw), Sweep(370, 349, 0.3f, 0.4f, Wave.Saw), Sweep(349, 330, 0.3f, 0.4f, Wave.Saw), Vibrato(Sweep(330, 300, 0.8f, 0.4f, Wave.Saw), 6f, 0.03f));
                case "ding": return Mix(Tone(880, 1.0f, 0.35f, Wave.Sine, 3f), Tone(1760, 0.8f, 0.12f, Wave.Sine, 4f));
                case "clunk": return Concat(Mix(Noise(0.3f, 0.7f, rng, 10f, 0.05f), Tone(55, 0.4f, 0.8f, Wave.Square, 6f)), Rattle(rng));
                case "bark": return Concat(Bark(rng), Silence(0.08f), Bark(rng));
                case "error": return Concat(Tone(220, 0.12f, 0.4f, Wave.Square, 10f), Tone(180, 0.2f, 0.4f, Wave.Square, 8f));
                case "whoosh": return Noise(0.4f, 0.4f, rng, 5f, 0.6f, true);
                case "tick": return Tone(2000, 0.03f, 0.3f, Wave.Square, 60f);
                case "door": return Concat(Sweep(200, 140, 0.25f, 0.3f, Wave.Saw), Noise(0.1f, 0.5f, rng, 30f, 0.1f));
                case "momvoice": return Chatter(rng, 340f, 1.1f, 0.35f);
                case "npcvoice": return Chatter(rng, 190f, 1.0f, 0.35f);
                case "amb_street": return StreetAmbience(rng);
                case "amb_home": return RoomTone(rng, 0.05f);
                case "amb_shop": return ShopAmbience(rng);
                case "music_menu": return Music(rng, 96, true);
                case "music_game": return Music(rng, 112, false);
            }
            return Tone(440, 0.1f, 0.3f, Wave.Sine, 10f);
        }

        public static AudioClip CreateClip(string name)
        {
            var data = Generate(name);
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // ----------------------------------------------------------- primitives
        public enum Wave { Sine, Square, Triangle, Saw }

        static float Osc(Wave w, float phase)
        {
            float p = phase - Mathf.Floor(phase);
            switch (w)
            {
                case Wave.Square: return p < 0.5f ? 0.6f : -0.6f;
                case Wave.Triangle: return 4f * Mathf.Abs(p - 0.5f) - 1f;
                case Wave.Saw: return (2f * p - 1f) * 0.6f;
                default: return Mathf.Sin(p * Mathf.PI * 2f);
            }
        }

        static float[] Tone(float freq, float dur, float vol, Wave w, float decay)
        {
            int n = (int)(dur * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 400f);
                d[i] = Osc(w, freq * t) * vol * env;
            }
            return Fade(d);
        }

        static float[] Sweep(float f0, float f1, float dur, float vol, Wave w)
        {
            int n = (int)(dur * Rate);
            var d = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)n;
                float f = Mathf.Lerp(f0, f1, k);
                phase += f / Rate;
                d[i] = Osc(w, phase) * vol * Mathf.Min(1f, k * 30f) * Mathf.Min(1f, (1f - k) * 10f);
            }
            return d;
        }

        static float[] Noise(float dur, float vol, System.Random r, float decay, float lowpass, bool swell = false)
        {
            int n = (int)(dur * Rate);
            var d = new float[n];
            float y = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float x = (float)(r.NextDouble() * 2 - 1);
                y += (x - y) * lowpass;
                float env = swell ? Mathf.Sin(Mathf.PI * i / n) : Mathf.Exp(-t * decay);
                d[i] = y * vol * env * 2f;
            }
            return Fade(d);
        }

        static float[] Silence(float dur) => new float[(int)(dur * Rate)];

        static float[] Concat(params float[][] parts)
        {
            int n = 0; foreach (var p in parts) n += p.Length;
            var d = new float[n]; int o = 0;
            foreach (var p in parts) { Array.Copy(p, 0, d, o, p.Length); o += p.Length; }
            return d;
        }

        static float[] Mix(params float[][] parts)
        {
            int n = 0; foreach (var p in parts) n = Mathf.Max(n, p.Length);
            var d = new float[n];
            foreach (var p in parts) for (int i = 0; i < p.Length; i++) d[i] += p[i];
            return d;
        }

        static float[] Delay(float[] src, float sec)
        {
            int off = (int)(sec * Rate);
            var d = new float[src.Length + off];
            Array.Copy(src, 0, d, off, src.Length);
            return d;
        }

        static float[] Vibrato(float[] src, float rate, float depth)
        {
            var d = new float[src.Length];
            for (int i = 0; i < src.Length; i++)
            {
                float t = i / (float)Rate;
                float idx = i + Mathf.Sin(t * rate * Mathf.PI * 2f) * depth * Rate * 0.01f;
                int a = Mathf.Clamp((int)idx, 0, src.Length - 1);
                d[i] = src[a];
            }
            return d;
        }

        static float[] Fade(float[] d)
        {
            int f = Mathf.Min(64, d.Length / 4);
            for (int i = 0; i < f; i++) { d[d.Length - 1 - i] *= i / (float)f; }
            return d;
        }

        // ----------------------------------------------------------- composite sounds
        static float[] Ring()
        {
            // Old-school phone ring: two 0.4s bursts of 440+480 Hz modulated at 20 Hz, then a pause.
            float dur = 2.0f; int n = (int)(dur * Rate);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                bool on = (t < 0.4f) || (t > 0.6f && t < 1.0f);
                if (!on) continue;
                float mod = Mathf.Sin(t * 20f * Mathf.PI * 2f) > 0 ? 1f : 0.3f;
                d[i] = (Mathf.Sin(t * 440 * Mathf.PI * 2) + Mathf.Sin(t * 480 * Mathf.PI * 2)) * 0.18f * mod;
            }
            return d;
        }

        static float[] Rattle(System.Random r)
        {
            var parts = new List<float[]>();
            for (int i = 0; i < 6; i++) { parts.Add(Noise(0.04f, 0.4f, r, 40f, 0.4f)); parts.Add(Silence(0.03f + (float)r.NextDouble() * 0.05f)); }
            return Concat(parts.ToArray());
        }

        static float[] Bark(System.Random r)
        {
            int n = (int)(0.16f * Rate);
            var d = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)n;
                float f = Mathf.Lerp(520, 300, k);
                phase += f / Rate;
                float env = Mathf.Sin(Mathf.PI * Mathf.Pow(k, 0.5f));
                float noise = (float)(r.NextDouble() * 2 - 1) * 0.3f;
                d[i] = (Osc(Wave.Saw, phase) + noise) * env * 0.6f;
            }
            return d;
        }

        /// <summary>Gibberish "voice" made of formant-ish syllables (Animal-Crossing style).</summary>
        static float[] Chatter(System.Random r, float basePitch, float dur, float vol)
        {
            int n = (int)(dur * Rate);
            var d = new float[n];
            int i = 0;
            while (i < n)
            {
                int syl = (int)((0.06f + r.NextDouble() * 0.07f) * Rate);
                float pitch = basePitch * (0.85f + (float)r.NextDouble() * 0.4f);
                float formant = 2f + (float)r.NextDouble() * 2.5f;
                for (int k = 0; k < syl && i < n; k++, i++)
                {
                    float t = k / (float)Rate;
                    float env = Mathf.Sin(Mathf.PI * k / syl);
                    float s = Osc(Wave.Square, pitch * t) * 0.5f + Mathf.Sin(pitch * formant * t * Mathf.PI * 2) * 0.5f;
                    d[i] = s * env * vol;
                }
                int gap = (int)(r.NextDouble() * 0.03f * Rate);
                i += gap;
            }
            return d;
        }

        static float[] RoomTone(System.Random r, float vol)
        {
            int n = 6 * Rate; var d = new float[n]; float y = 0;
            for (int i = 0; i < n; i++) { y += ((float)(r.NextDouble() * 2 - 1) - y) * 0.02f; d[i] = y * vol * 4f; }
            return Loopify(d);
        }

        static float[] StreetAmbience(System.Random r)
        {
            int n = 10 * Rate; var d = new float[n];
            float y = 0, y2 = 0;
            for (int i = 0; i < n; i++)
            {
                float x = (float)(r.NextDouble() * 2 - 1);
                y += (x - y) * 0.015f;           // distant traffic rumble
                y2 += (x - y2) * 0.12f;          // crowd hiss
                float t = i / (float)Rate;
                float murmur = y2 * (0.5f + 0.5f * Mathf.Sin(t * 3.1f) * Mathf.Sin(t * 1.7f + 1f));
                d[i] = y * 0.9f + murmur * 0.12f;
            }
            // distant horns and tuk-tuk beeps
            for (int h = 0; h < 5; h++)
            {
                var horn = h % 2 == 0 ? Generate("honk") : Generate("carhorn");
                int at = (int)(r.NextDouble() * (n - horn.Length));
                float g = 0.12f + (float)r.NextDouble() * 0.1f;
                for (int k = 0; k < horn.Length; k++) d[at + k] += horn[k] * g;
            }
            // chatter snippets
            for (int c = 0; c < 6; c++)
            {
                var ch = Chatter(r, 160 + (float)r.NextDouble() * 200, 0.7f, 0.05f);
                int at = (int)(r.NextDouble() * (n - ch.Length));
                for (int k = 0; k < ch.Length; k++) d[at + k] += ch[k];
            }
            return Loopify(d);
        }

        static float[] ShopAmbience(System.Random r)
        {
            int n = 8 * Rate; var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = Mathf.Sin(t * 100f * Mathf.PI * 2) * 0.02f + Mathf.Sin(t * 50f * Mathf.PI * 2) * 0.03f;
            }
            for (int c = 0; c < 5; c++)
            {
                var ch = Chatter(r, 180 + (float)r.NextDouble() * 180, 0.8f, 0.04f);
                int at = (int)(r.NextDouble() * (n - ch.Length));
                for (int k = 0; k < ch.Length; k++) d[at + k] += ch[k];
            }
            var beep = Tone(1800, 0.08f, 0.08f, Wave.Sine, 5f);
            for (int b = 0; b < 3; b++) { int at = (int)(r.NextDouble() * (n - beep.Length)); for (int k = 0; k < beep.Length; k++) d[at + k] += beep[k]; }
            return Loopify(d);
        }

        static float[] Loopify(float[] d)
        {
            int f = Rate / 2;
            for (int i = 0; i < f; i++)
            {
                float k = i / (float)f;
                d[i] = d[i] * k + d[d.Length - f + i] * (1 - k);
            }
            var o = new float[d.Length - f];
            Array.Copy(d, 0, o, 0, o.Length);
            return o;
        }

        /// <summary>
        /// Light-hearted Egyptian-flavoured loop: plucked (Karplus-Strong) melody in maqam Hijaz
        /// over a maqsum darbuka rhythm (doum-tak-_-tak-doum-_-tak-_).
        /// </summary>
        static float[] Music(System.Random r, int bpm, bool calm)
        {
            float beat = 60f / bpm;
            int bars = 8;
            float barDur = beat * 4;
            int n = (int)(bars * barDur * Rate);
            var d = new float[n];
            // Hijaz on D: D Eb F# G A Bb C D
            float[] scale = { 293.66f, 311.13f, 369.99f, 392.00f, 440.00f, 466.16f, 523.25f, 587.33f, 622.25f, 739.99f };
            int[] melody = calm
                ? new[] { 0, 2, 3, 4, 3, 2, 1, 0, 4, 5, 4, 3, 2, 3, 1, 0, 2, 3, 4, 6, 5, 4, 3, 2, 3, 4, 3, 2, 1, 2, 1, 0 }
                : new[] { 4, 4, 5, 4, 3, 2, 3, 4, 2, 1, 0, 1, 2, 3, 2, 1, 4, 5, 6, 7, 6, 5, 4, 3, 2, 3, 4, 2, 1, 1, 0, 0 };
            int steps = bars * 8; // eighth notes
            float eighth = beat / 2f;
            for (int s = 0; s < steps; s++)
            {
                int note = melody[(s / 2) % melody.Length];
                bool play = calm ? s % 2 == 0 : (s % 2 == 0 || r.NextDouble() < 0.35);
                if (!play) continue;
                var pl = Pluck(scale[note] * (calm ? 1f : 1f), eighth * 1.8f, 0.22f, r);
                int at = (int)(s * eighth * Rate);
                for (int k = 0; k < pl.Length && at + k < n; k++) d[at + k] += pl[k];
            }
            // bass doum on the root
            // maqsum: D T . T D . T .
            string pattern = "DT.TD.T.";
            for (int bar = 0; bar < bars; bar++)
            {
                for (int k = 0; k < 8; k++)
                {
                    char c = pattern[k];
                    if (c == '.') continue;
                    int at = (int)((bar * barDur + k * eighth) * Rate);
                    float[] hit = c == 'D' ? Mix(Tone(80, 0.25f, calm ? 0.35f : 0.5f, Wave.Sine, 12f), Tone(160, 0.08f, 0.1f, Wave.Sine, 30f))
                                           : Mix(Noise(0.06f, calm ? 0.18f : 0.28f, r, 60f, 0.6f), Tone(900, 0.04f, 0.08f, Wave.Sine, 60f));
                    for (int q = 0; q < hit.Length && at + q < n; q++) d[at + q] += hit[q];
                }
                // riq jingle
                if (!calm)
                    for (int k = 1; k < 8; k += 2)
                    {
                        int at = (int)((bar * barDur + k * eighth) * Rate);
                        var j = Noise(0.05f, 0.08f, r, 50f, 0.9f);
                        for (int q = 0; q < j.Length && at + q < n; q++) d[at + q] += j[q];
                    }
            }
            // soft drone
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] += Mathf.Sin(t * 146.83f * Mathf.PI * 2) * 0.03f + Mathf.Sin(t * 220f * Mathf.PI * 2) * 0.015f;
                d[i] = (float)Math.Tanh(d[i] * 1.2f) * 0.8f;
            }
            return d;
        }

        static float[] Pluck(float freq, float dur, float vol, System.Random r)
        {
            int n = (int)(dur * Rate);
            int period = Mathf.Max(2, (int)(Rate / freq));
            var buf = new float[period];
            for (int i = 0; i < period; i++) buf[i] = (float)(r.NextDouble() * 2 - 1);
            var d = new float[n];
            int idx = 0;
            for (int i = 0; i < n; i++)
            {
                float v = buf[idx];
                int nx = (idx + 1) % period;
                buf[idx] = 0.497f * (v + buf[nx]);
                idx = nx;
                d[i] = v * vol * Mathf.Min(1f, (n - i) / 400f);
            }
            return d;
        }

        // ----------------------------------------------------------- WAV export (editor)
        public static byte[] ToWav(float[] data)
        {
            int byteCount = data.Length * 2;
            var bytes = new byte[44 + byteCount];
            void W(int o, string s) { for (int i = 0; i < s.Length; i++) bytes[o + i] = (byte)s[i]; }
            void I32(int o, int v) { BitConverter.GetBytes(v).CopyTo(bytes, o); }
            void I16(int o, short v) { BitConverter.GetBytes(v).CopyTo(bytes, o); }
            W(0, "RIFF"); I32(4, 36 + byteCount); W(8, "WAVE"); W(12, "fmt ");
            I32(16, 16); I16(20, 1); I16(22, 1); I32(24, Rate); I32(28, Rate * 2); I16(32, 2); I16(34, 16);
            W(36, "data"); I32(40, byteCount);
            for (int i = 0; i < data.Length; i++)
            {
                short s = (short)(Mathf.Clamp(data[i], -1f, 1f) * 32000);
                I16(44 + i * 2, s);
            }
            return bytes;
        }
    }
}
