using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    public enum Ending { Perfect, AlmostPerfect, Disaster, LegendaryFailure }
    public enum ArcadeRank { SPlus, A, B, C, F }

    public class AchievementDef
    {
        public string id, titleAr, descAr;
        public AchievementDef(string id, string t, string d) { this.id = id; titleAr = t; descAr = d; }
    }

    public static class Achievements
    {
        public static readonly List<AchievementDef> All = new List<AchievementDef>
        {
            new AchievementDef("perfect_son", "ابن ناس بجد", "جيب كل حاجة صح من غير لبان وباقي بالجنيه."),
            new AchievementDef("legendary_failure", "ممنوع من النزول", "ارجع البيت من غير العيش."),
            new AchievementDef("change_keeper", "فكة بالجنيه", "فك الـ 200 جنيه من غير ولا حتة لبان."),
            new AchievementDef("good_listener", "جدع الشارع", "خلص مهمة جانبية في شارع المحطة."),
            new AchievementDef("speedy", "أسرع من التوك توك", "ارجع لماما في أقل من 3 دقايق."),
            new AchievementDef("untouchable", "محدش يقدر يلمسني", "ارجع من غير ما عربية ولا ميدو يمسكك."),
        };

        public static AchievementDef Get(string id) => All.FirstOrDefault(a => a.id == id);

        public static void Unlock(string id)
        {
            if (SaveManager.UnlockAchievement(id))
            {
                var a = Get(id);
                if (a != null && UIManager.Instance != null) UIManager.Instance.ShowAchievement(a);
                AudioManager.Play("success");
            }
        }
    }

    public class Evaluation
    {
        public int score;
        public int arcadePoints;
        public ArcadeRank rank;
        public Ending ending;
        public List<string> correct = new List<string>();
        public List<string> missing = new List<string>();
        public List<string> partial = new List<string>();
        public List<string> wrong = new List<string>();
        public int expectedChange;
        public int actualChange;
        public int chicletsCount;
        public int chicletsPenalty;
        public bool changeShort;
        public int errors;
        public float itemsScore, moneyScore, timeScore, mistakesScore, optionalScore;
        public bool hasBread;
    }

    /// <summary>
    /// Arcade Score-Attack Evaluator for «تفتيش ماما» (Mama's Bag Inspection).
    /// Awards S+ («ابن ناس بجد») through F («ممنوع من النزول لأسبوع») with Chiclets penalties and Chaos bonus.
    /// </summary>
    public static class ScoreManager
    {
        public const float ParTotal = 360f; // snappy 6-minute par for S+ speed bonus

        static int Count(RunState r, string id)
        {
            int n = 0;
            foreach (var s in r.inventory) if (s.id == id) n += s.qty;
            return n;
        }

        public static Evaluation Evaluate(RunState run)
        {
            var ev = new Evaluation();
            var required = run.shoppingList.Where(e => !e.optional).ToList();
            int requiredCost = 0;

            foreach (var e in required)
            {
                var p = ContentDatabase.Product(e.id);
                requiredCost += (p != null ? p.price : 0) * e.qty;
                int have = Count(run, e.id);
                int haveAlt = string.IsNullOrEmpty(e.altId) ? 0 : Count(run, e.altId);
                if (have >= e.qty) ev.correct.Add(e.id);
                else if (!string.IsNullOrEmpty(e.altId) && haveAlt >= e.altQty) ev.correct.Add(e.id);
                else if (have > 0) ev.partial.Add(e.id);
                else ev.missing.Add(e.id);
            }

            foreach (var s in run.inventory)
            {
                if (s.qty <= 0 || s.id == "nadia_bag") continue;
                bool onList = run.shoppingList.Any(e => e.id == s.id || e.altId == s.id);
                if (!onList) ev.wrong.Add(s.id);
            }
            ev.wrong = ev.wrong.Distinct().ToList();

            ev.hasBread = Count(run, "bread_baladi") > 0;
            ev.chicletsCount = run.chicletsCount;
            ev.chicletsPenalty = run.chicletsCount * 200;

            int tips = run.HasFlag("tipped_bawab") ? 5 : 0;
            ev.expectedChange = Mathf.Max(0, run.startMoney - requiredCost - run.priceExtra - tips);
            ev.actualChange = run.money;
            ev.changeShort = ev.actualChange < ev.expectedChange - 2 && ev.missing.Count == 0 && ev.partial.Count == 0;

            int requiredCount = Mathf.Max(1, required.Count);
            float correctFrac = ev.correct.Count / (float)requiredCount;

            // Arcade point tally
            int itemPts = ev.correct.Count * 1000 - ev.wrong.Count * 250;
            int exactChangePts = (!ev.changeShort && ev.chicletsCount == 0 && correctFrac >= 1f) ? 1000 : 0;
            int speedPts = Mathf.RoundToInt(Mathf.Clamp01(1f - run.totalTime / 720f) * 1500f);
            int questPts = run.sideQuestsDone * 750 + run.bonusScore;
            int hitPenalty = run.carHits * 150;
            ev.arcadePoints = Mathf.Max(0, itemPts + exactChangePts + speedPts + questPts - ev.chicletsPenalty - hitPenalty);

            // Normalized 0..100 score for legacy displays
            ev.itemsScore = Mathf.Clamp(40f * correctFrac - 4f * ev.wrong.Count, 0f, 40f);
            ev.moneyScore = ev.chicletsCount == 0 && !ev.changeShort ? 20f * correctFrac : 8f * correctFrac;
            ev.timeScore = run.totalTime <= ParTotal ? 15f : Mathf.Clamp(15f * (1f - (run.totalTime - ParTotal) / ParTotal), 0f, 15f);
            ev.mistakesScore = Mathf.Clamp(10f - 2f * (run.mistakes + run.carHits), 0f, 10f);
            ev.optionalScore = Mathf.Clamp(run.sideQuestsDone * 5f, 0f, 15f);
            ev.score = Mathf.Clamp(Mathf.RoundToInt(ev.itemsScore + ev.moneyScore + ev.timeScore + ev.mistakesScore + ev.optionalScore), 0, 100);

            ev.errors = ev.missing.Count + ev.partial.Count + ev.wrong.Count + (ev.changeShort ? 1 : 0);

            if (!ev.hasBread && ShoppingListManager.Contains("bread_baladi"))
            {
                ev.rank = ArcadeRank.F;
                ev.ending = Ending.LegendaryFailure;
            }
            else if (ev.errors == 0 && ev.chicletsCount == 0 && ev.arcadePoints >= 3200)
            {
                ev.rank = ArcadeRank.SPlus;
                ev.ending = Ending.Perfect;
            }
            else if (ev.errors == 0 && ev.chicletsCount == 0)
            {
                ev.rank = ArcadeRank.A;
                ev.ending = Ending.Perfect;
            }
            else if (ev.errors <= 1 && ev.chicletsCount <= 1)
            {
                ev.rank = ArcadeRank.B;
                ev.ending = Ending.AlmostPerfect;
            }
            else if (ev.chicletsCount > 0 || ev.errors <= 2)
            {
                ev.rank = ArcadeRank.C;
                ev.ending = Ending.Disaster;
            }
            else
            {
                ev.rank = ArcadeRank.F;
                ev.ending = Ending.LegendaryFailure;
            }
            return ev;
        }

        public static string RankCode(ArcadeRank r)
        {
            switch (r)
            {
                case ArcadeRank.SPlus: return "S+";
                case ArcadeRank.A: return "A";
                case ArcadeRank.B: return "B";
                case ArcadeRank.C: return "C";
                default: return "F";
            }
        }

        public static string RankTitleAr(ArcadeRank r)
        {
            switch (r)
            {
                case ArcadeRank.SPlus: return "ابن ناس بجد (الأسطورة)";
                case ArcadeRank.A: return "راجل البيت";
                case ArcadeRank.B: return "ماشي حالك";
                case ArcadeRank.C: return "هات الشبشب";
                default: return "ممنوع من النزول لأسبوع";
            }
        }

        public static string RankVerdictAr(ArcadeRank r)
        {
            switch (r)
            {
                case ArcadeRank.SPlus: return "الله أكبر عليك يا حبيبي! كله تمام والباقي بالجنيه؟ خد الـ 5 جنيه دي هاتلك حاجة ساقعة!";
                case ArcadeRank.A: return "شاطر يا واد، بس اتأخرت شوية… كنت فين؟";
                case ArcadeRank.B: return "الجبنة دي مش اللي قلتلك عليها! بس يلا، أحسن من مفيش.";
                case ArcadeRank.C: return "إنت جايبلي باقي الفلوس لبان يا فالح؟!";
                default: return "نزلتك تجيب عيش رجعتلي من غير عيش؟! استنى أبوك!";
            }
        }

        public static string EndingTitleAr(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return "ابن ناس بجد";
                case Ending.AlmostPerfect: return "راجل البيت";
                case Ending.Disaster: return "هات الشبشب";
                default: return "ممنوع من النزول لأسبوع";
            }
        }

        public static string EndingTitleEn(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return "S+ LEGEND";
                case Ending.AlmostPerfect: return "A-RANK";
                case Ending.Disaster: return "C-RANK";
                default: return "F-RANK";
            }
        }

        public static string EndingLineAr(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return RankVerdictAr(ArcadeRank.SPlus);
                case Ending.AlmostPerfect: return RankVerdictAr(ArcadeRank.A);
                case Ending.Disaster: return RankVerdictAr(ArcadeRank.C);
                default: return RankVerdictAr(ArcadeRank.F);
            }
        }
    }
}
