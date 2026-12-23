using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public partial class UIManager
    {
        // ------------------------------------------------------------- main menu
        RectTransform _menuPanel;

        public void ShowMainMenu()
        {
            InGameplay = false;
            _hud.gameObject.SetActive(false);
            UIKit.Clear(_menuRoot);
            _menuPanel = UIKit.Stretch(UIKit.Rect(_menuRoot, "MainMenu"));
            // left vignette gradient for readability
            var side = UIKit.Panel(_menuPanel, "Side", new Color(0.06f, 0.2f, 0.22f, 0.82f), false);
            UIKit.Place(side.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(760, 1080));
            var pat = UIKit.Panel(side.transform, "Pattern", new Color(1f, 0.8f, 0.4f, 0.1f), false);
            pat.sprite = UIKit.Pattern; pat.type = Image.Type.Tiled; UIKit.Stretch(pat.rectTransform);
            var edge = UIKit.Panel(side.transform, "Edge", UIKit.Gold, false);
            UIKit.Place(edge.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(8, 1080));

            var logoBg = UIKit.Bordered(_menuPanel, "Logo", UIKit.Red, UIKit.Gold, 6f);
            UIKit.Place(logoBg.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-60, -50), new Vector2(660, 230));
            logoBg.rectTransform.localRotation = Quaternion.Euler(0, 0, -2f);
            var t1 = UIKit.Label(logoBg.transform, "هات عيش وتعالى بسرعة!", 68, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)t1.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(640, 110));
            var t2 = UIKit.Label(logoBg.transform, "GRAB BREAD & COME RIGHT BACK!", 32, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)t2.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(640, 56));
            var tag = UIKit.Label(_menuPanel, "شارع المحطة — ٢٠٠ جنيه مش مفكوكة!", 28, UIKit.Sand, TextAnchor.MiddleCenter, false, true);
            UIKit.Place((RectTransform)tag.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-60, -300), new Vector2(660, 44));

            var col = UIKit.Rect(_menuPanel, "Buttons");
            UIKit.Place(col, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-160, -150), new Vector2(440, 620));
            UIKit.VList(col.gameObject, 14, 0, TextAnchor.UpperCenter);
            var d = SaveManager.Data;
            UIKit.Size(UIKit.Btn(col, "انزل الشارع! (العب)", UIKit.Green, Color.white, 36, () => GameManager.Instance.NewGame(), "Play"), 88);
            UIKit.Size(UIKit.Btn(col, "الإنجازات", UIKit.Teal, Color.white, 30, ShowAchievements, "Achievements"), 72);
            UIKit.Size(UIKit.Btn(col, "الإعدادات", UIKit.Teal, Color.white, 30, () => OpenSettings(), "Settings"), 72);
            UIKit.Size(UIKit.Btn(col, "خروج", UIKit.Red, Color.white, 30, Quit, "Exit"), 72);

            string best = d.bestScore >= 0 ? "أحسن سكور: " + d.bestScore + "  (" + d.bestEnding + ")" : "لسه منزلتش الشارع ولا مرة";
            var foot = UIKit.Label(_menuPanel, best + "   |   الإنجازات: " + d.achievements.Count + "/" + Achievements.All.Count, 24, UIKit.Cream, TextAnchor.MiddleCenter, false, true);
            UIKit.Place((RectTransform)foot.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-60, 30), new Vector2(640, 40));
            AudioManager.Music("music_menu");
            AudioManager.Ambience("amb_street");
            UIKit.SelectFirst(col);
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        RectTransform MenuScreen(string name, string title)
        {
            UIKit.Clear(_menuRoot);
            var root = UIKit.Stretch(UIKit.Rect(_menuRoot, name));
            var bg = UIKit.Panel(root, "BG", new Color(0.05f, 0.22f, 0.24f, 0.92f), false);
            UIKit.Stretch(bg.rectTransform);
            var pat = UIKit.Panel(root, "Pattern", new Color(1f, 0.8f, 0.4f, 0.08f), false);
            pat.sprite = UIKit.Pattern; pat.type = Image.Type.Tiled; UIKit.Stretch(pat.rectTransform);
            var head = UIKit.Label(root, title, 64, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)head.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(1400, 90));
            var back = UIKit.Btn(root, "رجوع", UIKit.Red, Color.white, 30, ShowMainMenu, "Back");
            UIKit.Place((RectTransform)back.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(280, 72));
            return root;
        }

        public void ShowLevelSelect()
        {
            var root = MenuScreen("LevelSelect", "اختار المرحلة");
            var row = UIKit.Rect(root, "Cards");
            UIKit.Place(row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(1760, 560));
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 24; h.childControlWidth = true; h.childControlHeight = true; h.childForceExpandWidth = true; h.childForceExpandHeight = true;
            h.reverseArrangement = true; // RTL: level 1 on the right
            int unlocked = SaveManager.Data.unlockedLevel;
            Color[] colors = { UIKit.Red, UIKit.Teal, UIKit.Gold, UIKit.Green, UIKit.Brown };
            foreach (var cfg in ContentDatabase.Levels)
            {
                bool open = cfg.index <= unlocked;
                var card = UIKit.Bordered(row, "Card" + cfg.index, open ? UIKit.Cream : new Color(0.55f, 0.55f, 0.55f), UIKit.Dark, 5f);
                var num = UIKit.Panel(card.transform, "Num", colors[(cfg.index - 1) % colors.Length]);
                num.sprite = UIKit.Circle; num.type = Image.Type.Simple;
                UIKit.Place(num.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(130, 130));
                var nl = UIKit.Label(num.transform, cfg.index.ToString(), 72, Color.white, TextAnchor.MiddleCenter, true, true);
                UIKit.Stretch((RectTransform)nl.transform);
                var tt = UIKit.Label(card.transform, cfg.titleAr, 34, UIKit.Ink, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)tt.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -180), new Vector2(320, 90));
                var te = UIKit.Label(card.transform, cfg.titleEn, 22, UIKit.Brown, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)te.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -260), new Vector2(320, 40));
                var intro = UIKit.Label(card.transform, cfg.introAr, 22, UIKit.Ink, TextAnchor.UpperCenter, false);
                UIKit.Place((RectTransform)intro.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -305), new Vector2(300, 110));
                int idx = cfg.index;
                var b = UIKit.Btn(card.transform, open ? "العب" : "مقفولة", open ? UIKit.Green : Color.gray, Color.white, 30, open ? (System.Action)(() => GameManager.Instance.PlayLevelFromSelect(idx)) : null, "Play" + idx);
                UIKit.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(240, 70));
                b.interactable = open;
            }
        }

        public void ShowAchievements()
        {
            var root = MenuScreen("Achievements", "الإنجازات");
            var grid = UIKit.Rect(root, "Grid");
            UIKit.Place(grid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(1500, 720));
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(730, 128); g.spacing = new Vector2(20, 16); g.startCorner = GridLayoutGroup.Corner.UpperRight;
            g.childAlignment = TextAnchor.UpperCenter;
            foreach (var a in Achievements.All)
            {
                bool got = SaveManager.Data.achievements.Contains(a.id);
                var c = UIKit.Bordered(grid, a.id, got ? UIKit.Cream : new Color(0.4f, 0.4f, 0.4f, 0.9f), got ? UIKit.Gold : UIKit.Dark, 4f);
                var medal = UIKit.Panel(c.transform, "Medal", got ? UIKit.Gold : Color.gray);
                medal.sprite = UIKit.Circle; medal.type = Image.Type.Simple;
                UIKit.Place(medal.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(90, 90));
                var ml = UIKit.Label(medal.transform, got ? "تم" : "؟", 48, Color.white, TextAnchor.MiddleCenter);
                UIKit.Stretch((RectTransform)ml.transform);
                var t = UIKit.Label(c.transform, a.titleAr, 32, got ? UIKit.Ink : Color.white, TextAnchor.MiddleRight);
                UIKit.Place((RectTransform)t.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-124, -12), new Vector2(580, 48));
                var dsc = UIKit.Label(c.transform, a.descAr, 22, got ? UIKit.Brown : new Color(1, 1, 1, 0.8f), TextAnchor.MiddleRight, false);
                UIKit.Place((RectTransform)dsc.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-124, 14), new Vector2(580, 50));
            }
        }

        // ------------------------------------------------------------- settings
        public void OpenSettings()
        {
            if (_modals.Contains("settings")) return;
            var s = SaveManager.Settings;
            Modal("settings", "الإعدادات", new Vector2(1000, 1040), UIKit.DeepTeal, out var body);
            var list = UIKit.Rect(body, "List");
            UIKit.Stretch(list, 0, 110, 0, 0);
            UIKit.VList(list.gameObject, 8, 6, TextAnchor.UpperCenter);

            void Row(string label, Component control)
            {
                var r = UIKit.Rect(list, "Row");
                UIKit.Size(r, 62);
                var l = UIKit.Label(r, label, 30, UIKit.Ink, TextAnchor.MiddleRight);
                UIKit.Place((RectTransform)l.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(400, 58));
                control.transform.SetParent(r, false);
                UIKit.Place((RectTransform)control.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(20, 0), new Vector2(480, 54));
            }
            Row("الصوت العام", UIKit.MakeSlider(_modalRoot, s.master, v => { s.master = v; GameManager.ApplySettings(); }));
            Row("الموسيقى", UIKit.MakeSlider(_modalRoot, s.music, v => { s.music = v; AudioManager.RefreshVolumes(); }));
            Row("المؤثرات الصوتية", UIKit.MakeSlider(_modalRoot, s.sfx, v => { s.sfx = v; AudioManager.RefreshVolumes(); }));
            Row("حساسية الماوس", UIKit.MakeSlider(_modalRoot, Mathf.InverseLerp(0.2f, 3f, s.sensitivity), v => s.sensitivity = Mathf.Lerp(0.2f, 3f, v)));
            Row("اعكس الماوس (فوق/تحت)", UIKit.MakeToggle(_modalRoot, s.invertY, v => s.invertY = v));
            Row("شاشة كاملة", UIKit.MakeToggle(_modalRoot, s.fullscreen, v => { s.fullscreen = v; GameManager.ApplySettings(); }));
            int q = s.quality >= 0 ? s.quality : QualitySettings.GetQualityLevel();
            Button qb = null;
            qb = UIKit.Btn(_modalRoot, "الجودة: " + QualitySettings.names[Mathf.Clamp(q, 0, QualitySettings.names.Length - 1)], UIKit.Teal, Color.white, 26, () =>
            {
                s.quality = (QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length;
                GameManager.ApplySettings();
                UIKit.SetBtnText(qb, "الجودة: " + QualitySettings.names[s.quality]);
            });
            Row("جودة الرسومات", qb);
            Button reset = null;
            reset = UIKit.Btn(_modalRoot, "امسح التقدم", UIKit.Red, Color.white, 26, () =>
            {
                if (reset.name != "confirm") { reset.name = "confirm"; UIKit.SetBtnText(reset, "متأكد؟ دوس تاني"); return; }
                SaveManager.ResetProgress();
                UIKit.SetBtnText(reset, "اتمسح!");
                Toast("اتمسح التقدم كله.", UIKit.Red);
            });
            Row("التقدم المحفوظ", reset);
            Button db = null;
            db = UIKit.Btn(_modalRoot, "الصعوبة: " + Difficulty.NameAr, UIKit.Brown, UIKit.Gold, 26, () => { Difficulty.Cycle(); UIKit.SetBtnText(db, "الصعوبة: " + Difficulty.NameAr); });
            Row("الصعوبة (من المرحلة الجاية)", db);
            Row("الخريطة الصغيرة", UIKit.MakeToggle(_modalRoot, s.minimap, v => s.minimap = v));
            Row("اهتزاز الدراع (Rumble)", UIKit.MakeToggle(_modalRoot, s.rumble, v => s.rumble = v));

            var close = UIKit.Btn(body, "حفظ ورجوع", UIKit.Green, Color.white, 30, CloseSettings);
            UIKit.Place((RectTransform)close.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(320, 72));
            UIKit.SelectFirst(body);
        }

        public void CloseSettings()
        {
            SaveManager.SaveSettings();
            CloseModalObject("settings");
            if (!InGameplay && LevelManager.Instance == null) ShowMainMenu();
        }

        // ------------------------------------------------------------- pause
        public void OpenPause()
        {
            GameManager.Instance.SetPaused(true);
            Modal("pause", "استراحة", new Vector2(640, 720), UIKit.DeepTeal, out var body);
            UIKit.VList(body.gameObject, 14, 10, TextAnchor.UpperCenter);
            UIKit.Size(UIKit.Btn(body, "كمّل", UIKit.Green, Color.white, 32, ClosePause, "Resume"), 78);
            UIKit.Size(UIKit.Btn(body, "الإعدادات", UIKit.Teal, Color.white, 30, () => OpenSettings(), "Settings"), 72);
            UIKit.Size(UIKit.Btn(body, "إعادة المرحلة", UIKit.Gold, UIKit.Dark, 30, () => { ClosePause(); GameManager.Instance.RestartLevel(); }, "Restart"), 72);
            UIKit.Size(UIKit.Btn(body, "Debug: المهام", Pal.H("#6A1B9A"), Color.white, 28, OpenDebugQuests, "DebugQuests"), 66);
            UIKit.Size(UIKit.Btn(body, "القائمة الرئيسية", UIKit.Red, Color.white, 30, () => { ClosePause(); GameManager.Instance.GoToMenu(); }, "Menu"), 72);
            var tip = UIKit.Label(body, "ماما مستنية... متطولش!", 24, UIKit.Brown, TextAnchor.MiddleCenter, false);
            UIKit.Size(tip, 44);
            UIKit.SelectFirst(body);
        }

        public void ClosePause()
        {
            CloseModalObject("debug_quests");
            CloseModalObject("pause");
            GameManager.Instance.SetPaused(false);
        }

        // ------------------------------------------------------------- debug quest launcher
        public void OpenDebugQuests()
        {
            Modal("debug_quests", "Debug — تشغيل المهام والميني جيمز", new Vector2(1140, 820), Pal.H("#6A1B9A"), out var body);
            var sub = UIKit.Label(body, "اختر مهمة أو ميني جيم لتشغيلها فوراً (للتطوير فقط)", 24, UIKit.Brown, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)sub.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(1040, 38));

            var grid = UIKit.Rect(body, "DebugQuestGrid");
            UIKit.Place(grid, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(1040, 560));
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(334, 58);
            gl.spacing = new Vector2(16, 10);
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gl.constraintCount = 3;
            gl.childAlignment = TextAnchor.UpperCenter;

            void Add(string label, Color color, System.Action onClick, string name)
            {
                UIKit.Btn(grid, label, color, Color.white, 21, () => LaunchDebugQuest(onClick), name);
            }

            Add("حودة السايس — راوند ١ (2D Fight)", Pal.H("#AD1457"),
                () => HoudaFightMiniGame.Launch(() => Toast("فزت على حودة السايس!", UIKit.Green)),
                "DbgHouda");

            Add("مشوار إسكندرية في ٦٠ ثانية (3D Runner)", Pal.H("#00838F"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugLaunchAlexandria();
                    else Toast("مشوار إسكندرية متاح داخل شارع المحطة فقط.", UIKit.Red);
                },
                "DbgAlex");

            Add("فيديو كول على غفلة! (3D Hold-Steady)", Pal.H("#EF6C00"),
                () => MamaSkillChecks.TriggerVideoCall("نورس إسكندرية!"),
                "DbgVideoCall");

            Add("اكتم الدوشة! (3D Detroit QTE)", Pal.H("#2E7D32"),
                () => MamaSkillChecks.TriggerMuteNoise(),
                "DbgMuteNoise");

            Add("فكّ الـ ٢٠٠ جنيه في القهوة", Pal.H("#6D4C41"),
                () => GameEvents.Raise("interact:break_200_ahwa"),
                "DbgBreak200");

            Add("استدعاء ميدو (وضع البرتقالي)", Pal.H("#D84315"),
                () => GameEvents.Raise("patience:orange"),
                "DbgMido");

            Add("اختصار حبل الغسيل (Zipline)", Pal.H("#1565C0"),
                () => GameEvents.Raise("interact:use_zipline"),
                "DbgZipline");

            Add("السبت السريع (Balcony Basket)", Pal.H("#558B2F"),
                () => GameEvents.Raise("interact:use_balcony_basket"),
                "DbgBasket");

            Add("وضع الطوارئ (Mama Red ×2)", Pal.H("#C62828"),
                () => GameEvents.Raise("patience:red"),
                "DbgEmergency");

            Add("تفتيش ماما (شاشة النهاية S+..F)", Pal.H("#4527A0"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugFinishRun();
                    else Toast("تفتيش ماما متاح داخل شارع المحطة فقط.", UIKit.Red);
                },
                "DbgInspect");

            Add("ميني جيم تعبئة الشنطة (Bag Pack)", Pal.H("#00695C"),
                () =>
                {
                    var shop = FindFirstObjectByType<ShopCounter>();
                    if (shop != null) BagPackMiniGame.Launch(shop);
                    else Toast("لا يوجد محل في المشهد.", UIKit.Red);
                },
                "DbgBagPack");

            Add("تغيير سيناريو المحفظة (Wallet)", Pal.H("#F57F17"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugCycleWallet();
                    else Toast("متاح داخل شارع المحطة فقط.", UIKit.Red);
                },
                "DbgWallet");

            Add("Q11: حرب اللبان (الحاج مرزوق)", Pal.H("#C62828"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartChicletsDuel();
                },
                "DbgChicletsDuel");

            Add("Q3: طابور الفرن والعيش الطاير", Pal.H("#D84315"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartBakeryQuest();
                },
                "DbgBakery");

            Add("Q7: عصابة عنتر (Deadeye)", Pal.H("#EF6C00"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartCatCartel();
                },
                "DbgCatCartel");

            Add("Q2: دريفت التوك توك والمراية", Pal.H("#E91E63"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartTokTokDrift();
                },
                "DbgTokTok");

            Add("Q9: إعصار المكوجي والميكروباص", Pal.H("#00695C"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartMakwagiIron();
                },
                "DbgMakwagi");

            Add("Q10: شوطة الكشري السريعة", Pal.H("#E65100"),
                () =>
                {
                    var sd = FindFirstObjectByType<SandboxDirector>();
                    if (sd != null) sd.DebugStartKosharySymphony();
                },
                "DbgKoshary");

            var back = UIKit.Btn(body, "رجوع", UIKit.Teal, Color.white, 30, CloseDebugQuests, "DebugBack");
            UIKit.Place((RectTransform)back.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12), new Vector2(300, 68));
            UIKit.SelectFirst(grid);
        }

        public void CloseDebugQuests()
        {
            CloseModalObject("debug_quests");
            var pauseGo = _modalRoot != null ? _modalRoot.Find("Modal_pause") : null;
            if (pauseGo != null) UIKit.SelectFirst(pauseGo);
        }

        void LaunchDebugQuest(System.Action action)
        {
            ClosePause();
            action?.Invoke();
        }

        // ------------------------------------------------------------- results
        public void ShowLevelComplete(LevelConfig cfg, float time)
        {
            var run = GameManager.Instance.Run;
            Modal("result", "خلصت المرحلة " + cfg.index + "!", new Vector2(1000, 760), UIKit.Green, out var body);
            var title = UIKit.Label(body, cfg.titleAr + "  -  " + cfg.titleEn, 36, UIKit.Ink, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(900, 56));
            var q = QuestManager.Instance;
            int opt = q != null ? q.Objectives.Count(o => o.def.optional && o.done) : 0;
            int optTotal = q != null ? q.Objectives.Count(o => o.def.optional) : 0;
            int listDone = ShoppingListManager.Entries.Count(e => ShoppingListManager.IsComplete(e));
            string stats =
                "الوقت: " + TimerManager.Format(time) + "\n" +
                "الفلوس اللي معاك: " + run.money + " جنيه\n" +
                "حاجات القائمة: " + listDone + "/" + ShoppingListManager.Entries.Count + "\n" +
                "مهام إضافية: " + opt + "/" + optTotal + "\n" +
                "مكالمات فايتة: " + run.missedCalls + "   |   أخطاء: " + run.mistakes;
            var st = UIKit.Label(body, stats, 32, UIKit.Ink, TextAnchor.UpperCenter, false);
            UIKit.Place((RectTransform)st.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(900, 330));
            var mom = UIKit.Label(body, "ماما (في التليفون): " + MomLevelLine(cfg.index), 26, UIKit.Red, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)mom.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(900, 80));
            var next = UIKit.Btn(body, "المرحلة الجاية", UIKit.Green, Color.white, 32, () => { CloseModalObject("result"); GameManager.Instance.LoadLevel(cfg.index + 1); }, "Next");
            UIKit.Place((RectTransform)next.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(340, 78));
            var menu = UIKit.Btn(body, "القائمة الرئيسية", UIKit.Red, Color.white, 28, () => { CloseModalObject("result"); GameManager.Instance.GoToMenu(); }, "Menu");
            UIKit.Place((RectTransform)menu.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(340, 78));
        }

        static string MomLevelLine(int level)
        {
            switch (level)
            {
                case 1: return "أخيراً نزلت! يلا على الفرن.";
                case 2: return "العيش معاك؟ طب روح السوبر ماركت بسرعة.";
                case 3: return "خلصت من السوبر ماركت؟ استنى... لسه في حاجات!";
                default: return "يلا اطلع بقى، أنا مستنياك!";
            }
        }

        public void ShowGameOver(string reason)
        {
            ShowDialogue(false);
            HidePhone();
            Modal("result", "خسرت!", new Vector2(960, 600), UIKit.Red, out var body);
            var r = UIKit.Label(body, reason, 34, UIKit.Ink, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)r.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(880, 220));
            var retry = UIKit.Btn(body, "حاول تاني", UIKit.Green, Color.white, 32, () => { CloseModalObject("result"); GameManager.Instance.RestartLevel(); }, "Retry");
            UIKit.Place((RectTransform)retry.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(320, 78));
            var menu = UIKit.Btn(body, "القائمة الرئيسية", UIKit.Red, Color.white, 28, () => { CloseModalObject("result"); GameManager.Instance.GoToMenu(); }, "Menu");
            UIKit.Place((RectTransform)menu.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(320, 78));
        }

        public void ShowFinal(Evaluation ev, List<string> newAchievements)
        {
            ShowDialogue(false);
            HidePhone();
            Color head = ev.ending == Ending.Perfect ? UIKit.Green : ev.ending == Ending.AlmostPerfect ? UIKit.Teal : ev.ending == Ending.Disaster ? UIKit.Brown : UIKit.Red;
            Modal("final", "النهاية: " + ScoreManager.EndingTitleAr(ev.ending), new Vector2(1300, 900), head, out var body);
            var en = UIKit.Label(body, ScoreManager.EndingTitleEn(ev.ending), 44, head, TextAnchor.MiddleCenter, true);
            UIKit.Place((RectTransform)en.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(1200, 56));

            var scoreBg = UIKit.Bordered(body, "Score", UIKit.Gold, UIKit.Dark, 5f);
            scoreBg.sprite = UIKit.Circle; scoreBg.type = Image.Type.Simple;
            var scoreFill = scoreBg.transform.Find("Fill").GetComponent<Image>();
            scoreFill.sprite = UIKit.Circle; scoreFill.type = Image.Type.Simple;
            UIKit.Place(scoreBg.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -70), new Vector2(260, 260));
            var sc = UIKit.Label(scoreBg.transform, ev.score + "/100", 64, UIKit.Dark, TextAnchor.MiddleCenter, true);
            UIKit.Stretch((RectTransform)sc.transform);

            string br =
                "الحاجات الصح: " + Mathf.RoundToInt(ev.itemsScore) + "/40\n" +
                "الفلوس والباقي: " + Mathf.RoundToInt(ev.moneyScore) + "/20\n" +
                "الوقت: " + Mathf.RoundToInt(ev.timeScore) + "/15\n" +
                "الأخطاء والمكالمات: " + Mathf.RoundToInt(ev.mistakesScore) + "/10\n" +
                "المهام الإضافية: " + Mathf.RoundToInt(ev.optionalScore) + "/15\n\n" +
                "الباقي المتوقع: " + ev.expectedChange + " جنيه  |  اللي رجعت بيه: " + ev.actualChange + " جنيه";
            if (ev.missing.Count > 0) br += "\nناقص: " + string.Join("، ", ev.missing.Select(ContentDatabase.NameOf));
            if (ev.partial.Count > 0) br += "\nمش كامل: " + string.Join("، ", ev.partial.Select(ContentDatabase.NameOf));
            if (ev.wrong.Count > 0) br += "\nغلط: " + string.Join("، ", ev.wrong.Select(ContentDatabase.NameOf));
            var bl = UIKit.Label(body, br, 27, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Place((RectTransform)bl.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-310, -70), new Vector2(900, 470));

            var mom = UIKit.Label(body, "ماما: " + ScoreManager.EndingLineAr(ev.ending) + "\n... طب ما تنزل تجيبلي حاجة تانية؟", 30, UIKit.Red, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)mom.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 170), new Vector2(1200, 110));
            if (newAchievements != null && newAchievements.Count > 0)
            {
                var ach = UIKit.Label(body, "إنجازات جديدة: " + string.Join("، ", newAchievements.Select(id => Achievements.Get(id)?.titleAr ?? id)), 24, UIKit.DeepTeal, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)ach.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(1200, 44));
            }
            var again = UIKit.Btn(body, "انزل تاني (العب من الأول)", UIKit.Green, Color.white, 30, () => { CloseModalObject("final"); GameManager.Instance.NewGame(); }, "PlayAgain");
            UIKit.Place((RectTransform)again.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(460, 80));
            var menu = UIKit.Btn(body, "القائمة الرئيسية", UIKit.Red, Color.white, 30, () => { CloseModalObject("final"); GameManager.Instance.GoToMenu(); }, "Menu");
            UIKit.Place((RectTransform)menu.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(380, 80));
        }
    }
}
