using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    public enum Ending { Perfect, AlmostPerfect, Disaster, LegendaryFailure }

    public class AchievementDef
    {
        public string id, titleAr, descAr;
        public AchievementDef(string id, string t, string d) { this.id = id; titleAr = t; descAr = d; }
    }

    public static class Achievements
    {
        public static readonly List<AchievementDef> All = new List<AchievementDef>
        {
            new AchievementDef("perfect_son", "الابن المثالي", "جيب كل حاجة صح والباقي مظبوط."),
            new AchievementDef("legendary_failure", "فشل أسطوري", "ارجع البيت من غير العيش."),
            new AchievementDef("change_keeper", "فاكر الباقي", "اكتشف إن الكاشير إداك باقي ناقص."),
            new AchievementDef("kid_friend", "صديق الأطفال", "رجّع الكورة لكريم."),
            new AchievementDef("good_listener", "مستمع جيد", "اسمع أم سيد للآخر."),
            new AchievementDef("no_missed", "ولا مكالمة فايتة", "خلّص اللعبة من غير ما تفوّت مكالمة لماما."),
            new AchievementDef("speedy", "أسرع من التوك توك", "خلّص الحارة في أقل من 100 ثانية."),
            new AchievementDef("kind_heart", "قلب طيب", "ساعد عم حسن يشيل الأنبوبة."),
            new AchievementDef("untouchable", "محدش يقدر يلمسني", "عدّي الحارة من غير ما عربية تخبطك."),
            new AchievementDef("generous", "إيده مفتوحة", "إدي عم عبده حق الشاي."),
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
        public Ending ending;
        public List<string> correct = new List<string>();
        public List<string> missing = new List<string>();
        public List<string> partial = new List<string>();
        public List<string> wrong = new List<string>();
        public int expectedChange;
        public int actualChange;
        public bool changeShort;
        public int errors;
        public float itemsScore, moneyScore, timeScore, mistakesScore, optionalScore;
        public bool hasBread;
    }

    /// <summary>Computes the 0-100 score and the ending from the run state.</summary>
    public static class ScoreManager
    {
        public const float ParTotal = 750f;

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
            var accounted = new Dictionary<string, int>();
            int requiredCost = 0;

            foreach (var e in required)
            {
                var p = ContentDatabase.Product(e.id);
                requiredCost += (p != null ? p.price : 0) * e.qty;
                int have = Count(run, e.id);
                int haveAlt = string.IsNullOrEmpty(e.altId) ? 0 : Count(run, e.altId);
                if (have >= e.qty) { ev.correct.Add(e.id); accounted[e.id] = e.qty; }
                else if (!string.IsNullOrEmpty(e.altId) && haveAlt >= e.altQty) { ev.correct.Add(e.id); accounted[e.altId] = e.altQty; }
                else if (have > 0) { ev.partial.Add(e.id); accounted[e.id] = have; }
                else ev.missing.Add(e.id);
            }

            // Anything carried that mom did not ask for (wrong brand, salt instead of sugar...).
            foreach (var s in run.inventory)
            {
                if (s.qty <= 0 || s.id == "nadia_bag") continue;
                bool onList = run.shoppingList.Any(e => e.id == s.id || e.altId == s.id);
                if (!onList) ev.wrong.Add(s.id);
            }
            ev.wrong = ev.wrong.Distinct().ToList();

            ev.hasBread = Count(run, "bread_baladi") > 0;
            int tips = run.HasFlag("tipped_bawab") ? 5 : 0;
            ev.expectedChange = Mathf.Max(0, run.startMoney - requiredCost - run.priceExtra - tips);
            ev.actualChange = run.money;
            ev.changeShort = ev.actualChange < ev.expectedChange - 2 && ev.missing.Count == 0 && ev.partial.Count == 0;

            int requiredCount = Mathf.Max(1, required.Count);
            float correctFrac = ev.correct.Count / (float)requiredCount;
            ev.itemsScore = 40f * correctFrac - 4f * ev.wrong.Count;
            ev.itemsScore = Mathf.Clamp(ev.itemsScore, 0f, 40f);

            if (ev.expectedChange <= 0) ev.moneyScore = 20f;
            else ev.moneyScore = 20f * Mathf.Clamp01(ev.actualChange / (float)ev.expectedChange);
            // Bringing change back by skipping purchases is not a money win.
            ev.moneyScore *= Mathf.Lerp(0.3f, 1f, correctFrac);

            float t = run.totalTime;
            float par = ParTotal * Difficulty.TimeMul;
            ev.timeScore = t <= par ? 15f : Mathf.Clamp(15f * (1f - (t - par) / par), 0f, 15f);
            ev.mistakesScore = Mathf.Clamp(10f - 2f * (run.mistakes + run.missedCalls), 0f, 10f);
            int totalOpt = Mathf.Max(1, ContentDatabase.TotalOptional);
            ev.optionalScore = 15f * Mathf.Clamp01(run.optionalDone.Count / (float)totalOpt);

            ev.score = Mathf.Clamp(Mathf.RoundToInt(ev.itemsScore + ev.moneyScore + ev.timeScore + ev.mistakesScore + ev.optionalScore), 0, 100);

            ev.errors = ev.missing.Count + ev.partial.Count + ev.wrong.Count + (ev.changeShort ? 1 : 0);
            if (!ev.hasBread) ev.ending = Ending.LegendaryFailure;
            else if (ev.errors == 0) ev.ending = Ending.Perfect;
            else if (ev.errors == 1) ev.ending = Ending.AlmostPerfect;
            else ev.ending = Ending.Disaster;
            return ev;
        }

        public static string EndingTitleAr(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return "الابن المثالي";
                case Ending.AlmostPerfect: return "تقريباً مثالي";
                case Ending.Disaster: return "كارثة";
                default: return "فشل أسطوري";
            }
        }

        public static string EndingTitleEn(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return "PERFECT SON";
                case Ending.AlmostPerfect: return "ALMOST PERFECT";
                case Ending.Disaster: return "DISASTER";
                default: return "LEGENDARY FAILURE";
            }
        }

        public static string EndingLineAr(Ending e)
        {
            switch (e)
            {
                case Ending.Perfect: return "الله! كل حاجة صح والباقي مظبوط؟! ده إنت ابن أمك بجد!";
                case Ending.AlmostPerfect: return "مش بطال... غلطة واحدة بس. هعديهالك المرة دي.";
                case Ending.Disaster: return "يا نهار أبيض! إيه اللي إنت جايبه ده؟! ده أنا لو كنت نزلت بنفسي كان أحسن!";
                default: return "إنت نزلت تجيب عيش... ورجعت من غير عيش؟!! ده فشل أسطوري يا ابني!";
            }
        }
    }
}
