using UnityEngine;

namespace MomGame
{
    /// <summary>Level 2 - الحارة المصرية: find the bakery, survive traffic, buy 5 baladi loaves, reach the supermarket.</summary>
    public class Level02Director : LevelDirector
    {
        public ShopCounter bakery;
        public Transform marketDoor;
        bool _calledBakery, _promptOpen;

        protected override void OnBegin()
        {
            After(45f, () => { if (!Done("find_bakery")) Toast("مش لاقي الفرن؟ اسأل حد من الناس اللي في الشارع.", UIKit.Gold); });
            After(90f, () => { if (!Done("find_bakery")) Mark(bakery.transform, 2.2f); });
        }

        protected override void OnEvent(string e)
        {
            if (HandleLeaveChoice(e)) return;
            switch (e)
            {
                case "enter:bakery_zone":
                    if (!Done("find_bakery"))
                    {
                        Complete("find_bakery");
                        Mark(bakery.transform, 2.2f);
                        LM.SetCheckpoint(new Vector3(-5.5f, 0.2f, 34f), 0);
                    }
                    if (!_calledBakery) { _calledBakery = true; Call("l2_bakery"); }
                    return;
                case "l2_right_dir":
                    Complete("opt_directions");
                    Mark(bakery.transform, 2.2f);
                    return;
                case "l2_wrong_dir":
                    Toast("(حاسس إن عم حسن مش متأكد خالص...)", UIKit.Gold);
                    return;
                case "bought:bread_fino":
                    Think("ده فينو... ماما قالت بلدي. يا نهار أبيض!");
                    return;
                case "bought:bread_baladi":
                case "inventory:bread_baladi":
                    if (!Done("buy_bread") && InventoryManager.Count("bread_baladi") >= 5)
                    {
                        Complete("buy_bread");
                        Reveal("reach_market");
                        Mark(marketDoor, 3.5f);
                    }
                    return;
                case "shop_closed:bakery":
                    if (InventoryManager.Count("bread_baladi") > 0 && InventoryManager.Count("bread_baladi") < 5)
                        Think("لسه ناقص عيش... ماما قالت خمسة.");
                    return;
                case "enter:market_door":
                    if (_promptOpen) return;
                    if (Done("buy_bread") || InventoryManager.Count("bread_baladi") >= 5)
                    {
                        if (!Done("buy_bread")) Complete("buy_bread");
                        Complete("reach_market");
                        LM.Complete();
                    }
                    else
                    {
                        _promptOpen = true;
                        Say("market_no_bread", () => _promptOpen = false);
                    }
                    return;
                case "l2_go_back":
                    PushPlayerBack(Vector3.left, 5f);
                    Mark(bakery.transform, 2.2f);
                    return;
                case "l2_skip_bread":
                    Run.SetFlag("skipped_bread");
                    Complete("reach_market");
                    LM.Complete();
                    return;
            }
        }
    }
}
