using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Attach to a UI Text. Holds the logical (raw) Arabic string and renders it shaped,
    /// wrapped to the rect width and reordered for display. Re-wraps when resized.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class RtlText : MonoBehaviour
    {
        [TextArea] public string raw = "";
        public bool wrap = true;
        Text _text;
        float _lastWidth = -1f;

        public Text Text { get { if (_text == null) _text = GetComponent<Text>(); return _text; } }

        void Awake()
        {
            Text.font = UIFont.Get();
            Apply();
        }

        void OnEnable() { Apply(); }

        public void Set(string value)
        {
            raw = value ?? "";
            Apply();
        }

        void OnRectTransformDimensionsChange()
        {
            if (!isActiveAndEnabled) return;
            float w = ((RectTransform)transform).rect.width;
            if (Mathf.Abs(w - _lastWidth) > 1f) Apply();
        }

        public void Apply()
        {
            var t = Text;
            if (t == null) return;
            if (t.font == null) t.font = UIFont.Get();
            float w = ((RectTransform)transform).rect.width;
            _lastWidth = w;
            if (!ArabicText.HasArabic(raw))
            {
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.text = raw;
                return;
            }
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.text = ArabicText.Convert(raw, t.font, t.fontSize, t.fontStyle, wrap ? w : 0f);
        }
    }
}
