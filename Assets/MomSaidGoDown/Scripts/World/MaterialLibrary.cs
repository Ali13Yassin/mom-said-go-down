using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Creates (and caches) URP Lit materials and procedural textures. During the editor build
    /// SaveHook persists them as assets so scenes and prefabs reference real material files.
    /// </summary>
    public static class MaterialLibrary
    {
        static readonly Dictionary<string, Material> _mats = new Dictionary<string, Material>();
        static readonly Dictionary<string, Texture2D> _texs = new Dictionary<string, Texture2D>();

        /// <summary>Editor hook: persist a material/texture as an asset and return the persisted object.</summary>
        public static Func<Material, string, Material> SaveMaterialHook;
        public static Func<Texture2D, string, Texture2D> SaveTextureHook;

        static Shader _lit;
        static Shader Lit
        {
            get
            {
                if (_lit == null) _lit = Shader.Find("Universal Render Pipeline/Lit");
                if (_lit == null) _lit = Shader.Find("Standard");
                return _lit;
            }
        }

        public static void ClearCache() { _mats.Clear(); _texs.Clear(); }

        static string Hex(Color c) => ColorUtility.ToHtmlStringRGBA(c);

        public static Material Get(Color c, float smooth = 0.25f, float metal = 0f)
        {
            string key = $"C_{Hex(c)}_{smooth:0.00}_{metal:0.00}";
            if (_mats.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(Lit) { name = key };
            m.SetColor("_BaseColor", c);
            m.color = c;
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metal);
            m.enableInstancing = true;
            return Store(key, m);
        }

        public static Material Emissive(Color c, float intensity = 2f)
        {
            string key = $"E_{Hex(c)}_{intensity:0.0}";
            if (_mats.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(Lit) { name = key };
            m.SetColor("_BaseColor", c);
            m.color = c;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return Store(key, m);
        }

        public static Material Textured(string texKey, Color tint, Vector2 tiling, float smooth = 0.2f)
        {
            string key = $"T_{texKey}_{Hex(tint)}_{tiling.x:0.0}x{tiling.y:0.0}";
            if (_mats.TryGetValue(key, out var m) && m != null) return m;
            var tex = Texture(texKey);
            m = new Material(Lit) { name = key };
            m.SetTexture("_BaseMap", tex);
            m.mainTexture = tex;
            m.SetTextureScale("_BaseMap", tiling);
            m.mainTextureScale = tiling;
            m.SetColor("_BaseColor", tint);
            m.color = tint;
            m.SetFloat("_Smoothness", smooth);
            return Store(key, m);
        }

        static Material Store(string key, Material m)
        {
            if (SaveMaterialHook != null) m = SaveMaterialHook(m, key);
            _mats[key] = m;
            return m;
        }

        public static Texture2D Texture(string key)
        {
            if (_texs.TryGetValue(key, out var t) && t != null) return t;
            t = TextureFactory.Create(key);
            if (SaveTextureHook != null) t = SaveTextureHook(t, key);
            _texs[key] = t;
            return t;
        }
    }

    /// <summary>Small procedural textures that give the flat-colour world some Egyptian texture.</summary>
    public static class TextureFactory
    {
        public static Texture2D Create(string key)
        {
            switch (key)
            {
                case "tiles": return Tiles(new Color(0.85f, 0.8f, 0.7f), new Color(0.55f, 0.36f, 0.27f), 128);
                case "tiles_green": return Tiles(new Color(0.88f, 0.86f, 0.78f), new Color(0.3f, 0.5f, 0.42f), 128);
                case "granito": return Granito(128);
                case "asphalt": return Speckle(128, new Color(0.24f, 0.24f, 0.26f), 0.08f, 7);
                case "plaster": return Speckle(128, new Color(0.95f, 0.93f, 0.9f), 0.05f, 3);
                case "sidewalk": return Pavers(128);
                case "wood": return Wood(128);
                case "zebra": return Stripes(64);
                case "rug": return Rug(128);
            }
            return Speckle(32, Color.white, 0.02f, 1);
        }

        static Texture2D New(int s, string name)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, anisoLevel = 4 };
            return t;
        }

        static Texture2D Tiles(Color a, Color b, int s)
        {
            var t = New(s, "tiles");
            var rng = new System.Random(5);
            int cell = s / 4;
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    int cx = x / cell, cy = y / cell;
                    bool dark = (cx + cy) % 2 == 0;
                    Color c = dark ? b : a;
                    int lx = x % cell, ly = y % cell;
                    if (lx < 1 || ly < 1) c = Color.Lerp(c, Color.black, 0.35f); // grout
                    // inner diamond motif on light tiles (classic Egyptian floor tiles)
                    if (!dark && Mathf.Abs(lx - cell / 2) + Mathf.Abs(ly - cell / 2) < cell / 5) c = Color.Lerp(c, b, 0.6f);
                    c *= 0.95f + (float)rng.NextDouble() * 0.08f; c.a = 1;
                    t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }

        static Texture2D Granito(int s)
        {
            var t = New(s, "granito");
            var rng = new System.Random(9);
            Color baseC = new Color(0.78f, 0.74f, 0.68f);
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    Color c = baseC * (0.95f + (float)rng.NextDouble() * 0.1f);
                    double r = rng.NextDouble();
                    if (r < 0.05) c = new Color(0.35f, 0.3f, 0.28f);
                    else if (r < 0.08) c = new Color(0.9f, 0.88f, 0.84f);
                    else if (r < 0.1) c = new Color(0.6f, 0.4f, 0.32f);
                    c.a = 1; t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }

        static Texture2D Speckle(int s, Color baseC, float amount, int seed)
        {
            var t = New(s, "speckle");
            var rng = new System.Random(seed);
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float n = 1f + ((float)rng.NextDouble() - 0.5f) * 2f * amount;
                    var c = baseC * n; c.a = 1; t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }

        static Texture2D Pavers(int s)
        {
            var t = New(s, "pavers");
            var rng = new System.Random(3);
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    int row = y / 16;
                    int off = row % 2 == 0 ? 0 : 16;
                    bool grout = (y % 16) < 1 || ((x + off) % 32) < 1;
                    Color c = (row + (x + off) / 32) % 3 == 0 ? new Color(0.72f, 0.66f, 0.58f) : new Color(0.8f, 0.75f, 0.66f);
                    if (grout) c = new Color(0.45f, 0.42f, 0.38f);
                    c *= 0.94f + (float)rng.NextDouble() * 0.1f; c.a = 1;
                    t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }

        static Texture2D Wood(int s)
        {
            var t = New(s, "wood");
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float g = Mathf.Sin((x * 0.35f) + Mathf.Sin(y * 0.05f) * 3f) * 0.5f + 0.5f;
                    var c = Color.Lerp(new Color(0.45f, 0.28f, 0.16f), new Color(0.6f, 0.4f, 0.24f), g); c.a = 1;
                    t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }

        static Texture2D Stripes(int s)
        {
            var t = New(s, "zebra");
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    t.SetPixel(x, y, (x / (s / 4)) % 2 == 0 ? new Color(0.92f, 0.92f, 0.88f) : new Color(0.25f, 0.25f, 0.27f));
            t.Apply(); return t;
        }

        static Texture2D Rug(int s)
        {
            var t = New(s, "rug");
            Color red = new Color(0.62f, 0.12f, 0.12f), gold = new Color(0.86f, 0.66f, 0.28f), blue = new Color(0.12f, 0.2f, 0.42f);
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    int dx = Mathf.Abs(x - s / 2), dy = Mathf.Abs(y - s / 2);
                    int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(s - 1 - x, s - 1 - y));
                    Color c = red;
                    if (edge < 6) c = blue; else if (edge < 9) c = gold;
                    else if (dx + dy < s / 4) c = (dx + dy) % 8 < 4 ? gold : blue;
                    else if ((dx + dy) % 16 == 0) c = gold;
                    c.a = 1; t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }
    }
}
