using System.Collections;
using UnityEngine;

namespace MomGame
{
    /// <summary>Level 1 - النزول من البيت: mom's list, keys, locked door, broken elevator, kid's ball, nosy neighbour, bawab.</summary>
    public class Level01Director : LevelDirector
    {
        public NPCController mom, kid, neighbor, bawab;
        public GameObject neighborBlocker, keys;
        public Transform doorHinge;
        public Light hallLight;

        bool _doorOpen, _neighborTalking, _elevatorBusy, _milkCalled;

        protected override void OnBegin()
        {
            LM.Events.Register(RandomEventType.BrokenElevator, d => true);
            Mark(mom.transform);
            After(1.2f, () => Say("mom_wake", () => Reveal("talk_mom"), mom.rig, true));
        }

        protected override void OnEvent(string e)
        {
            switch (e)
            {
                case "talked:mom":
                    if (!Done("talk_mom"))
                    {
                        Complete("talk_mom");
                        Reveal("find_keys");
                        mom.GetComponent<NPCInteraction>().dialogueId = "mom_hurry";
                        if (Run.HasFlag("has_keys")) { Complete("find_keys"); Reveal("leave_apt"); Mark(doorHinge, 2.8f); }
                        else Mark(keys.transform, 1.2f);
                    }
                    return;
                case "l1_add_bread": ShoppingListManager.Add(new ListEntry { id = "bread_baladi", qty = 5 }); return;
                case "l1_add_sugar": ShoppingListManager.Add(new ListEntry { id = "sugar", qty = 1 }); return;
                case "l1_money":
                    MoneyManager.Set(300);
                    AudioManager.Play("coin");
                    Toast("ماما إدتك 300 جنيه!", UIKit.Green);
                    return;
                case "l1_sassy": Toast("ماما بصتلك بصة... فهمت منها كل حاجة.", UIKit.Red); mom.rig.SetExpression("angry", 4f); return;

                case "interact:keys":
                    Run.SetFlag("has_keys");
                    keys.SetActive(false);
                    Toast("لقيت المفاتيح بين مخدات الكنبة!", UIKit.Green);
                    if (Done("talk_mom")) { Complete("find_keys"); Reveal("leave_apt"); Mark(doorHinge, 2.8f); }
                    return;

                case "interact:apt_door":
                    if (_doorOpen) return;
                    if (!Done("talk_mom"))
                    {
                        DialogueManager.Instance.PlayLine(GameContent.Mom, "رايح فين؟! تعالى المطبخ الأول!", mom.rig, true, null);
                        return;
                    }
                    if (!Run.HasFlag("has_keys"))
                    {
                        AudioManager.Play("error");
                        Think("الباب مقفول بالمفتاح... هي المفاتيح فين؟ ماما قالت في الصالة.");
                        return;
                    }
                    StartCoroutine(OpenDoor());
                    return;

                case "enter:hallway3":
                    if (_doorOpen && !Done("leave_apt"))
                    {
                        Complete("leave_apt");
                        Reveal("call_elevator");
                        Mark("elevator", 0.6f);
                        LM.SetCheckpoint(new Vector3(0, ApartmentBuilder.TopY + 0.05f, -1.5f), 0);
                    }
                    return;

                case "interact:elevator":
                    if (!Done("call_elevator") && !_elevatorBusy) StartCoroutine(BrokenElevator());
                    return;

                case "enter:floor4":
                    if (!Done("call_elevator")) { Complete("call_elevator"); Toast("(على فكرة... الأسانسير عطلان أصلاً)", UIKit.Gold); }
                    Reveal("go_down");
                    Toast("العفش سادد السلم! اتنطط من فوقه بـ Space", UIKit.Gold, 4f);
                    LM.SetCheckpoint(new Vector3(1.6f, 4 * ApartmentBuilder.H + 0.05f, 1f), -90);
                    return;
                case "enter:floor2":
                    if (!Done("call_elevator")) { Complete("call_elevator"); Toast("(على فكرة... الأسانسير عطلان أصلاً)", UIKit.Gold); }
                    Reveal("go_down");
                    if (!_milkCalled) { _milkCalled = true; Call("l1_milk"); }
                    LM.SetCheckpoint(new Vector3(-1.5f, 6.05f, 1f), 0);
                    return;

                case "enter:neighbor_zone":
                    if (!Done("pass_neighbor") && !_neighborTalking && !DialogueManager.Instance.IsActive)
                    {
                        _neighborTalking = true;
                        Reveal("pass_neighbor");
                        Mark(neighbor.transform);
                        Say("neighbor_l1", () => _neighborTalking = false, neighbor.rig);
                    }
                    return;
                case "talked:neighbor":
                    _neighborTalking = false;
                    return;
                case "neighbor_listen":
                    Complete("opt_listen");
                    Achievements.Unlock("good_listener");
                    return;
                case "neighbor_rude":
                    Run.SetFlag("rude_neighbor");
                    return;
                case "neighbor_done":
                    if (!Done("pass_neighbor"))
                    {
                        Complete("pass_neighbor");
                        if (neighborBlocker != null) neighborBlocker.SetActive(false);
                        neighbor.MoveTo(new Vector3(2.5f, 4.5f, 7.8f));
                        var ni = neighbor.GetComponent<NPCInteraction>();
                        ni.dialogueId = null;
                        ni.barks = new[] { "روح يا حبيبي، روح... بس سلملي على مامتك!", "لسه هنا؟ ده العيش هيخلص!" };
                        Mark((Transform)null);
                        LM.SetCheckpoint(new Vector3(1.5f, 4.55f, 6.8f), 180);
                    }
                    return;

                case "ball_returned":
                    Complete("opt_ball");
                    Achievements.Unlock("kid_friend");
                    DialogueManager.Instance.PlayLine("كريم", "جوووون! شكراً يا عمو، إنت أحسن من صلاح!", kid.rig, false, null);
                    return;

                case "enter:lobby":
                    if (!Done("go_down"))
                    {
                        if (!Done("call_elevator")) Complete("call_elevator");
                        Complete("go_down");
                        Reveal("exit_building");
                        Mark(bawab.transform);
                        LM.SetCheckpoint(new Vector3(0, 0.05f, -2f), 180);
                    }
                    return;
                case "greet_bawab":
                    Complete("opt_bawab");
                    return;
                case "enter:exit":
                    if (Done("go_down"))
                    {
                        Complete("exit_building");
                        LM.Complete();
                    }
                    return;
            }
        }

