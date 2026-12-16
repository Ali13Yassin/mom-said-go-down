using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>A counter where you pay directly (bakery, pharmacy, kiosk, vegetable cart, ironing shop).</summary>
    public class ShopCounter : Interactable
    {
        public string shopNameAr = "";
        public string sellerName = "";
        public List<string> products = new List<string>();
        public List<string> outOfStock = new List<string>();
        public string greeting = "اتفضل يا باشا، تحت أمرك!";
        public bool closed;
        public string closedMessage = "المحل مقفول دلوقتي!";
        public NPCController seller;

        public override string Prompt => "اشتري من " + shopNameAr;

        public override void Interact(PlayerInteraction player)
        {
            if (closed)
            {
                UIManager.Toast(closedMessage, UIKit.Red);
                AudioManager.Play("error");
                return;
            }
            if (seller != null) { seller.FaceTarget(player.transform, 3f); seller.rig?.Talk(1.2f); }
            AudioManager.Voice(false);
            UIManager.Instance.OpenShop(this);
            GameEvents.Raise("shop_open:" + id);
        }

        public int PriceOf(string productId) => PriceBook.Price(productId);

        /// <summary>Buy qty of a product. Returns true on success.</summary>
        public bool Buy(string productId, int qty)
        {
            if (qty <= 0) return false;
            if (outOfStock.Contains(productId))
            {
                UIManager.Toast("خلصان يا باشا!", UIKit.Red);
                AudioManager.Play("error");
                return false;
            }
            int total = PriceOf(productId) * qty;
            if (!MoneyManager.TrySpend(total, productId)) return false;
            if (productId == "foul")
            {
                UIManager.Toast("يا سلام! سندوتش فول سخن... (اتاكل خلاص)", UIKit.Gold);
                GameManager.Instance.Log("ate_foul");
            }
            else InventoryManager.Add(productId, qty);
            if (seller != null) seller.rig?.Talk(1f);
            GameEvents.Raise("bought:" + productId);
            return true;
        }
    }

    /// <summary>Current prices (base price + random-event increases during this level).</summary>
    public static class PriceBook
    {
        static readonly Dictionary<string, int> _extra = new Dictionary<string, int>();
        public static void Reset() => _extra.Clear();
        public static int Price(string id)
        {
            var p = ContentDatabase.Product(id);
            int baseP = p != null ? p.price : 0;
            return baseP + (_extra.TryGetValue(id, out int e) ? e : 0);
        }
        public static void Increase(string id, int amount)
        {
            _extra[id] = (_extra.TryGetValue(id, out int e) ? e : 0) + amount;
        }
        public static int Extra(string id) => _extra.TryGetValue(id, out int e) ? e : 0;
    }
}
