using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Level 4 - مشوار مش هيخلص: several shops, a delivery, mom's changing instructions and
    /// random events (dog, power cut, out-of-stock card, list change, cousin, neighbour needing help).
    /// </summary>
    public class Level04Director : LevelDirector
    {
        public NPCController owner, nadia, hassan, cousin;
        public DogChaser dog, dog2;
        public EventInteractable gas, hassanDoor;
        public ShopCounter pharmacy, kiosk, veg, ironing;
        public Transform home;

        bool _carryingGas, _helpOffered, _cousinBusy, _leavePrompt;
        static readonly string[] ErrandItems = { "medicine", "tomatoes", "cucumbers", "card_10", "shirt" };

        protected override void OnBegin()
        {
            CarryVisual.ShowCylinder = false;
            var ev = LM.Events;
            ev.Register(RandomEventType.DogChase, d =>
            {
                var pl = PlayerController.Instance;
                if (pl == null) return false;
                foreach (var dg in new[] { dog, dog2 })
                {
                    if (dg == null || dg.chasing) continue;
                    if (Vector3.Distance(dg.transform.position, pl.transform.position) > 40f) continue;
                    dg.StartChase();
                    return true;
                }
                return false;
            });
            ev.Register(RandomEventType.ProductUnavailable, d =>
            {
                if (InventoryManager.Count("card_10") > 0 || kiosk.outOfStock.Contains("card_10")) return false;
                kiosk.outOfStock.Add("card_10");
                return true;
            });
            ev.Register(RandomEventType.ListChange, d =>
            {
                var tomato = ShoppingListManager.Entries.FirstOrDefault(x => x.id == "tomatoes");
                if (tomato == null || InventoryManager.Count("tomatoes") > 0) return false;
                Call(string.IsNullOrEmpty(d.param) ? "l4_cucumber" : d.param);
                return true;
            });
            ev.Register(RandomEventType.NeighborHelp, d =>
            {
                if (_helpOffered) return false;
                OfferHelp();
                return true;
            });
            ev.Register(RandomEventType.CousinEncounter, d =>
            {
                var p = PlayerController.Instance;
                if (_cousinBusy || p == null || Vector3.Distance(cousin.transform.position, p.transform.position) > 45f) return false;
                _cousinBusy = true;
                cousin.walkSpeed = 3.2f;
                cousin.MoveTo(p.transform.position + (cousin.transform.position - p.transform.position).normalized * 1.6f, () =>
                    Say("cousin", () => _cousinBusy = false, cousin.rig));
                return true;
            });
            LM.Events.firstDelayMin = 20f; LM.Events.firstDelayMax = 30f;
            LM.Events.Init(LM.Config);

            After(0.8f, () => Say("l4_bag", null, owner.rig));
        }

        void OfferHelp()
        {
            _helpOffered = true;
            var ni = hassan.GetComponent<NPCInteraction>();
            ni.dialogueId = "help_ask";
            hassan.waveAtPlayer = true;
            hassan.lookRadius = 25f;
            Toast("عم حسن بينادي: يا ابني! يا ابني! ممكن مساعدة؟", UIKit.Gold);
        }

        protected override void OnEvent(string e)
        {
            if (HandleLeaveChoice(e)) return;
            if (Is(e, "bought:", out var item) || Is(e, "inventory:", out item)) { CheckPurchases(); return; }
            switch (e)
            {
                case "l4_got_bag":
                    InventoryManager.Add("nadia_bag", 1);
                    nadia.GetComponent<NPCInteraction>().dialogueId = "nadia";
                    Mark(nadia.transform);
                    After(1.5f, () => Call("l4_start"));
                    return;
                case "call_end:l4_start":
                    Reveal("buy_medicine"); Reveal("buy_veg"); Reveal("buy_card"); Reveal("get_shirt");
                    CheckPurchases();
                    return;
                case "call_end:l4_cucumber":
                    CheckPurchases();
                    return;
                case "l4_delivered":
                    InventoryManager.Remove("nadia_bag", 1);
                    nadia.GetComponent<NPCInteraction>().dialogueId = null;
                    nadia.GetComponent<NPCInteraction>().barks = new[] { "سلملي على ماما يا حبيبي!" };
                    Complete("deliver");
                    Mark((Transform)null);
                    CheckPurchases();
                    return;
                case "power_out":
                    pharmacy.closed = true; pharmacy.closedMessage = "د. منى: النور قاطع يا حبيبي، استنى لما ييجي!";
                    ironing.closed = true; ironing.closedMessage = "عم سمير: المكوة مش شغالة من غير كهربا!";
                    return;
                case "power_on":
                    pharmacy.closed = false; ironing.closed = false;
                    return;
                case "help_accept":
                    gas.interactable = true;
                    Mark(gas.transform, 1.5f);
                    return;
                case "help_decline":
                    hassan.waveAtPlayer = false;
                    hassan.GetComponent<NPCInteraction>().dialogueId = null;
                    return;
                case "interact:gas":
                    _carryingGas = true;
                    gas.gameObject.SetActive(false);
                    CarryVisual.ShowCylinder = true;
                    PlayerController.Instance.SpeedMultiplier = 0.7f;
                    hassanDoor.interactable = true;
                    Mark(hassanDoor.transform, 1.2f);
                    Toast("الأنبوبة تقيلة! امشي بالراحة...", UIKit.Gold);
                    return;
                case "interact:hassan_door":
                    if (!_carryingGas) return;
                    _carryingGas = false;
                    CarryVisual.ShowCylinder = false;
                    PlayerController.Instance.SpeedMultiplier = 1f;
                    hassanDoor.interactable = false;
                    hassan.waveAtPlayer = false;
                    Mark((Transform)null);
                    Say("help_done", null, hassan.rig);
                    return;
                case "help_done":
                    Complete("opt_help");
                    Achievements.Unlock("kind_heart");
                    return;
                case "cousin_refuse":
                    Complete("opt_cousin");
                    cousin.walkSpeed = 1.2f;
                    cousin.MoveTo(new Vector3(-5.8f, 0.15f, Level04Builder.CafeZ - 0.5f));
                    return;
                case "cousin_waste":
                    LM.Timer.Penalty(20f);
                    Toast("ضيّعت 20 ثانية على القهوة مع حمادة!", UIKit.Red);
                    return;
                case "cousin_done":
                    cousin.walkSpeed = 1.2f;
                    cousin.MoveTo(new Vector3(-5.8f, 0.15f, Level04Builder.CafeZ - 0.5f));
                    return;
                case "enter:home":
                    if (_leavePrompt) return;
                    bool ready = Done("deliver") && ShoppingListManager.AllRequiredComplete(ErrandItems);
                    if (_carryingGas) { Toast("لسه شايل أنبوبة عم حسن!", UIKit.Red); }
                    if (ready) { GoHome(); return; }
                    _leavePrompt = true;
                    ConfirmLeave(() => { _leavePrompt = false; GoHome(); }, () => { _leavePrompt = false; PushPlayerBack(Vector3.forward, 6f); });
                    return;
            }
        }

        void GoHome()
        {
            if (_carryingGas) { CarryVisual.ShowCylinder = false; PlayerController.Instance.SpeedMultiplier = 1f; }
            Complete("return_home");
            LM.Complete();
        }

        void CheckPurchases()
        {
            if (!Quest.Visible.Any(o => o.def.id == "buy_medicine")) return;
            if (InventoryManager.Count("medicine") > 0) Complete("buy_medicine");
            var vegEntry = ShoppingListManager.Entries.FirstOrDefault(x => x.id == "tomatoes" || x.id == "cucumbers");
            if (vegEntry != null && ShoppingListManager.IsComplete(vegEntry)) Complete("buy_veg");
            var card = ShoppingListManager.Entries.FirstOrDefault(x => x.id == "card_10");
            if (card != null && ShoppingListManager.IsComplete(card)) Complete("buy_card");
            if (InventoryManager.Count("shirt") > 0) Complete("get_shirt");
            if (Done("deliver") && Done("buy_medicine") && Done("buy_veg") && Done("buy_card") && Done("get_shirt")) Mark(home, 3.5f);
        }
    }
}
