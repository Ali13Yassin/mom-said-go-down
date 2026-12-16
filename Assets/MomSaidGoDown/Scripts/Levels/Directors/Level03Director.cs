using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>Level 3 - السوبر ماركت: basket, look-alike products, phone-call changes, budget, cashier and change.</summary>
    public class Level03Director : LevelDirector
    {
        public ProductPickup[] slots;
        public NPCController cashier, clerk;
        public Transform basketStack, exitPoint;

        bool _hasBasket, _butterHandled, _leavePrompt;
        static readonly string[] MarketItems = { "sugar", "milk_blue", "tea_falaha", "butter", "ghee" };

        protected override void OnBegin()
        {
            SupermarketBasket.Reset();
            CarryVisual.ShowBasket = false;
            Mark(basketStack, 1.5f);
            LM.Events.Register(RandomEventType.PriceIncrease, d =>
            {
                var candidates = slots.Where(s => s != null && !s.unavailable && SupermarketBasket.Count(s.productId) == 0 && InventoryManager.Count(s.productId) == 0).ToList();
                if (candidates.Count == 0) return false;
                // prefer something on mom's list so the change matters
                var onList = candidates.Where(s => ShoppingListManager.Contains(s.productId)).ToList();
                var pick = (onList.Count > 0 ? onList : candidates)[Random.Range(0, (onList.Count > 0 ? onList : candidates).Count)];
                PriceBook.Increase(pick.productId, 5);
                foreach (var s in slots) if (s != null) s.RefreshLabel();
                Toast("سعر " + ContentDatabase.NameOf(pick.productId) + " زاد 5 جنيه!", UIKit.Red);
                return true;
            });
            After(4f, () => Call("l3_enter"));
            After(70f, () => { if (!_butterHandled && ShoppingListManager.Contains("butter")) ButterOut(); });
            UpdateHud();
        }

        protected override void OnEvent(string e)
        {
            if (HandleLeaveChoice(e)) return;
            if (Is(e, "basket_add:", out var addId))
            {
                if (!_hasBasket) { Toast("خد سلة الأول من جنب الباب!", UIKit.Red); AudioManager.Play("error"); return; }
                SupermarketBasket.Add(addId);
                if (!ShoppingListManager.Contains(addId)) Toast(ContentDatabase.NameOf(addId) + "... ده مش في قائمة ماما!", UIKit.Gold);
                UpdateHud(); CheckItems();
                return;
            }
            if (Is(e, "basket_remove:", out var remId)) { SupermarketBasket.Remove(remId); UpdateHud(); return; }
            if (e == "product:butter" && !_butterHandled) { ButterOut(); return; }

            switch (e)
            {
                case "interact:baskets":
                    if (_hasBasket) return;
                    _hasBasket = true;
                    CarryVisual.ShowBasket = true;
                    Complete("take_basket");
                    Reveal("find_items");
                    Mark((Transform)null);
                    UpdateHud();
                    return;
                case "call_end:l3_enter":
                case "call_end:l3_butter_out":
                    CheckItems();
                    return;
                case "butter_out":
                    if (ShoppingListManager.Contains("butter")) After(1.5f, () => Call("l3_butter_out"));
                    return;
                case "talked:cashier":
                    if (SupermarketBasket.Empty)
                    {
                        DialogueManager.Instance.PlayLine("المعلم سيد", _hasBasket ? "السلة فاضية يا باشا! لف هات حاجتك الأول." : "خد سلة الأول يا حبيبي.", cashier.rig, false, null);
                        return;
                    }
                    UIManager.Instance.OpenCheckout(() =>
                    {
                        Complete("pay");
                        Reveal("leave_market");
                        UpdateHud();
                        if (ShoppingListManager.AllRequiredComplete(MarketItems)) Mark(exitPoint, 2f);
                        CheckItems();
                    });
                    return;
                case "change_caught":
                    Complete("opt_change");
                    Achievements.Unlock("change_keeper");
                    return;
                case "change_ok":
                    Complete("opt_change");
                    return;
                case "enter:market_exit":
                    if (_leavePrompt) return;
                    if (!SupermarketBasket.Empty)
                    {
                        _leavePrompt = true;
                        PushPlayerBack(Vector3.forward, 6f);
                        Say("market_hold", () => _leavePrompt = false, cashier.rig);
                        return;
                    }
                    if (!ShoppingListManager.AllRequiredComplete(MarketItems))
                    {
                        _leavePrompt = true;
                        ConfirmLeave(() => { _leavePrompt = false; Leave(); }, () => { _leavePrompt = false; PushPlayerBack(Vector3.forward, 6f); });
                        return;
                    }
                    Leave();
                    return;
            }
        }

        void Leave()
        {
            CarryVisual.ShowBasket = false;
            if (!Done("leave_market")) Complete("leave_market");
            LM.Complete();
        }

        void ButterOut()
        {
            _butterHandled = true;
            Say("butter_out", null, clerk != null ? clerk.rig : null);
        }

        void CheckItems()
        {
            if (Done("find_items")) return;
            var needed = ShoppingListManager.Entries.Where(x => !x.optional && MarketItems.Contains(x.id)).ToList();
            if (needed.Count == 0) return;
            bool all = needed.All(x => InventoryManager.Count(x.id) + SupermarketBasket.Count(x.id) >= x.qty);
            QuestManager.Instance.SetText("find_items", "لم حاجات القائمة في السلة (" + needed.Count(x => InventoryManager.Count(x.id) + SupermarketBasket.Count(x.id) >= x.qty) + "/" + needed.Count + ")");
            if (all)
            {
                Complete("find_items");
                Reveal("pay");
                Mark(cashier.transform);
            }
        }

        void UpdateHud()
        {
            UIManager.Instance.SetExtraHud(_hasBasket ? "السلة: " + SupermarketBasket.ItemCount + " - " + SupermarketBasket.Total + " جنيه" : null);
        }
    }
}