        IEnumerator OpenDoor()
        {
            _doorOpen = true;
            var ei = doorHinge.GetComponent<EventInteractable>();
            if (ei != null) ei.interactable = false;
            Toast("فتحت الباب... يلا بينا!", UIKit.Teal);
            Quaternion from = doorHinge.localRotation, to = Quaternion.Euler(0, 100, 0);
            for (float t = 0; t < 1f; t += Time.deltaTime * 1.6f) { doorHinge.localRotation = Quaternion.Slerp(from, to, t); yield return null; }
            doorHinge.localRotation = to;
            Mark("elevator", 0.6f);
        }

        IEnumerator BrokenElevator()
        {
            _elevatorBusy = true;
            Toast("الأسانسير جاي... الدور الأرضي... الأول...", UIKit.Teal);
            AudioManager.Play("ding", 0.4f);
            yield return new WaitForSeconds(2.2f);
            AudioManager.Play("clunk");
            float baseI = hallLight != null ? hallLight.intensity : 0f;
            for (int i = 0; i < 8; i++)
            {
                if (hallLight != null) hallLight.intensity = i % 2 == 0 ? 0.1f : baseI;
                yield return new WaitForSeconds(0.12f);
            }
            if (hallLight != null) hallLight.intensity = baseI;
            LM.Events.Trigger("ev_elevator");
            yield return new WaitForSeconds(0.4f);
            Say("elevator_broken", () =>
            {
                Complete("call_elevator");
                Reveal("go_down");
                Mark((Transform)null);
                _elevatorBusy = false;
            });
        }
    }
}
