using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>Wallet + 200 EGP Fakka Crisis + Chiclets gum penalty + Chaos Score.</summary>
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance { get; private set; }
        void Awake() { Instance = this; }

        static RunState Run => GameManager.Instance.Run;
        public static int Balance => GameManager.Instance != null ? Run.money : 0;
        public static bool HasUnbroken200 => GameManager.Instance != null && Run.hasUnbroken200;
        public static int Chiclets => GameManager.Instance != null ? Run.chicletsCount : 0;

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

        public static void Set(int amount, bool unbroken200 = true)
        {
            Run.money = amount;
            Run.startMoney = amount;
            Run.hasUnbroken200 = unbroken200 && amount >= 200;
            GameEvents.RaiseMoney();
        }

        /// <summary>Breaks Mama's crisp 200 EGP note into usable small change (فكة).</summary>
        public static void Break200(string reason)
        {
            if (GameManager.Instance == null || !Run.hasUnbroken200) return;
            Run.hasUnbroken200 = false;
            GameManager.Instance.Log("broke_200:" + reason);
            GameEvents.RaiseMoney();
            GameEvents.Raise("fakka_unlocked");
            AudioManager.Play("coin", 1f, 1.15f);
            GameInput.Rumble(0.2f, 0.5f, 0.16f);
            UIManager.ComicPop("فكة! +200", UIKit.Gold);
        }

        /// <summary>Shopkeeper gives Chiclets gum instead of real coins (-200 PTS each at Mama's inspection).</summary>
        public static void GiveChiclets(int count, string reason)
        {
            if (GameManager.Instance == null || count <= 0) return;
            if (Run.hasFakkaCard)
            {
                UIManager.ComicPop("كارت الفكة!", UIKit.Green);
                return;
            }
            Run.chicletsCount += count;
            GameManager.Instance.Log($"chiclets:{count}:{reason}");
            GameEvents.RaiseMoney();
            AudioManager.Play("error", 0.8f);
            GameInput.Rumble(0.4f, 0.25f, 0.2f);
            UIManager.ComicPop($"لبان شيكليتس! -{count * 200}", UIKit.Red);
        }

        /// <summary>Awards arcade score scaled by the current Chaos Multiplier.</summary>
        public static void AddScore(int basePoints, string comicLabel = null)
        {
            if (GameManager.Instance == null || basePoints == 0) return;
            int total = Mathf.RoundToInt(basePoints * Mathf.Max(1f, Run.chaosMultiplier));
            Run.bonusScore += total;
            GameEvents.RaiseMoney();
            if (!string.IsNullOrEmpty(comicLabel))
                UIManager.ComicPop(comicLabel + (total > 0 ? $" +{total}" : ""), total >= 0 ? UIKit.Gold : UIKit.Red);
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

    /// <summary>Mama's visual shopping list. Supports non-intrusive GTA-style additions.</summary>
    public class ShoppingListManager : MonoBehaviour
    {
        public static ShoppingListManager Instance { get; private set; }
        void Awake() { Instance = this; }

        static RunState Run => GameManager.Instance.Run;

        public static IReadOnlyList<ListEntry> Entries => GameManager.Instance != null ? Run.shoppingList : new List<ListEntry>();

        public static void Add(ListEntry e, bool silent = false)
        {
            var existing = Run.shoppingList.FirstOrDefault(x => x.id == e.id);
            if (existing != null) existing.qty = Mathf.Max(existing.qty, e.qty);
            else Run.shoppingList.Add(e.Clone());
            GameEvents.RaiseShoppingList();
            if (!silent)
            {
                string label = "+ " + ContentDatabase.NameOf(e.id) + (e.qty > 1 ? " ×" + e.qty : "");
                UIManager.MamaToast(label, e.id);
            }
        }

        public static void Remove(string id)
        {
            if (Run.shoppingList.RemoveAll(x => x.id == id) > 0)
            {
                GameEvents.RaiseShoppingList();
                UIManager.MamaToast("بلاش " + ContentDatabase.NameOf(id), id);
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
