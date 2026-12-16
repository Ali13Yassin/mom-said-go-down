using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>Level 5 - المواجهة الأخيرة: back home, elevator (finally working), and mom's inspection.</summary>
    public class Level05Director : LevelDirector
    {
        public NPCController mom, bawab;
        public Transform doorHinge;
        bool _doorOpen, _riding, _inspecting;

        protected override void OnBegin()
        {
            Mark(bawab.transform);
            After(25f, () => { if (!Done("enter_home")) Call("l5_balcony"); });
        }

        protected override void OnEvent(string e)
        {
            switch (e)
            {
                case "tip_bawab":
                    if (MoneyManager.TrySpend(5, "tip"))
                    {
                        Run.SetFlag("tipped_bawab");
                        Complete("opt_tip");
                        Achievements.Unlock("generous");
                        DialogueManager.Instance.PlayLine("عم عبده", "ربنا يخليك يا باشا! الأسانسير تحت أمرك.", bawab.rig, false, null);
                    }
                    return;
                case "talked:bawab":
                    Mark("elevator0", 0.6f);
                    return;
                case "interact:elevator0":
                    if (!_riding && !Done("go_up")) StartCoroutine(Ride());
                    return;
                case "enter:hallway3":
                    if (!Done("go_up")) ArriveTop();
                    return;
                case "interact:apt_door":
                    if (!_doorOpen) StartCoroutine(OpenDoor());
                    return;
                case "enter:apartment":
                    if (!Done("enter_home"))
                    {
                        if (!Done("go_up")) Complete("go_up");
                        Complete("enter_home");
                        Reveal("present");
                        Mark(mom.transform);
                    }
                    return;
                case "talked:mom":
                    if (!_inspecting) Inspection();
                    return;
            }
        }

        void ArriveTop()
        {
            Complete("go_up");
            Reveal("enter_home");
            Mark(doorHinge, 2.8f);
        }

        IEnumerator Ride()
        {
            _riding = true;
            var gm = GameManager.Instance;
            gm.Lock(this);
            AudioManager.Play("ding");
            Toast("الأسانسير اشتغل! معجزة!", UIKit.Green);
            yield return UIManager.Instance.Fade(1f, 0.6f);
            AudioManager.Play("whoosh", 0.5f);
            if (Random.value < 0.5f || AutoPilot.Active)
            {
                Toast("النور قطع في الأسانسير!! ... استنى...", UIKit.Red);
                AudioManager.Play("clunk");
                yield return new WaitForSeconds(1.6f);
                AudioManager.Play("ding", 0.5f);
                Toast("رجع تاني... الحمد لله.", UIKit.Teal);
            }
            yield return new WaitForSeconds(0.8f);
            PlayerController.Instance.Teleport(new Vector3(5.75f, ApartmentBuilder.TopY + 0.05f, -1.6f), 180f);
            AudioManager.Play("ding");
            yield return UIManager.Instance.Fade(0f, 0.6f);
            gm.Unlock(this);
            _riding = false;
            ArriveTop();
        }

        IEnumerator OpenDoor()
        {
            _doorOpen = true;
            var ei = doorHinge.GetComponent<EventInteractable>();
            if (ei != null) ei.interactable = false;
            Quaternion from = doorHinge.localRotation, to = Quaternion.Euler(0, 100, 0);
            for (float t = 0; t < 1f; t += Time.deltaTime * 1.6f) { doorHinge.localRotation = Quaternion.Slerp(from, to, t); yield return null; }
            doorHinge.localRotation = to;
            Mark(mom.transform);
        }

        static readonly Dictionary<string, string> Good = new Dictionary<string, string>
        {
            { "bread_baladi", "العيش... سخن ومقمّر! الله ينوّر." },
            { "sugar", "السكر... تمام، كيلو بالظبط." },
            { "milk_blue", "اللبن أبو غطا أزرق؟ برافو عليك!" },
            { "tea_falaha", "شاي الفلاحة... أبوك هيفرح." },
            { "ghee", "سمنة الريف... ماشي، أحسن من الزبدة أصلاً." },
            { "medicine", "دوا بابا... الحمد لله." },
            { "tomatoes", "الطماطم حمرا وحلوة." },
            { "cucumbers", "الخيار بلدي وحلو." },
            { "card_10", "كارت الشحن... تمام." },
            { "shirt", "قميص أبوك مكوي ومتطبق، كويس." },
        };

        static readonly Dictionary<string, string> Bad = new Dictionary<string, string>
        {
            { "salt", "ملح؟! ده ملح مش سكر يا ولد!" },
            { "milk_red", "ده الغطا الأحمر! أنا قلت الأزرق!" },
            { "bread_fino", "عيش فينو؟ أنا قلت بلدي!" },
            { "tea_nakhla", "شاي النخلة؟! أبوك هيزعل." },
            { "chips", "ومين قالك تجيب شيبس؟!" },
            { "juice", "وعصير كمان؟ إنت فاكر نفسك في رحلة؟" },
        };

        void Inspection()
        {
            _inspecting = true;
            var snapshot = Run.Clone();
            snapshot.totalTime += LM.Timer.Elapsed;
            var ev = ScoreManager.Evaluate(snapshot);
            var lines = new List<DialogueLine>();
            void Mom(string t, string expr = null) => lines.Add(GameContent.L(GameContent.Mom, t, null, expr));
            Mom("جيت أخيراً! هات الشنط وريني جبت إيه...", "surprised");
            foreach (var entry in Run.shoppingList.Where(x => !x.optional))
            {
                string n = ContentDatabase.NameOf(entry.id);
                if (ev.correct.Contains(entry.id)) Mom(Good.TryGetValue(entry.id, out var g) ? g : n + "... تمام.", "happy");
                else if (ev.partial.Contains(entry.id)) Mom(n + "؟ ده ناقص! أنا قلت " + entry.qty + "!", "angry");
                else Mom("فين " + n + "؟! نسيته؟!", "angry");
            }
            foreach (var w in ev.wrong) Mom(Bad.TryGetValue(w, out var b) ? b : "و" + ContentDatabase.NameOf(w) + " ده إيه لازمته؟", "angry");
            Mom("وريني الباقي...");
            if (ev.changeShort) Mom("الباقي " + ev.actualChange + " جنيه بس؟! المفروض " + ev.expectedChange + "! فين الباقي يا ولد؟!", "angry");
            else Mom("الباقي " + ev.actualChange + " جنيه... مظبوط!", "happy");
            Mom(ScoreManager.EndingLineAr(ev.ending), ev.ending == Ending.Perfect || ev.ending == Ending.AlmostPerfect ? "happy" : "angry");
            Mom("طب ما تنزل تجيبلي حاجة تانية؟", "happy");
            lines.Add(GameContent.L(GameContent.Me, "...حاضر يا ماما.", null, "sad"));

            DialogueManager.Instance.PlayLines(lines, mom.rig, true, () => Finish(ev));
        }

        void Finish(Evaluation ev)
        {
            Complete("present");
            var before = new HashSet<string>(SaveManager.Data.achievements);
            if (ev.ending == Ending.Perfect) Achievements.Unlock("perfect_son");
            if (ev.ending == Ending.LegendaryFailure) Achievements.Unlock("legendary_failure");
            if (Run.missedCalls == 0 && GameManager.Instance.InRunFromLevelOne) Achievements.Unlock("no_missed");
            var d = SaveManager.Data;
            if (ev.score > d.bestScore) { d.bestScore = ev.score; d.bestEnding = ScoreManager.EndingTitleAr(ev.ending); }
            SaveManager.Save();
            var fresh = SaveManager.Data.achievements.Where(a => !before.Contains(a)).ToList();
            LastEvaluation = ev;
            LM.Complete();
            AudioManager.Play(ev.ending == Ending.Perfect || ev.ending == Ending.AlmostPerfect ? "success" : "fail");
            UIManager.Instance.ShowFinal(ev, fresh);
        }

        public static Evaluation LastEvaluation;
    }
}
