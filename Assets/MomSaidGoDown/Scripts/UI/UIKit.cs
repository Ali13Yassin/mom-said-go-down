using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>Builds the Egyptian-styled uGUI widgets from code (rounded panels, buttons, sliders...).</summary>
    public static class UIKit
    {
        public static readonly Color Cream = Pal.H("#FFF6E3");
        public static readonly Color Sand = Pal.H("#F4E1B8");
        public static readonly Color Teal = Pal.H("#1FA2A6");
        public static readonly Color DeepTeal = Pal.H("#0F5E63");
        public static readonly Color Red = Pal.H("#D64533");
        public static readonly Color Gold = Pal.H("#F0B33F");
        public static readonly Color Green = Pal.H("#3FA34D");
        public static readonly Color Dark = Pal.H("#2A1A12");
        public static readonly Color Brown = Pal.H("#5B3A24");
        public static readonly Color Ink = Pal.H("#3B2418");
        public static readonly Color Shade = new Color(0.12f, 0.07f, 0.04f, 0.78f);

        static Sprite _rounded, _circle, _pattern, _border, _arrow;

        /// <summary>Upward-pointing arrow head (used by the waypoint and minimap).</summary>
        public static Sprite Arrow
        {
            get
            {
                if (_arrow != null) return _arrow;
                int s = 64;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "ui_arrow" };
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float u = (x + 0.5f) / s - 0.5f, v = (y + 0.5f) / s;
                        // triangle tip at top, notch at the bottom
                        float half = (1f - v) * 0.46f;
                        float notch = v < 0.32f ? (0.32f - v) * 0.9f : 0f;
                        bool inside = Mathf.Abs(u) < half && v > 0.06f && !(Mathf.Abs(u) < notch);
                        float edge = Mathf.Clamp01((half - Mathf.Abs(u)) * s * 0.7f);
                        t.SetPixel(x, y, new Color(1, 1, 1, inside ? edge : 0f));
                    }
                t.Apply();
                _arrow = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
                return _arrow;
            }
        }

        public static Sprite Rounded
        {
            get
            {
                if (_rounded != null) return _rounded;
                int s = 64, r = 20;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "ui_rounded" };
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float dx = Mathf.Max(0, Mathf.Max(r - x, x - (s - 1 - r)));
                        float dy = Mathf.Max(0, Mathf.Max(r - y, y - (s - 1 - r)));
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01(r - d + 0.5f);
                        t.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                t.Apply();
                _rounded = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
                return _rounded;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle != null) return _circle;
                int s = 64;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "ui_circle" };
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(s / 2f - 0.5f, s / 2f - 0.5f));
                        t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(s / 2f - d)));
                    }
                t.Apply();
                _circle = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
                return _circle;
            }
        }

        /// <summary>Mashrabiya-like eight-point star lattice, tiled as a background.</summary>
        public static Sprite Pattern
        {
            get
            {
                if (_pattern != null) return _pattern;
                int s = 128;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, name = "ui_pattern" };
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float u = (x + 0.5f) / s * 2f - 1f, v = (y + 0.5f) / s * 2f - 1f;
                        float sq = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                        float dia = (Mathf.Abs(u) + Mathf.Abs(v)) / 1.4142f;
                        float star = Mathf.Max(sq, dia);
                        float ring = Mathf.Abs(star - 0.55f);
                        float lines = Mathf.Min(Mathf.Abs(u), Mathf.Abs(v));
                        float a = 0f;
                        if (ring < 0.035f) a = 1f;
                        else if (lines < 0.02f && star > 0.58f) a = 0.7f;
                        else if (star < 0.2f && ring > 0.3f) a = 0.5f;
                        t.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                t.Apply();
                _pattern = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
                return _pattern;
            }
        }

        // ------------------------------------------------------------- layout helpers
        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        /// <summary>Anchor at a normalised point with pivot and size.</summary>
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Color c, bool rounded = true)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = c;
            if (rounded) { img.sprite = Rounded; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; }
            return img;
        }

        public static Image Bordered(Transform parent, string name, Color fill, Color border, float bw = 4f)
        {
            var outer = Panel(parent, name, border);
            var inner = Panel(outer.transform, "Fill", fill);
            Stretch(inner.rectTransform, bw, bw, bw, bw);
            inner.raycastTarget = false;
            return outer;
        }

        public static RtlText Label(Transform parent, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleRight, bool bold = true, bool outline = false)
        {
            var rt = Rect(parent, "Label");
            var t = rt.gameObject.AddComponent<Text>();
            t.font = UIFont.Get();
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.lineSpacing = 1.15f;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0, 0, 0, 0.6f); o.effectDistance = new Vector2(2, -2);
            }
            var r = rt.gameObject.AddComponent<RtlText>();
            r.Set(text);
            return r;
        }

        public static Button Btn(Transform parent, string text, Color bg, Color fg, int size, Action onClick, string name = "Button")
        {
            var img = Panel(parent, name, bg);
            var b = img.gameObject.AddComponent<Button>();
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            cb.colorMultiplier = 1.2f;
            b.colors = cb;
            var shadow = img.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.35f); shadow.effectDistance = new Vector2(0, -4);
            var l = Label(img.transform, text, size, fg, TextAnchor.MiddleCenter);
            Stretch((RectTransform)l.transform, 10, 4, 10, 4);
            if (onClick != null) b.onClick.AddListener(() => { AudioManager.Play("click"); onClick(); });
            img.gameObject.AddComponent<UIButtonFx>();
            return b;
        }

        public static void SetBtnText(Button b, string text)
        {
            var r = b.GetComponentInChildren<RtlText>();
            if (r != null) r.Set(text);
        }

        public static Slider MakeSlider(Transform parent, float value, Action<float> onChange)
        {
            var root = Rect(parent, "Slider");
            var s = root.gameObject.AddComponent<Slider>();
            var bg = Panel(root, "Background", new Color(0, 0, 0, 0.25f));
            Stretch(bg.rectTransform, 0, 14, 0, 14);
            var fillArea = Rect(root, "Fill Area"); Stretch(fillArea, 8, 14, 8, 14);
            var fill = Panel(fillArea, "Fill", Teal); Stretch(fill.rectTransform);
            var handleArea = Rect(root, "Handle Slide Area"); Stretch(handleArea, 12, 0, 12, 0);
            var handle = Panel(handleArea, "Handle", Gold); handle.sprite = Circle; handle.type = Image.Type.Simple;
            handle.rectTransform.sizeDelta = new Vector2(34, 0);
            handle.rectTransform.anchorMin = new Vector2(0, 0); handle.rectTransform.anchorMax = new Vector2(0, 1);
            s.fillRect = fill.rectTransform; s.handleRect = handle.rectTransform; s.targetGraphic = handle;
            s.direction = Slider.Direction.LeftToRight;
            s.minValue = 0; s.maxValue = 1; s.value = value;
            s.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return s;
        }

        public static Toggle MakeToggle(Transform parent, bool value, Action<bool> onChange)
        {
            var root = Rect(parent, "Toggle");
            var tg = root.gameObject.AddComponent<Toggle>();
            var bg = Bordered(root, "Box", Color.white, DeepTeal, 4f);
            Place(bg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52, 52));
            var check = Panel(bg.transform, "Check", Green);
            Stretch(check.rectTransform, 10, 10, 10, 10);
            tg.targetGraphic = bg; tg.graphic = check; tg.isOn = value;
            tg.onValueChanged.AddListener(v => { AudioManager.Play("click"); onChange?.Invoke(v); });
            return tg;
        }

        public static void Clear(Transform t)
        {
            if (t == null) return;
            for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
        }

        /// <summary>Selects the first active, interactable Selectable under root so gamepads can navigate immediately.</summary>
        public static void SelectFirst(Transform root)
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es == null || root == null) return;
            foreach (var s in root.GetComponentsInChildren<Selectable>(false))
            {
                if (s.IsInteractable() && s.gameObject.activeInHierarchy)
                {
                    es.SetSelectedGameObject(s.gameObject);
                    return;
                }
            }
        }

        public static VerticalLayoutGroup VList(GameObject go, float spacing, int pad, TextAnchor align = TextAnchor.UpperCenter, bool fitHeight = false)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing; v.padding = new RectOffset(pad, pad, pad, pad);
            v.childAlignment = align; v.childControlHeight = true; v.childControlWidth = true;
            v.childForceExpandHeight = false; v.childForceExpandWidth = true;
            if (fitHeight)
            {
                var f = go.AddComponent<ContentSizeFitter>();
                f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            return v;
        }

        public static LayoutElement Size(Component c, float h, float w = -1)
        {
            var le = c.gameObject.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = h; le.minHeight = h;
            if (w > 0) { le.preferredWidth = w; le.minWidth = w; }
            return le;
        }
    }
}
