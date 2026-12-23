using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    public enum WalletScenarioKind
    {
        Unbroken200,      // Classic 200 EGP Fakka crisis
        TightExactCash,   // Already small change, but tight budget — side quests earn cash!
        MixedBills,       // 50s & 20s — grocers try sneaky Chiclets bluffs
        ImpossibleCraving // Extra cash + Mama demands an extraordinary quest item from minute 0!
    }

    public class WalletScenarioInfo
    {
        public WalletScenarioKind kind;
        public string id;
        public string titleAr;
        public string subtitleAr;
        public Color accent;
    }

    /// <summary>
    /// Description of an active Side Quest offer shown on Edgar Wright freeze-frame interception cards.
    /// Always includes an explicit Reward Preview so the player knows exactly what they gain by accepting!
    /// </summary>
    public class QuestOffer
    {
        public string id;
        public string npcNameAr;
        public string npcStatLineAr;
        public string titleAr;
        public string pitchLineAr;
        public string rewardPreviewAr;
        public Color accent;
        public Action onAccept;
    }

    /// <summary>
    /// Randomizes every run's Starting Wallet, Errand List, and Active Street Quest Deck
    /// so no two runs feel the same and players aren't forced to break a 200 EGP note every single run.
    /// </summary>
    public static class RunRandomizer
    {
        static readonly string[] GroceryPool = { "cheese", "pasta", "sugar", "milk_blue", "tea_falaha", "rice", "ghee" };

        static readonly WalletScenarioInfo[] Wallets =
        {
            new WalletScenarioInfo
            {
                kind = WalletScenarioKind.Unbroken200,
                id = "unbroken_200",
                titleAr = "ورقة ٢٠٠ ناشفة!",
                subtitleAr = "معاك ٢٠٠ جنيه مش مفكوكة — المحلات هتغلبك لحد ما تفكّها!",
                accent = UIKit.Gold
            },
            new WalletScenarioInfo
            {
                kind = WalletScenarioKind.TightExactCash,
                id = "tight_cash",
                titleAr = "فكة على القد بالظبط!",
                subtitleAr = "معاك فكة جاهزة، بس الفلوس محسوبة بالجنيه — اعمل مهمات تكسب كاش!",
                accent = UIKit.Green
            },
            new WalletScenarioInfo
            {
                kind = WalletScenarioKind.MixedBills,
                id = "mixed_bills",
                titleAr = "خمسينات وعشرينات!",
                subtitleAr = "مش محتاج تفك ٢٠٠، بس البقالين هيحاولوا يضحكوا عليك بلبان!",
                accent = UIKit.Teal
            },
            new WalletScenarioInfo
            {
                kind = WalletScenarioKind.ImpossibleCraving,
                id = "craving_run",
                titleAr = "طلب مستحيل في القاهرة!",
                subtitleAr = "ماما مزاجها رايق وطلبت طلبات زيادة — الشارع كله مهمات النهارده!",
                accent = Pal.H("#E91E63")
            }
        };

        public static WalletScenarioInfo RollWallet(WalletScenarioKind? forced = null)
        {
            if (forced.HasValue)
                return Wallets.First(w => w.kind == forced.Value);

            float r = UnityEngine.Random.value;
            if (r < 0.30f) return Wallets[0];
            if (r < 0.60f) return Wallets[1];
            if (r < 0.80f) return Wallets[2];
            return Wallets[3];
        }

        /// <summary>Populates Mama's randomized starter shopping list and applies the rolled wallet scenario.</summary>
        public static WalletScenarioInfo SetupRunEconomy(RunState run, WalletScenarioKind? forcedWallet = null)
        {
            run.shoppingList.Clear();
            run.inventory.Clear();
            run.chicletsCount = 0;
            run.bonusScore = 0;
            run.sideQuestsDone = 0;
            run.chaosMultiplier = 1f;
            run.hasFakkaCard = false;

            var wallet = RollWallet(forcedWallet);
            run.walletScenario = wallet.id;

            // Always 5 Baladi bread + 2 randomized items from distinct pools
            ShoppingListManager.Add(new ListEntry { id = "bread_baladi", qty = 5 }, silent: true);
            var picks = GroceryPool.OrderBy(_ => UnityEngine.Random.value).Take(2).ToList();
            foreach (var id in picks)
                ShoppingListManager.Add(new ListEntry { id = id, qty = 1 }, silent: true);

            if (wallet.kind == WalletScenarioKind.ImpossibleCraving)
            {
                string extra = UnityEngine.Random.value < 0.5f ? "shirt" : "medicine";
                ShoppingListManager.Add(new ListEntry { id = extra, qty = 1 }, silent: true);
            }

            // Compute exact cost of Mama's list so TightExactCash feels genuinely tense
            int exactCost = 0;
            foreach (var e in ShoppingListManager.Entries)
                exactCost += PriceBook.Price(e.id) * e.qty;

            switch (wallet.kind)
            {
                case WalletScenarioKind.Unbroken200:
                    MoneyManager.Set(200, unbroken200: true);
                    break;
                case WalletScenarioKind.TightExactCash:
                    MoneyManager.Set(Mathf.Max(35, exactCost + 6), unbroken200: false);
                    break;
                case WalletScenarioKind.MixedBills:
                    MoneyManager.Set(Mathf.Max(110, exactCost + 35), unbroken200: false);
                    break;
                case WalletScenarioKind.ImpossibleCraving:
                    MoneyManager.Set(Mathf.Max(140, exactCost + 45), unbroken200: false);
                    break;
            }

            return wallet;
        }

        /// <summary>Shuffles a list of quest IDs and selects N active street interrupters for this run.</summary>
        public static HashSet<string> PickActiveQuests(IEnumerable<string> allQuestIds, int count)
        {
            return new HashSet<string>(allQuestIds.OrderBy(_ => UnityEngine.Random.value).Take(count));
        }
    }
}
