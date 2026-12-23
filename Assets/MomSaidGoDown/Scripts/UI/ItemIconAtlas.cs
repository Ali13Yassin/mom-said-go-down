using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Zero-setup runtime atlas loader for the 2D art assets under Resources/Minigames/:
    /// - items_sheet.png (4x4 grid of all 16 Egyptian errand & counter items)
    /// - bag_props.png (1x2 horizontal row: left = open empty bag, right = stuffed full bag)
    /// - shop_counter_bg.png (16:9 Egyptian shop counter backdrop)
    /// Gracefully falls back to crisp comic-styled vector badges when PNGs haven't been added yet.
    /// </summary>
    public static class ItemIconAtlas
    {
        static Texture2D _itemsTex, _bagTex, _counterBgTex;
        static bool _loaded;

        // 4x4 grid coordinates: (col 0..3 left-to-right, row 0..3 top-to-bottom)
        static readonly Dictionary<string, Vector2Int> GridMap = new Dictionary<string, Vector2Int>
        {
            // Row 0 (top)
            { "bread_baladi", new Vector2Int(0, 0) },
            { "bread_fino",   new Vector2Int(1, 0) },
            { "cheese",       new Vector2Int(2, 0) },
            { "pasta",        new Vector2Int(3, 0) },
            // Row 1
            { "sugar",        new Vector2Int(0, 1) },
            { "salt",         new Vector2Int(1, 1) },
            { "milk_blue",    new Vector2Int(2, 1) },
            { "milk_red",     new Vector2Int(2, 1) }, // tinted red
            { "tea_falaha",   new Vector2Int(3, 1) },
            { "tea_nakhla",   new Vector2Int(3, 1) },
            // Row 2
            { "ghee",         new Vector2Int(0, 2) },
            { "rice",         new Vector2Int(1, 2) },
            { "medicine",     new Vector2Int(2, 2) },
            { "shirt",        new Vector2Int(3, 2) },
            // Row 3 (bottom)
            { "foul",         new Vector2Int(0, 3) },
            { "kibda",        new Vector2Int(0, 3) },
            { "juice",        new Vector2Int(1, 3) },
            { "chips",        new Vector2Int(2, 3) },
            { "chiclets",     new Vector2Int(3, 3) },
        };

        static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _itemsTex = ModeSwitchManager.LoadTexture("shop", "items_sheet");
            _bagTex = ModeSwitchManager.LoadTexture("shop", "bag_props");
            _counterBgTex = ModeSwitchManager.LoadTexture("shop", "shop_counter_bg");
        }

        public static void Reload()
        {
            _loaded = false;
            EnsureLoaded();
        }

        public static Texture2D CounterBg
        {
            get { EnsureLoaded(); return _counterBgTex; }
        }

        public static Texture2D BagTexture
        {
            get { EnsureLoaded(); return _bagTex; }
        }

        /// <summary>Populates a RectTransform with either the sliced 4x4 sprite from items_sheet.png or a comic fallback badge.</summary>
        public static void PopulateItemVisual(RectTransform container, string productId, float padding = 4f)
        {
            EnsureLoaded();
            UIKit.Clear(container);

            if (_itemsTex != null && GridMap.TryGetValue(productId ?? "", out var cell))
            {
                var rt = UIKit.Rect(container, "ItemArt");
                UIKit.Stretch(rt, padding, padding, padding, padding);
                var raw = rt.gameObject.AddComponent<RawImage>();
                raw.texture = _itemsTex;
                raw.raycastTarget = false;
                float u = cell.x * 0.25f;
                float v = 1f - (cell.y + 1) * 0.25f;
                raw.uvRect = new Rect(u + 0.008f, v + 0.008f, 0.234f, 0.234f);
                if (productId == "milk_red") raw.color = new Color(1f, 0.72f, 0.72f, 1f);
                return;
            }

            // Crisp comic-book fallback badge when items_sheet.png is not yet generated
            var p = ContentDatabase.Product(productId);
            Color fill = productId == "chiclets" ? UIKit.Gold : (p != null ? p.color : UIKit.Sand);
            Color border = productId == "chiclets" ? UIKit.Red : (p != null ? p.accent : UIKit.Dark);
            string label = productId == "chiclets" ? "لبان!" : ShortName(productId, p);

            var box = UIKit.Bordered(container, "FallbackIcon", fill, border, 4f);
            UIKit.Stretch(box.rectTransform, padding, padding, padding, padding);
            box.raycastTarget = false;
            var txtCol = (fill.r + fill.g + fill.b) / 3f > 0.6f ? UIKit.Dark : Color.white;
            var lbl = UIKit.Label(box.transform, label, 18, txtCol, TextAnchor.MiddleCenter, true, false);
            UIKit.Stretch((RectTransform)lbl.transform, 4, 2, 4, 2);
        }

        /// <summary>Applies either the empty (left half) or full (right half) bag sprite from bag_props.png.</summary>
        public static void ApplyBagVisual(RawImage bagRaw, bool full)
        {
            EnsureLoaded();
            if (bagRaw == null || _bagTex == null) return;
            bagRaw.texture = _bagTex;
            // Exact measured bounds from 2688x1512 bag_props.png: left (249..1133), right (1500..2492), y (206..1339)
            float v = (1512f - 1345f) / 1512f;
            float h = (1345f - 200f) / 1512f;
            bagRaw.uvRect = full
                ? new Rect(1490f / 2688f, v, (2500f - 1490f) / 2688f, h)
                : new Rect(240f / 2688f, v, (1142f - 240f) / 2688f, h);
        }

        public static string ShortName(string id, ProductDefinition p = null)
        {
            switch (id)
            {
                case "bread_baladi": return "عيش";
                case "bread_fino":   return "فينو";
                case "cheese":       return "جبنة";
                case "pasta":        return "مكرونة";
                case "sugar":        return "سكر";
                case "salt":         return "ملح";
                case "milk_blue":    return "لبن";
                case "milk_red":     return "لبن أحمر";
                case "tea_falaha":   return "شاي";
                case "ghee":         return "سمنة";
                case "rice":         return "رز";
                case "medicine":     return "دوا";
                case "shirt":        return "قميص";
                case "foul":         return "فول";
                case "juice":        return "عصير";
                case "chips":        return "شيبس";
                case "chiclets":     return "لبان!";
                case "card_10":      return "كارت 10";
                case "card_5":       return "كارت 5";
                default: return p != null ? p.nameAr : id;
            }
        }
    }
}
