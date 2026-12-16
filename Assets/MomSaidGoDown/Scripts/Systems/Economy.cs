using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>Wallet. Operates on GameManager.Run.money.</summary>
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance { get; private set; }
        void Awake() { Instance = this; }

        static RunState Run => GameManager.Instance.Run;
        public static int Balance => GameManager.Instance != null ? Run.money : 0;

        public static bool CanAfford(int amount) => Balance >= amount;

        public static bool TrySpend(int amount, string reason)
        {
            if (amount < 0) return false;
            if (!CanAfford(amount))
            {
                UIManager.Toast("الفلوس مش مكفية!", UIKit.Red);
                AudioManager.Play("error");
                return false;
            }
            Run.money -= amount;
            GameManager.Instance.Log($"spend:{amount}:{reason}");
            GameEvents.RaiseMoney();
            AudioManager.Play("coin");
            return true;
        }

        public static void Add(int amount, string reason)
        {
            Run.money += amount;
            GameManager.Instance.Log($"gain:{amount}:{reason}");
            GameEvents.RaiseMoney();
        }

        public static void Set(int amount)
        {
            Run.money = amount;
            Run.startMoney = amount;
            GameEvents.RaiseMoney();
        }
    }

    /// <summary>The bags the player carries (purchased items).</summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }
        void Awake() { Instance = this; }

        static RunState Run => GameManager.Instance.Run;

        public static int Count(string id)
        {
            if (GameManager.Instance == null) return 0;
            int n = 0;
            foreach (var s in Run.inventory) if (s.id == id) n += s.qty;
            return n;
        }

        public static int TotalItems => GameManager.Instance == null ? 0 : Run.inventory.Sum(s => s.qty);

        public static IEnumerable<ItemStack> Items => Run.inventory.Where(s => s.qty > 0);

        public static void Add(string id, int qty)
        {
            if (qty <= 0) return;
            var s = Run.inventory.FirstOrDefault(x => x.id == id);
            if (s == null) Run.inventory.Add(new ItemStack { id = id, qty = qty });
            else s.qty += qty;
            GameEvents.RaiseInventory();
            GameEvents.RaiseShoppingList();
            GameEvents.Raise("inventory:" + id);
        }

        public static bool Remove(string id, int qty)
        {
            var s = Run.inventory.FirstOrDefault(x => x.id == id);
            if (s == null || s.qty < qty) return false;
            s.qty -= qty;
            if (s.qty <= 0) Run.inventory.Remove(s);
            GameEvents.RaiseInventory();
            GameEvents.RaiseShoppingList();
            return true;
        }
    }

    /// <summary>Mom's list. Supports dynamic additions / swaps from phone calls.</summary>
    public class ShoppingListManager : MonoBehaviour
    {
        public static ShoppingListManager Instance { get; private set; }
        void Awake() { Instance = this; }

        static RunState Run => GameManager.Instance.Run;

        public static IReadOnlyList<ListEntry> Entries => GameManager.Instance != null ? Run.shoppingList : new List<ListEntry>();

        public static void Add(ListEntry e)
        {
            var existing = Run.shoppingList.FirstOrDefault(x => x.id == e.id);
            if (existing != null) existing.qty = Mathf.Max(existing.qty, e.qty);
            else Run.shoppingList.Add(e.Clone());
            GameEvents.RaiseShoppingList();
            UIManager.Toast("اتضاف للقائمة: " + ContentDatabase.NameOf(e.id) + (e.qty > 1 ? " ×" + e.qty : ""), UIKit.Gold);
        }

        public static void Remove(string id)
        {
            if (Run.shoppingList.RemoveAll(x => x.id == id) > 0)
            {
                GameEvents.RaiseShoppingList();
                UIManager.Toast("اتشال من القائمة: " + ContentDatabase.NameOf(id), UIKit.Red);
            }
        }

        public static bool Contains(string id) => Run.shoppingList.Any(x => x.id == id || x.altId == id);

        public static int Have(ListEntry e) => InventoryManager.Count(e.id);

        public static bool IsComplete(ListEntry e)
        {
            if (InventoryManager.Count(e.id) >= e.qty) return true;
            return !string.IsNullOrEmpty(e.altId) && InventoryManager.Count(e.altId) >= e.altQty;
        }

        public static bool AllRequiredComplete(IEnumerable<string> ids = null)
        {
            foreach (var e in Run.shoppingList)
            {
                if (e.optional) continue;
                if (ids != null && !ids.Contains(e.id)) continue;
                if (!IsComplete(e)) return false;
            }
            return true;
        }

        public static List<ListEntry> Missing()
        {
            return Run.shoppingList.Where(e => !e.optional && !IsComplete(e)).ToList();
        }
    }
}
