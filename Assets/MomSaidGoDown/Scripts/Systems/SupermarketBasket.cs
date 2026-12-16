using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    public struct CheckoutResult
    {
        public bool ok;
        public int total, paid, expectedChange, given, shortBy;
    }

    /// <summary>
    /// Unpaid supermarket basket + cashier transaction. The cashier pays with round notes and
    /// (the first time) hands back short change: the player must notice and complain.
    /// </summary>
    public static class SupermarketBasket
    {
        static readonly Dictionary<string, int> _items = new Dictionary<string, int>();
        public static bool ShortChangeNext = true;
        public static int ShortAmount = 10;
        static CheckoutResult _pending;
        static bool _hasPending;
        public static int CheckoutCount { get; private set; }

        public static IReadOnlyDictionary<string, int> Items => _items;
        public static int Count(string id) => _items.TryGetValue(id, out int n) ? n : 0;
        public static int Total => _items.Sum(kv => PriceBook.Price(kv.Key) * kv.Value);
        public static int ItemCount => _items.Values.Sum();
        public static bool Empty => _items.Count == 0;

        public static void Reset()
        {
            _items.Clear(); ShortChangeNext = true; ShortAmount = Difficulty.ShortChange; _hasPending = false; CheckoutCount = 0;
        }

        public static void Add(string id)
        {
            _items[id] = Count(id) + 1;
            AudioManager.Play("pickup", 0.7f);
            GameEvents.Raise("basket_changed");
        }

        public static void Remove(string id)
        {
            int n = Count(id);
            if (n <= 0) return;
            if (n == 1) _items.Remove(id); else _items[id] = n - 1;
            GameEvents.Raise("basket_changed");
        }

        /// <summary>Takes the money; returns what the cashier hands back (possibly short).</summary>
        public static CheckoutResult Checkout()
        {
            var r = new CheckoutResult { total = Total };
            int money = MoneyManager.Balance;
            if (r.total <= 0 || money < r.total) { r.ok = false; return r; }
            // pay with round notes (50s), like a real Egyptian kiosk transaction
            int paid = Mathf.CeilToInt(r.total / 50f) * 50;
            if (paid > money) paid = money;
            r.paid = paid;
            r.expectedChange = paid - r.total;
            r.shortBy = ShortChangeNext && r.expectedChange >= ShortAmount ? ShortAmount : 0;
            r.given = r.expectedChange - r.shortBy;
            r.ok = true;
            var run = GameManager.Instance.Run;
            run.money -= paid;
            run.money += r.given;
            foreach (var kv in _items)
            {
                InventoryManager.Add(kv.Key, kv.Value);
                int extra = PriceBook.Extra(kv.Key);
                if (extra > 0 && ShoppingListManager.Contains(kv.Key)) run.priceExtra += extra * kv.Value;
            }
            _items.Clear();
            CheckoutCount++;
            _pending = r; _hasPending = true;
            GameEvents.RaiseMoney();
            GameEvents.Raise("checkout_paid");
            return r;
        }

        /// <summary>Player either accepts the change or complains.</summary>
        public static void ResolveChange(bool complained)
        {
            if (!_hasPending) return;
            _hasPending = false;
            var r = _pending;
            ShortChangeNext = false;
            if (r.shortBy > 0)
            {
                if (complained)
                {
                    MoneyManager.Add(r.shortBy, "change_fixed");
                    UIManager.Toast("المعلم سيد: آه والله معاك حق، اتفضل " + r.shortBy + " جنيه. عينك صقر!", UIKit.Green);
                    GameEvents.Raise("change_caught");
                }
                else
                {
                    GameManager.Instance.AddMistake("short_change");
                    GameManager.Instance.Run.SetFlag("short_change_accepted");
                    UIManager.Toast("(الباقي كان ناقص " + r.shortBy + " جنيه... ومخدتش بالك!)", UIKit.Red);
                    GameEvents.Raise("change_missed");
                }
            }
            else
            {
                if (complained) UIManager.Toast("المعلم سيد: عدّهم تاني يا حبيبي، الباقي مظبوط!", UIKit.Gold);
                GameEvents.Raise("change_ok");
            }
        }
    }
}
