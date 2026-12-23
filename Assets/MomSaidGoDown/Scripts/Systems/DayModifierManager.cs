using System;
using UnityEngine;

namespace MomGame
{
    public enum DayModifierKind
    {
        FridayRush,
        DerbyNight,
        PowerCut,
        SurpriseGuests,
        StreetWedding,
        PaydayChaos
    }

    public class DayModifierInfo
    {
        public DayModifierKind kind;
        public string id;
        public string titleAr;
        public string subtitleAr;
        public Color accent;
    }

    /// <summary>
    /// Rolls 1 of the 6 Day Modifiers at the start of every arcade run in Sharea Al-Mahatta.
    /// </summary>
    public static class DayModifiers
    {
        public static readonly DayModifierInfo[] All =
        {
            new DayModifierInfo { kind = DayModifierKind.FridayRush, id = "friday_rush", titleAr = "قبل صلاة الجمعة!", subtitleAr = "الشارع بيجري ×1.5 والمحلات قربت تقفل!", accent = UIKit.Gold },
            new DayModifierInfo { kind = DayModifierKind.DerbyNight, id = "derby_night", titleAr = "ماتش الأهلي والزمالك!", subtitleAr = "لما ييجي جون الكل بيثبت — استغل الفرصة!", accent = UIKit.Red },
            new DayModifierInfo { kind = DayModifierKind.PowerCut, id = "power_cut", titleAr = "خطة تخفيف الأحمال!", subtitleAr = "الأسانسير فاصل والنور قاطع... خد السلم أو السبت!", accent = Pal.H("#7C4DFF") },
            new DayModifierInfo { kind = DayModifierKind.SurpriseGuests, id = "surprise_guests", titleAr = "ضيوف على غفلة!", subtitleAr = "ماما هتزود طلبات على الواتساب — بس النقط دبل!", accent = UIKit.Teal },
            new DayModifierInfo { kind = DayModifierKind.StreetWedding, id = "street_wedding", titleAr = "فرح شعبي في الشارع!", subtitleAr = "الصوان قافل الشارع الرئيسي — عدّي من الحواري!", accent = Pal.H("#E91E63") },
            new DayModifierInfo { kind = DayModifierKind.PaydayChaos, id = "payday_chaos", titleAr = "أول الشهر — أزمة فكة!", subtitleAr = "الكل معاه ميتينات! لمّ الجنيهات الفكة من الشارع!", accent = UIKit.Green },
        };

        public static DayModifierInfo Roll()
        {
            int idx = UnityEngine.Random.Range(0, All.Length);
            return All[idx];
        }
    }

    /// <summary>Glowing arcade 1 EGP Fakka coin pickup (spawned in Payday Chaos or scattered in alleys).</summary>
    public class FakkaCoinPickup : MonoBehaviour
    {
        public int value = 1;
        float _baseY;
        bool _taken;

        void Start() { _baseY = transform.position.y; }

        void Update()
        {
            if (_taken) return;
            transform.Rotate(Vector3.up, 150f * Time.deltaTime, Space.World);
            var pos = transform.position;
            pos.y = _baseY + Mathf.Sin(Time.time * 4f + pos.x) * 0.14f;
            transform.position = pos;

            var p = PlayerController.Instance;
            if (p != null && Vector3.Distance(p.transform.position + Vector3.up * 0.8f, transform.position) < 1.35f)
            {
                _taken = true;
                MoneyManager.Add(value, "street_coin");
                MoneyManager.AddScore(100, "فكة! +1 جنيه");
                AudioManager.Play("coin", 0.9f, 1.25f);
                GameInput.Rumble(0.15f, 0.3f, 0.08f);
                GameEvents.Raise("coin_pickup");
                Destroy(gameObject);
            }
        }
    }
}
