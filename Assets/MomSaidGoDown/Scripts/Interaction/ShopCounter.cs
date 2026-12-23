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
        public bool refusesUnbroken200;
        public bool givesChicletsOn200 = true;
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

            // If this shop refuses an unbroken 200 EGP note, reject immediately with comic feedback
            if (refusesUnbroken200 && MoneyManager.HasUnbroken200)
            {
                UIManager.Toast("معيش فكة للـ 200 يا نجم! فكّها من أي مهمة في الشارع الأول!", UIKit.Gold);
                UIManager.ComicPop("مفيش فكة!", UIKit.Red);
                AudioManager.Play("error");
                GameInput.Rumble(0.3f, 0.2f, 0.14f);
                return;
            }

            // Arcade Side-Quest Simulator flow: launch the 2D Bag-Packing counter micro-game (no spreadsheet menu!)
            if (ModeSwitchManager.Instance != null && !AutoPilot.Active)
            {
                GameEvents.Raise("shop_open:" + id);
                BagPackMiniGame.Launch(this, () => GameEvents.Raise("shop_closed:" + id));
                return;
            }

            UIManager.Instance.OpenShop(this);
            GameEvents.Raise("shop_open:" + id);
        }

        /// <summary>Used by BagPackMiniGame when player drops an item into the open bag.</summary>
        public bool BuyFromBagGame(string productId, int qty, bool suppressChiclets)
        {
            if (qty <= 0) return false;
            if (outOfStock.Contains(productId))
            {
                UIManager.Toast("خلصان يا باشا!", UIKit.Red);
                AudioManager.Play("error");
                return false;
            }
            int total = PriceOf(productId) * qty;
            bool wasUnbroken = MoneyManager.HasUnbroken200;
            if (!MoneyManager.TrySpend(total, productId)) return false;
            if (wasUnbroken)
            {
                MoneyManager.Break200("shop_" + id);
                if (!suppressChiclets && givesChicletsOn200 && !GameManager.Instance.Run.hasFakkaCard)
                    MoneyManager.GiveChiclets(1, id);
            }
            if (productId == "foul")
            {
                UIManager.Toast("سندوتش فول سخن... سرعة زيادة!", UIKit.Gold);
                MoneyManager.AddScore(150, "فول سخن!");
                if (PlayerController.Instance != null)
                    PlayerController.Instance.SpeedMultiplier = Mathf.Max(PlayerController.Instance.SpeedMultiplier, 1.15f);
                GameManager.Instance.Log("ate_foul");
            }
            else
            {
                InventoryManager.Add(productId, qty);
                if (ShoppingListManager.Contains(productId))
                    MoneyManager.AddScore(200, "تمام!");
            }
            if (seller != null) seller.rig?.Talk(1f);
            GameEvents.Raise("bought:" + productId);
            return true;
        }

        public int PriceOf(string productId) => PriceBook.Price(productId);

        /// <summary>Buy qty of a product. Enforces the 200 EGP Fakka Crisis and Chiclets gum mechanic.</summary>
        public bool Buy(string productId, int qty)
        {
            if (qty <= 0) return false;
            if (outOfStock.Contains(productId))
            {
                UIManager.Toast("خلصان يا باشا!", UIKit.Red);
                AudioManager.Play("error");
                return false;
            }
            if (refusesUnbroken200 && MoneyManager.HasUnbroken200)
            {
                UIManager.Toast("معيش فكة للـ 200 يا نجم! فكها من أي محل أو مهمة الأول!", UIKit.Gold);
                UIManager.ComicPop("مفيش فكة!", UIKit.Red);
                AudioManager.Play("error");
                GameInput.Rumble(0.3f, 0.2f, 0.14f);
                return false;
            }
            int total = PriceOf(productId) * qty;
            bool wasUnbroken = MoneyManager.HasUnbroken200;
            if (!MoneyManager.TrySpend(total, productId)) return false;
            if (wasUnbroken)
            {
                MoneyManager.Break200("shop_" + id);
                if (givesChicletsOn200 && !GameManager.Instance.Run.hasFakkaCard)
                {
                    MoneyManager.GiveChiclets(1, id);
                    UIManager.Toast("معلش مفيش فكة... خد لبان شيكليتس بالباقي!", UIKit.Red);
                }
            }
            if (productId == "foul")
            {
                UIManager.Toast("يا سلام! سندوتش فول سخن... سرعة زيادة!", UIKit.Gold);
                MoneyManager.AddScore(150, "فول سخن!");
                GameManager.Instance.Log("ate_foul");
            }
            else
            {
                InventoryManager.Add(productId, qty);
                if (ShoppingListManager.Contains(productId))
                    MoneyManager.AddScore(200, "تمام!");
            }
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
