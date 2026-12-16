using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Provides a font that contains Arabic Presentation Forms. If a font is placed at
    /// Resources/Fonts/GameFont (any TTF/OTF with Arabic, e.g. Cairo or Noto Naskh Arabic),
    /// it is used. Otherwise a dynamic OS font (Tahoma / Arial / Segoe UI) is used.
    /// </summary>
    public static class UIFont
    {
        static Font _font;

        public static Font Get()
        {
            if (_font != null) return _font;
            _font = Resources.Load<Font>("Fonts/GameFont");
            if (_font == null)
                _font = Font.CreateDynamicFontFromOSFont(new[] { "Tahoma", "Arial", "Segoe UI", "Noto Sans Arabic", "DejaVu Sans" }, 36);
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return _font;
        }
    }
}
