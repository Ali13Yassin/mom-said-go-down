using System;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public static class Pal
    {
        public static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
        public static readonly Color Sand = H("#E9D3A8");
        public static readonly Color Ochre = H("#D9A35B");
        public static readonly Color Terracotta = H("#C46A4A");
        public static readonly Color Pink = H("#E8B4A6");
        public static readonly Color Beige = H("#E6D5B8");
        public static readonly Color Mint = H("#A8CBB4");
        public static readonly Color SkyBlue = H("#8EC5DE");
        public static readonly Color Cream = H("#F6EBD3");
        public static readonly Color Teal = H("#1F8A8A");
        public static readonly Color DeepTeal = H("#0F5E63");
        public static readonly Color Red = H("#C8372D");
        public static readonly Color Gold = H("#E8B04A");
        public static readonly Color Brown = H("#5B3A24");
        public static readonly Color DarkBrown = H("#3B2418");
        public static readonly Color Wood = H("#8B5A33");
        public static readonly Color Green = H("#3E8E41");
        public static readonly Color Dark = H("#2B2B2E");
        public static readonly Color Glass = H("#3E5868");
        public static readonly Color White = H("#F5F3EE");
        public static readonly Color Concrete = H("#B9B2A6");

        public static readonly Color[] Facades = { Sand, Ochre, Terracotta, Pink, Beige, Mint, H("#D8C29D"), H("#C9A27E"), H("#E3C9A0"), H("#B98E6A") };
        public static readonly Color[] Clothes = { H("#E53935"), H("#1E88E5"), H("#43A047"), H("#FDD835"), H("#8E24AA"), H("#FB8C00"), H("#00ACC1"), H("#F06292"), H("#FFFFFF") };
        public static readonly Color[] Skins = { H("#E0AC69"), H("#C68642"), H("#8D5524"), H("#F1C27D"), H("#D7A06F") };
    }

    /// <summary>Primitive-based construction helpers shared by all level builders.</summary>
    public static class WorldKit
    {
        public static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            return go.transform;
        }

        static GameObject Prim(PrimitiveType t, Transform parent, string name, Vector3 pos, Vector3 scale, Material m, bool collider, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(t);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            go.transform.localScale = scale;
            if (m != null) go.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider)
            {
                var c = go.GetComponent<Collider>();
                if (c != null) UnityEngine.Object.DestroyImmediate(c);
            }
            return go;
        }

        public static GameObject Box(Transform p, string n, Vector3 center, Vector3 size, Material m, bool collider = true, Quaternion? rot = null)
            => Prim(PrimitiveType.Cube, p, n, center, size, m, collider, rot);

        public static GameObject Box(Transform p, string n, Vector3 center, Vector3 size, Color c, bool collider = true, Quaternion? rot = null)
            => Box(p, n, center, size, MaterialLibrary.Get(c), collider, rot);

        /// <summary>Box from min/max corners.</summary>
        public static GameObject BoxMM(Transform p, string n, Vector3 min, Vector3 max, Material m, bool collider = true)
            => Box(p, n, (min + max) * 0.5f, max - min, m, collider);

        public static GameObject Sphere(Transform p, string n, Vector3 center, Vector3 size, Material m, bool collider = false)
            => Prim(PrimitiveType.Sphere, p, n, center, size, m, collider);

        public static GameObject Sphere(Transform p, string n, Vector3 center, float d, Color c, bool collider = false)
            => Sphere(p, n, center, Vector3.one * d, MaterialLibrary.Get(c), collider);

        public static GameObject Cyl(Transform p, string n, Vector3 center, float diameter, float height, Material m, bool collider = false, Quaternion? rot = null)
            => Prim(PrimitiveType.Cylinder, p, n, center, new Vector3(diameter, height * 0.5f, diameter), m, collider, rot);

        public static GameObject Cyl(Transform p, string n, Vector3 center, float diameter, float height, Color c, bool collider = false, Quaternion? rot = null)
            => Cyl(p, n, center, diameter, height, MaterialLibrary.Get(c), collider, rot);

        public static GameObject Capsule(Transform p, string n, Vector3 center, Vector3 scale, Material m, bool collider = false)
            => Prim(PrimitiveType.Capsule, p, n, center, scale, m, collider);

        public static GameObject Quad(Transform p, string n, Vector3 center, Vector2 size, Material m, Quaternion rot)
            => Prim(PrimitiveType.Quad, p, n, center, new Vector3(size.x, size.y, 1), m, false, rot);

        public static Light PointLight(Transform p, string n, Vector3 pos, Color c, float intensity, float range, bool shadows = false)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.intensity = intensity; l.range = range;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return l;
        }

        /// <summary>
        /// A sign board with Arabic text, rendered with a world-space canvas. The text is stored
        /// raw on an RtlText component and shaped at runtime.
        /// </summary>
        public static GameObject Sign(Transform p, string text, Vector3 pos, Quaternion rot, float width, float height, Color bg, Color fg, float depth = 0.08f, bool board = true, float fontScale = 0.55f)
        {
            var root = new GameObject("Sign_" + Sanitize(text));
            root.transform.SetParent(p, false);
            root.transform.localPosition = pos;
            root.transform.localRotation = rot;
            if (board)
            {
                Box(root.transform, "Board", new Vector3(0, 0, -depth * 0.5f), new Vector3(width, height, depth), bg, false);
                Box(root.transform, "Frame", new Vector3(0, 0, -depth * 0.5f - 0.005f), new Vector3(width + 0.08f, height + 0.08f, depth * 0.8f), Pal.DarkBrown, false);
            }
            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            canvasGo.transform.SetParent(root.transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)canvasGo.transform;
            rt.sizeDelta = new Vector2(width * 100f, height * 100f);
            rt.localScale = Vector3.one * 0.01f;
            // Quads/boards face -Z of the root's local space when viewed from the front (+Z side looks at -Z).
            rt.localPosition = new Vector3(0, 0, 0.012f);
            rt.localRotation = Quaternion.Euler(0, 180, 0);
            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(canvasGo.transform, false);
            var trt = (RectTransform)textGo.transform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(6, 2); trt.offsetMax = new Vector2(-6, -2);
            var t = textGo.AddComponent<Text>();
            t.alignment = TextAnchor.MiddleCenter;
            t.color = fg;
            t.fontSize = Mathf.RoundToInt(height * 100f * fontScale);
            t.fontStyle = FontStyle.Bold;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var rtl = textGo.AddComponent<RtlText>();
            rtl.raw = text;
            return root;
        }

        public static string Sanitize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length > 18 ? s.Substring(0, 18) : s;
        }

        /// <summary>Simple railing made of posts and a top bar along local X.</summary>
        public static void Railing(Transform p, Vector3 from, Vector3 to, float height, Color c, float spacing = 0.25f)
        {
            Vector3 d = to - from; float len = d.magnitude;
            var g = Group(p, "Railing");
            var rot = Quaternion.LookRotation(d.normalized, Vector3.up);
            Box(g, "Top", (from + to) * 0.5f + Vector3.up * height, new Vector3(0.05f, 0.05f, len), MaterialLibrary.Get(c), false, rot);
            Box(g, "Mid", (from + to) * 0.5f + Vector3.up * height * 0.5f, new Vector3(0.03f, 0.03f, len), MaterialLibrary.Get(c), false, rot);
            int n = Mathf.Max(2, Mathf.RoundToInt(len / spacing));
            for (int i = 0; i <= n; i++)
            {
                var pos = Vector3.Lerp(from, to, i / (float)n) + Vector3.up * height * 0.5f;
                Box(g, "Post", pos, new Vector3(0.03f, height, 0.03f), MaterialLibrary.Get(c), false);
            }
            // invisible collider so nobody falls
            var col = Box(g, "RailCollider", (from + to) * 0.5f + Vector3.up * 0.6f, new Vector3(0.1f, 1.2f, len), MaterialLibrary.Get(c), true, rot);
            UnityEngine.Object.DestroyImmediate(col.GetComponent<MeshRenderer>());
            UnityEngine.Object.DestroyImmediate(col.GetComponent<MeshFilter>());
        }

        /// <summary>Invisible wall.</summary>
        public static GameObject Blocker(Transform p, string n, Vector3 center, Vector3 size)
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = center;
            var bc = go.AddComponent<BoxCollider>();
            bc.size = size;
            return go;
        }

        public static T AddTrigger<T>(Transform p, string n, Vector3 center, Vector3 size) where T : Component
        {
            var go = new GameObject(n);
            go.transform.SetParent(p, false);
            go.transform.localPosition = center;
            var bc = go.AddComponent<BoxCollider>();
            bc.size = size; bc.isTrigger = true;
            return go.AddComponent<T>();
        }

        public static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayerRecursive(c.gameObject, layer);
        }

        public static Color Vary(Color c, System.Random r, float amt = 0.06f)
        {
            float f = 1f + ((float)r.NextDouble() - 0.5f) * 2f * amt;
            return new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), 1f);
        }

        public static T Pick<T>(T[] arr, System.Random r) => arr[r.Next(arr.Length)];
    }
}
