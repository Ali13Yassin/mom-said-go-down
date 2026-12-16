using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Arabic shaping + right-to-left reordering for Unity's legacy UI Text / TextMesh, which
    /// render code points left-to-right and do not join letters. Letters are converted to their
    /// contextual Presentation Forms-B glyphs (isolated / final / initial / medial, lam-alef
    /// ligatures) and each visual line is reversed while keeping Latin words and numbers LTR.
    /// Word wrapping is done here (in logical order) because Unity would wrap reversed text
    /// from the wrong end.
    /// </summary>
    public static class ArabicText
    {
        // forms: isolated, final, initial, medial (0 = not available)
        static readonly Dictionary<char, int[]> Forms = new Dictionary<char, int[]>
        {
            {'ء', new[]{0xFE80,0,0,0}},
            {'آ', new[]{0xFE81,0xFE82,0,0}},
            {'أ', new[]{0xFE83,0xFE84,0,0}},
            {'ؤ', new[]{0xFE85,0xFE86,0,0}},
            {'إ', new[]{0xFE87,0xFE88,0,0}},
            {'ئ', new[]{0xFE89,0xFE8A,0xFE8B,0xFE8C}},
            {'ا', new[]{0xFE8D,0xFE8E,0,0}},
            {'ب', new[]{0xFE8F,0xFE90,0xFE91,0xFE92}},
            {'ة', new[]{0xFE93,0xFE94,0,0}},
            {'ت', new[]{0xFE95,0xFE96,0xFE97,0xFE98}},
            {'ث', new[]{0xFE99,0xFE9A,0xFE9B,0xFE9C}},
            {'ج', new[]{0xFE9D,0xFE9E,0xFE9F,0xFEA0}},
            {'ح', new[]{0xFEA1,0xFEA2,0xFEA3,0xFEA4}},
            {'خ', new[]{0xFEA5,0xFEA6,0xFEA7,0xFEA8}},
            {'د', new[]{0xFEA9,0xFEAA,0,0}},
            {'ذ', new[]{0xFEAB,0xFEAC,0,0}},
            {'ر', new[]{0xFEAD,0xFEAE,0,0}},
            {'ز', new[]{0xFEAF,0xFEB0,0,0}},
            {'س', new[]{0xFEB1,0xFEB2,0xFEB3,0xFEB4}},
            {'ش', new[]{0xFEB5,0xFEB6,0xFEB7,0xFEB8}},
            {'ص', new[]{0xFEB9,0xFEBA,0xFEBB,0xFEBC}},
            {'ض', new[]{0xFEBD,0xFEBE,0xFEBF,0xFEC0}},
            {'ط', new[]{0xFEC1,0xFEC2,0xFEC3,0xFEC4}},
            {'ظ', new[]{0xFEC5,0xFEC6,0xFEC7,0xFEC8}},
            {'ع', new[]{0xFEC9,0xFECA,0xFECB,0xFECC}},
            {'غ', new[]{0xFECD,0xFECE,0xFECF,0xFED0}},
            {'ف', new[]{0xFED1,0xFED2,0xFED3,0xFED4}},
            {'ق', new[]{0xFED5,0xFED6,0xFED7,0xFED8}},
            {'ك', new[]{0xFED9,0xFEDA,0xFEDB,0xFEDC}},
            {'ل', new[]{0xFEDD,0xFEDE,0xFEDF,0xFEE0}},
            {'م', new[]{0xFEE1,0xFEE2,0xFEE3,0xFEE4}},
            {'ن', new[]{0xFEE5,0xFEE6,0xFEE7,0xFEE8}},
            {'ه', new[]{0xFEE9,0xFEEA,0xFEEB,0xFEEC}},
            {'و', new[]{0xFEED,0xFEEE,0,0}},
            {'ى', new[]{0xFEEF,0xFEF0,0,0}},
            {'ي', new[]{0xFEF1,0xFEF2,0xFEF3,0xFEF4}},
        };

        static bool IsTransparent(char c) => (c >= 'ً' && c <= 'ٟ') || c == 'ٰ';
        static bool IsArabicLetter(char c) => Forms.ContainsKey(c) || c == 'ـ';
        static bool IsDualJoining(char c) => c == 'ـ' || (Forms.TryGetValue(c, out var f) && f[2] != 0);
        static bool IsAlef(char c) => c == 'ا' || c == 'آ' || c == 'أ' || c == 'إ';

        public static bool HasArabic(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (c >= '؀' && c <= 'ۿ') return true;
            return false;
        }

        /// <summary>Contextual shaping in logical order (no reordering).</summary>
        public static string Shape(string s)
        {
            if (string.IsNullOrEmpty(s) || !HasArabic(s)) return s;
            var sb = new StringBuilder(s.Length);
            int n = s.Length;
            for (int i = 0; i < n; i++)
            {
                char c = s[i];
                if (!IsArabicLetter(c)) { sb.Append(c); continue; }

                int p = i - 1; while (p >= 0 && IsTransparent(s[p])) p--;
                int q = i + 1; while (q < n && IsTransparent(s[q])) q++;
                bool prevJoins = p >= 0 && IsDualJoining(s[p]);
                bool nextIsLetter = q < n && IsArabicLetter(s[q]);

                if (c == 'ل' && q < n && IsAlef(s[q]))
                {
                    int iso, fin;
                    switch (s[q])
                    {
                        case 'آ': iso = 0xFEF5; fin = 0xFEF6; break;
                        case 'أ': iso = 0xFEF7; fin = 0xFEF8; break;
                        case 'إ': iso = 0xFEF9; fin = 0xFEFA; break;
                        default: iso = 0xFEFB; fin = 0xFEFC; break;
                    }
                    sb.Append((char)(prevJoins ? fin : iso));
                    // keep any harakat that sat between lam and alef
                    for (int k = i + 1; k < q; k++) sb.Append(s[k]);
                    i = q;
                    continue;
                }

                if (c == 'ـ') { sb.Append(c); continue; }
                var f = Forms[c];
                bool dual = f[2] != 0;
                int form;
                if (dual)
                {
                    if (prevJoins && nextIsLetter) form = 3;
                    else if (prevJoins) form = 1;
                    else if (nextIsLetter) form = 2;
                    else form = 0;
                }
                else form = prevJoins && f[1] != 0 ? 1 : 0;
                sb.Append((char)f[form]);
            }
            return sb.ToString();
        }

        static bool IsLtr(char c) =>
            (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
            (c >= '٠' && c <= '٩');

        static bool IsLtrJoiner(char c) => c == '.' || c == ',' || c == ':' || c == '/' || c == '%' || c == '-' || c == '+' || c == '\'' || c == '_';

        static char Mirror(char c)
        {
            switch (c)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                case '<': return '>';
                case '>': return '<';
                case '«': return '»';
                case '»': return '«';
                default: return c;
            }
        }

        /// <summary>Shape + reorder a single visual line for LTR renderers.</summary>
        public static string VisualLine(string line)
        {
            if (string.IsNullOrEmpty(line) || !HasArabic(line)) return line;
            string shaped = Shape(line);
            // Split into runs of LTR (latin/digits incl. inner punctuation) and RTL chunks.
            var runs = new List<string>();
            var ltrFlags = new List<bool>();
            int i = 0;
            while (i < shaped.Length)
            {
                if (IsLtr(shaped[i]))
                {
                    int j = i + 1;
                    while (j < shaped.Length && (IsLtr(shaped[j]) || ((IsLtrJoiner(shaped[j]) || shaped[j] == ' ') && j + 1 < shaped.Length && IsLtr(shaped[j + 1]))))
                        j++;
                    runs.Add(shaped.Substring(i, j - i)); ltrFlags.Add(true); i = j;
                }
                else
                {
                    int j = i + 1;
                    while (j < shaped.Length && !IsLtr(shaped[j])) j++;
                    runs.Add(shaped.Substring(i, j - i)); ltrFlags.Add(false); i = j;
                }
            }
            var sb = new StringBuilder(shaped.Length);
            for (int r = runs.Count - 1; r >= 0; r--)
            {
                if (ltrFlags[r]) sb.Append(runs[r]);
                else
                {
                    string run = runs[r];
                    for (int k = run.Length - 1; k >= 0; k--) sb.Append(Mirror(run[k]));
                }
            }
            return sb.ToString();
        }

        /// <summary>Full conversion with word-wrapping measured against the given font.</summary>
        public static string Convert(string raw, Font font, int fontSize, FontStyle style, float maxWidth)
        {
            if (string.IsNullOrEmpty(raw)) return raw;
            if (!HasArabic(raw)) return raw;
            var paragraphs = raw.Replace("\r", "").Split('\n');
            var outLines = new List<string>();
            foreach (var rawPara in paragraphs)
            {
                // A paragraph wrapped entirely in one rich-text tag (e.g. <color=#..>...</color>)
                // is converted without the tags, which are then re-applied to each visual line.
                string open = "", close = "", para = rawPara;
                var m = System.Text.RegularExpressions.Regex.Match(rawPara, @"^(<(color|b|i|size)(=[^>]*)?>)(.*)(</\2>)$");
                if (m.Success) { open = m.Groups[1].Value; para = m.Groups[4].Value; close = m.Groups[5].Value; }

                if (maxWidth <= 1f || font == null) { outLines.Add(open + VisualLine(para) + close); continue; }
                var words = para.Split(' ');
                var cur = new StringBuilder();
                float spaceW = Measure(" ", font, fontSize, style);
                float curW = 0f;
                foreach (var w in words)
                {
                    float ww = Measure(Shape(w), font, fontSize, style);
                    if (cur.Length > 0 && curW + spaceW + ww > maxWidth)
                    {
                        outLines.Add(open + VisualLine(cur.ToString()) + close);
                        cur.Clear(); curW = 0f;
                    }
                    if (cur.Length > 0) { cur.Append(' '); curW += spaceW; }
                    cur.Append(w); curW += ww;
                }
                outLines.Add(open + VisualLine(cur.ToString()) + close);
            }
            return string.Join("\n", outLines);
        }

        public static float Measure(string shaped, Font font, int size, FontStyle style)
        {
            if (string.IsNullOrEmpty(shaped)) return 0f;
            font.RequestCharactersInTexture(shaped, size, style);
            float w = 0f;
            foreach (char c in shaped)
            {
                if (font.GetCharacterInfo(c, out CharacterInfo info, size, style)) w += info.advance;
                else w += size * 0.5f;
            }
            return w;
        }
    }
}
