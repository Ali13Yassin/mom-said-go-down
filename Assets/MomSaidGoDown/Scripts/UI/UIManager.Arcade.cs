using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Scott Pilgrim-style Arcade UI layer:
    /// - Bold comic pop-ups («طاخ!», «فكة! +200», «لبان! -200», «وضع الطوارئ!! ×2»)
    /// - GTA-style non-intrusive Mama WhatsApp HUD toasts (bottom-left, icon + 2-4 Ammiya words)
    /// - Mama's Patience Meter (Yellow -> Orange -> Red Emergency Border)
    /// - Animated «تفتيش ماما» (Mama's Bag Inspection) S+..F tally screen
    /// </summary>
    public partial class UIManager
    {
        RectTransform _mamaToastRoot, _comicRoot, _patienceRoot;
        Image _patienceFill, _emergencyBorder;
        RtlText _patienceLabel, _scoreChip, _fakkaBadge;

        void BuildArcadeHud()
        {
            // Glowing red border for Red Emergency Mode (وضع الطوارئ)
            _emergencyBorder = UIKit.Bordered(_hud, "EmergencyBorder", new Color(0, 0, 0, 0), new Color(0.95f, 0.15f, 0.15f, 0.75f), 14f);
            UIKit.Stretch(_emergencyBorder.rectTransform);
            _emergencyBorder.raycastTarget = false;
            var fill = _emergencyBorder.transform.Find("Fill");
            if (fill != null) fill.gameObject.SetActive(false);
            _emergencyBorder.gameObject.SetActive(false);

            // Mama's Patience Meter (top-left, under Timer)
            _patienceRoot = UIKit.Rect(_hud, "PatienceMeter");
            UIKit.Place(_patienceRoot, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -166), new Vector2(340, 44));
            var pBg = UIKit.Bordered(_patienceRoot, "BG", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Stretch(pBg.rectTransform);
            var barHolder = UIKit.Rect(_patienceRoot, "Bar");
            UIKit.Stretch(barHolder, 5, 5, 5, 5);
            _patienceFill = UIKit.Panel(barHolder, "Fill", UIKit.Green);
            _patienceFill.rectTransform.anchorMin = Vector2.zero;
            _patienceFill.rectTransform.anchorMax = new Vector2(0.05f, 1f);
            _patienceFill.rectTransform.offsetMin = Vector2.zero;
            _patienceFill.rectTransform.offsetMax = Vector2.zero;
            _patienceLabel = UIKit.Label(_patienceRoot, "صبر ماما", 20, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)_patienceLabel.transform);

            // Score + Chaos Multiplier chip (top-left under Patience)
            Chip(_hud, "ArcadeScore", new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -220), new Vector2(340, 50), UIKit.DeepTeal, out _scoreChip, 24);

            // Fakka / Unbroken 200 EGP badge (top-left next to Money)
            Chip(_hud, "FakkaBadge", new Vector2(0, 1), new Vector2(0, 1), new Vector2(336, -18), new Vector2(210, 64), UIKit.Gold, out _fakkaBadge, 24);
            _fakkaBadge.Text.color = UIKit.Dark;

            // GTA-style Mama HUD toast container (bottom-left above bag)
            _mamaToastRoot = UIKit.Rect(_root, "MamaToasts");
            UIKit.Place(_mamaToastRoot, new Vector2(0, 0), new Vector2(0, 0), new Vector2(24, 132), new Vector2(520, 320));
            var mv = _mamaToastRoot.gameObject.AddComponent<VerticalLayoutGroup>();
            mv.spacing = 10; mv.childAlignment = TextAnchor.LowerLeft; mv.childControlHeight = true; mv.childControlWidth = true; mv.childForceExpandHeight = false;

            // Comic SFX pop-up layer
            _comicRoot = UIKit.Stretch(UIKit.Rect(_topRoot, "ComicPops"));
        }

        void UpdateArcadeHud()
        {
            if (!InGameplay || GameManager.Instance == null) return;
            var run = GameManager.Instance.Run;
            var tm = TimerManager.Instance;

            if (_fakkaBadge != null)
            {
                var bgFill = _fakkaBadge.transform.parent.Find("Fill")?.GetComponent<Image>();
                if (run.hasUnbroken200)
                {
                    _fakkaBadge.Set("200 مش مفكوكة!");
                    if (bgFill != null) bgFill.color = UIKit.Gold;
                    _fakkaBadge.Text.color = UIKit.Dark;
                }
                else if (run.chicletsCount > 0)
                {
                    _fakkaBadge.Set("لبان ×" + run.chicletsCount + " (-" + (run.chicletsCount * 200) + ")");
                    if (bgFill != null) bgFill.color = UIKit.Red;
                    _fakkaBadge.Text.color = Color.white;
                }
                else
                {
                    _fakkaBadge.Set(run.hasFakkaCard ? "كارت الفكة!" : "معاك فكة");
                    if (bgFill != null) bgFill.color = UIKit.Green;
                    _fakkaBadge.Text.color = Color.white;
                }
            }

            if (_scoreChip != null)
            {
                string mult = run.chaosMultiplier > 1.05f ? $"  (×{run.chaosMultiplier:0.#} فوضى!)" : "";
                _scoreChip.Set("السكور: " + run.bonusScore + mult);
            }

            if (tm != null && _patienceFill != null)
            {
                float p = Mathf.Clamp01(tm.Patience01);
                _patienceFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.04f, p), 1f);
                Color barCol =
                    tm.FrozenSeconds > 0f ? UIKit.Teal :
                    tm.Stage == PatienceStage.Red ? Color.Lerp(UIKit.Red, UIKit.Gold, Mathf.PingPong(Time.time * 6f, 1f)) :
                    tm.Stage == PatienceStage.Orange ? Pal.H("#F57C00") :
                    tm.Stage == PatienceStage.Yellow ? UIKit.Gold : UIKit.Green;
                _patienceFill.color = barCol;

                string stageText =
                    tm.FrozenSeconds > 0f ? "عم عبده مغطّي عليك" :
                    tm.Stage == PatienceStage.Red ? "وضع الطوارئ!! ×2" :
                    tm.Stage == PatienceStage.Orange ? "ميدو بيجري وراك!" :
                    tm.Stage == PatienceStage.Yellow ? "ماما بتسخن..." : "ماما رايقة";
                _patienceLabel.Set(stageText);

                if (_emergencyBorder != null)
                {
                    bool red = tm.Stage == PatienceStage.Red;
                    _emergencyBorder.gameObject.SetActive(red);
                    if (red)
                    {
                        float a = 0.45f + 0.35f * Mathf.Sin(Time.time * 8f);
                        _emergencyBorder.color = new Color(1f, 0.15f, 0.25f, a);
                    }
                }
            }
        }

        // ------------------------------------------------------------- Day Modifier Comic Splash
        public static void ShowModifierSplash(DayModifierInfo mod)
        {
            if (Instance == null || Instance._comicRoot == null || mod == null) return;
            Instance.StartCoroutine(Instance.ModifierSplashRoutine(mod));
        }

        IEnumerator ModifierSplashRoutine(DayModifierInfo mod)
        {
            var band = UIKit.Bordered(_comicRoot, "ModifierSplash", mod.accent, UIKit.Dark, 6f);
            UIKit.Place(band.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1180, 170));
            band.rectTransform.localRotation = Quaternion.Euler(0, 0, -2.5f);
            band.raycastTarget = false;
            var fg = (mod.accent == UIKit.Gold || mod.accent == UIKit.Cream) ? UIKit.Dark : Color.white;
            var tag = UIKit.Label(band.transform, "مود النهارده", 22, fg, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)tag.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(900, 32));
            var t1 = UIKit.Label(band.transform, mod.titleAr, 54, fg, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)t1.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(1100, 70));
            var t2 = UIKit.Label(band.transform, mod.subtitleAr, 26, fg, TextAnchor.LowerCenter, false, true);
            UIKit.Place((RectTransform)t2.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12), new Vector2(1100, 40));

            var cg = band.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            AudioManager.Play("whoosh", 0.8f);
            GameInput.Rumble(0.25f, 0.4f, 0.15f);

            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                band.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, t / 0.22f);
                yield return null;
            }
            band.rectTransform.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(2.8f);
            for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
            {
                cg.alpha = 1f - t / 0.4f;
                yield return null;
            }
            if (band != null) Destroy(band.gameObject);
        }

        // ------------------------------------------------------------- Wallet Scenario Comic Splash
        public static void ShowWalletSplash(WalletScenarioInfo wallet)
        {
            if (Instance == null || Instance._comicRoot == null || wallet == null) return;
            Instance.StartCoroutine(Instance.WalletSplashRoutine(wallet));
        }

        IEnumerator WalletSplashRoutine(WalletScenarioInfo wallet)
        {
            var band = UIKit.Bordered(_comicRoot, "WalletSplash", wallet.accent, UIKit.Dark, 6f);
            UIKit.Place(band.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1140, 156));
            band.rectTransform.localRotation = Quaternion.Euler(0, 0, 2.0f);
            band.raycastTarget = false;
            var fg = (wallet.accent == UIKit.Gold || wallet.accent == UIKit.Cream) ? UIKit.Dark : Color.white;
            var tag = UIKit.Label(band.transform, "المحفظة النهارده", 22, fg, TextAnchor.UpperCenter, true, true);
            UIKit.Place((RectTransform)tag.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(900, 30));
            var t1 = UIKit.Label(band.transform, wallet.titleAr, 48, fg, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)t1.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(1060, 62));
            var t2 = UIKit.Label(band.transform, wallet.subtitleAr, 24, fg, TextAnchor.LowerCenter, false, true);
            UIKit.Place((RectTransform)t2.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(1060, 38));

            var cg = band.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            AudioManager.Play("coin", 0.75f, 1.1f);

            for (float t = 0f; t < 0.2f; t += Time.unscaledDeltaTime)
            {
                band.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.45f, 1f, t / 0.2f);
                yield return null;
            }
            band.rectTransform.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(2.5f);
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                cg.alpha = 1f - t / 0.35f;
                yield return null;
            }
            if (band != null) Destroy(band.gameObject);
        }

        // ------------------------------------------------------------- Scott Pilgrim Comic Pop-Ups
        public static void ComicPop(string text, Color color)
        {
            if (Instance == null || Instance._comicRoot == null) return;
            Instance.StartCoroutine(Instance.ComicPopRoutine(text, color));
        }

        IEnumerator ComicPopRoutine(string text, Color color)
        {
            var box = UIKit.Bordered(_comicRoot, "ComicPop", color, UIKit.Dark, 5f);
            float rx = Random.Range(-220f, 220f);
            float ry = Random.Range(60f, 220f);
            float rot = Random.Range(-10f, 10f);
            UIKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(rx, ry), new Vector2(460, 86));
            box.rectTransform.localRotation = Quaternion.Euler(0, 0, rot);
            box.raycastTarget = false;
            var fg = (color == UIKit.Gold || color == UIKit.Cream) ? UIKit.Dark : Color.white;
            var lbl = UIKit.Label(box.transform, text, 42, fg, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)lbl.transform, 10, 4, 10, 4);
            var cg = box.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;

            Vector2 start = box.rectTransform.anchoredPosition;
            for (float t = 0f; t < 1.15f; t += Time.unscaledDeltaTime)
            {
                float k = t / 1.15f;
                float scale = k < 0.14f ? Mathf.Lerp(1.8f, 1.0f, k / 0.14f) : 1f + k * 0.08f;
                box.rectTransform.localScale = Vector3.one * scale;
                box.rectTransform.anchoredPosition = start + Vector2.up * (k * 65f);
                cg.alpha = k < 0.65f ? 1f : 1f - (k - 0.65f) / 0.35f;
                yield return null;
            }
            Destroy(box.gameObject);
        }

        // ------------------------------------------------------------- GTA-Style Mama HUD Toasts
        public static void MamaToast(string text, string productId = null)
        {
            if (Instance == null || Instance._mamaToastRoot == null) return;
            Instance.StartCoroutine(Instance.MamaToastRoutine(text, productId));
        }

        IEnumerator MamaToastRoutine(string text, string productId)
        {
            if (_mamaToastRoot.childCount >= 3) Destroy(_mamaToastRoot.GetChild(0).gameObject);

            var card = UIKit.Bordered(_mamaToastRoot, "MamaToast", Pal.H("#123C38"), UIKit.Gold, 4f);
            UIKit.Size(card, 84, 500);
            card.raycastTarget = false;
            var cg = card.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;

            // Mama avatar badge on the right (RTL)
            var av = UIKit.Panel(card.transform, "Avatar", UIKit.Red);
            av.sprite = UIKit.Circle; av.type = Image.Type.Simple;
            UIKit.Place(av.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(60, 60));
            var avL = UIKit.Label(av.transform, "م", 32, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)avL.transform);

            // Optional product icon (uses items_sheet.png when present, or comic fallback badge!)
            if (!string.IsNullOrEmpty(productId))
            {
                var sw = UIKit.Rect(card.transform, "ItemIcon");
                UIKit.Place(sw, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(56, 56));
                ItemIconAtlas.PopulateItemVisual(sw, productId, 0f);
            }

            var header = UIKit.Label(card.transform, "ماما (واتساب)", 18, UIKit.Gold, TextAnchor.UpperRight);
            UIKit.Place((RectTransform)header.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-84, -8), new Vector2(330, 26));

            var body = UIKit.Label(card.transform, text, 26, UIKit.Cream, TextAnchor.MiddleRight, true, true);
            UIKit.Place((RectTransform)body.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-84, 10), new Vector2(330, 44));

            AudioManager.Play("notify", 0.7f);
            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime) { cg.alpha = t / 0.22f; yield return null; }
            cg.alpha = 1f;
            yield return new WaitForSecondsRealtime(4.2f);
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime) { cg.alpha = 1f - t / 0.35f; yield return null; }
            if (card != null) Destroy(card.gameObject);
        }

        // ------------------------------------------------------------- Animated «تفتيش ماما» (Bag Inspection)
        public void ShowBagInspection(Evaluation ev, List<string> newAchievements)
        {
            ShowDialogue(false);
            HidePhone();
            StartCoroutine(BagInspectionRoutine(ev, newAchievements));
        }

        IEnumerator BagInspectionRoutine(Evaluation ev, List<string> newAchievements)
        {
            Color rankCol =
                ev.rank == ArcadeRank.SPlus ? UIKit.Gold :
                ev.rank == ArcadeRank.A ? UIKit.Green :
                ev.rank == ArcadeRank.B ? UIKit.Teal :
                ev.rank == ArcadeRank.C ? Pal.H("#F57C00") : UIKit.Red;

            Modal("final", "تفتيش ماما!", new Vector2(1360, 920), UIKit.Red, out var body);

            var bagArea = UIKit.Rect(body, "BagItems");
            UIKit.Place(bagArea, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10), new Vector2(820, 480));
            UIKit.VList(bagArea.gameObject, 8, 6, TextAnchor.UpperRight);

            // Rank stamp on the left (pops in after tally)
            var stamp = UIKit.Bordered(body, "RankStamp", rankCol, UIKit.Dark, 8f);
            stamp.sprite = UIKit.Circle; stamp.type = Image.Type.Simple;
            var stampFill = stamp.transform.Find("Fill").GetComponent<Image>();
            stampFill.sprite = UIKit.Circle; stampFill.type = Image.Type.Simple;
            UIKit.Place(stamp.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -30), new Vector2(360, 360));
            var stampTxt = UIKit.Label(stamp.transform, ScoreManager.RankCode(ev.rank), 132, ev.rank == ArcadeRank.SPlus ? UIKit.Dark : Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)stampTxt.transform);
            stamp.gameObject.SetActive(false);

            var titleLbl = UIKit.Label(body, "", 38, rankCol, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)titleLbl.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -405), new Vector2(430, 56));

            var ptsLbl = UIKit.Label(body, "", 32, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Place((RectTransform)ptsLbl.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -460), new Vector2(430, 48));

            void AddLine(string txt, Color c, string sfx)
            {
                var row = UIKit.Bordered(bagArea, "Line", UIKit.Sand, c, 3f);
                UIKit.Size(row, 48);
                var l = UIKit.Label(row.transform, txt, 26, c == UIKit.Red ? UIKit.Red : UIKit.Ink, TextAnchor.MiddleRight);
                UIKit.Stretch((RectTransform)l.transform, 14, 2, 14, 2);
                row.gameObject.AddComponent<UIPopIn>();
                AudioManager.Play(sfx, 0.8f);
            }

            // Pop items out of the bag one by one
            foreach (var id in ev.correct)
            {
                AddLine("[تمام!] " + ContentDatabase.NameOf(id) + "  (+1000)", UIKit.Green, "pickup");
                yield return new WaitForSecondsRealtime(0.22f);
            }
            foreach (var id in ev.missing)
            {
                AddLine("[ناقص!] فين " + ContentDatabase.NameOf(id) + "؟!", UIKit.Red, "error");
                yield return new WaitForSecondsRealtime(0.22f);
            }
            foreach (var id in ev.wrong)
            {
                AddLine("[غلط!] " + ContentDatabase.NameOf(id) + " (-250)", UIKit.Red, "error");
                yield return new WaitForSecondsRealtime(0.22f);
            }
            if (ev.chicletsCount > 0)
            {
                AddLine("[لبان شيكليتس ×" + ev.chicletsCount + "]  (-" + ev.chicletsPenalty + " PTS!)", UIKit.Red, "fail");
                yield return new WaitForSecondsRealtime(0.25f);
            }
            else
            {
                AddLine("الباقي: " + ev.actualChange + " جنيه بالجنيه! (+1000)", UIKit.Gold, "coin");
                yield return new WaitForSecondsRealtime(0.25f);
            }
            AddLine("الوقت: " + TimerManager.Format(GameManager.Instance.Run.totalTime) + "  |  مهام جانبية: " + GameManager.Instance.Run.sideQuestsDone, UIKit.DeepTeal, "ding");
            yield return new WaitForSecondsRealtime(0.3f);

            // Slam the S+..F Rank Stamp!
            stamp.gameObject.SetActive(true);
            titleLbl.Set(ScoreManager.RankTitleAr(ev.rank));
            ptsLbl.Set("إجمالي النقط: " + ev.arcadePoints + " PTS");
            AudioManager.Play(ev.rank <= ArcadeRank.B ? "success" : "fail");
            GameInput.Rumble(0.5f, 0.8f, 0.25f);
            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                float s = Mathf.Lerp(2.4f, 1f, t / 0.22f);
                stamp.rectTransform.localScale = Vector3.one * s;
                yield return null;
            }
            stamp.rectTransform.localScale = Vector3.one;

            var mom = UIKit.Label(body, "ماما: «" + ScoreManager.RankVerdictAr(ev.rank) + "»", 30, UIKit.Red, TextAnchor.MiddleCenter, true);
            UIKit.Place((RectTransform)mom.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 130), new Vector2(1260, 96));

            if (newAchievements != null && newAchievements.Count > 0)
            {
                var ach = UIKit.Label(body, "إنجازات جديدة: " + string.Join("، ", newAchievements.Select(id => Achievements.Get(id)?.titleAr ?? id)), 24, UIKit.DeepTeal, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)ach.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 92), new Vector2(1200, 38));
            }

            var again = UIKit.Btn(body, "العب تاني! (انزل من الأول)", UIKit.Green, Color.white, 32, () => { CloseModalObject("final"); GameManager.Instance.NewGame(); }, "PlayAgain");
            UIKit.Place((RectTransform)again.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 8), new Vector2(460, 78));
            var menu = UIKit.Btn(body, "القائمة الرئيسية", UIKit.Red, Color.white, 30, () => { CloseModalObject("final"); GameManager.Instance.GoToMenu(); }, "Menu");
            UIKit.Place((RectTransform)menu.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 8), new Vector2(360, 78));
            UIKit.SelectFirst(body);
        }
    }
}
