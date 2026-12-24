using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Builds and drives the whole UI from code: HUD, prompts, toasts, dialogue, phone, shop,
    /// inspection, checkout, inventory, pause, settings, menus, results and loading screen.
    /// Split across partial files by area.
    /// </summary>
    public partial class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        Canvas _canvas;
        RectTransform _root, _hud, _toastRoot, _modalRoot, _menuRoot, _topRoot, _bannerRoot, _objPanel, _listPanel;
        readonly HashSet<string> _modals = new HashSet<string>();
        public bool ModalOpen => _modals.Count > 0;
        public bool InGameplay { get; private set; }

        // HUD widgets
        RtlText _levelTitle, _objectives, _shopping, _money, _timer, _missed, _bag, _prompt, _extra, _controlsHint;
        string _lastPromptText;
        Image _timerBg, _promptBg, _extraBg, _missedBg;
        Image _fade;

        void Awake()
        {
            Instance = this;
            BuildCanvas();
            BuildHud();
            BuildArcadeHud();
            BuildHudExtras();
            BuildDialogue();
            BuildPhone();
            BuildLoading();
            GameEvents.MoneyChanged += RefreshHud;
            GameEvents.InventoryChanged += RefreshHud;
            GameEvents.ShoppingListChanged += RefreshHud;
            GameEvents.ObjectivesChanged += RefreshHud;
            GameInput.OnDeviceChanged += OnDeviceChanged;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnUnitySceneLoaded;
        }

        void OnDestroy()
        {
            GameEvents.MoneyChanged -= RefreshHud;
            GameEvents.InventoryChanged -= RefreshHud;
            GameEvents.ShoppingListChanged -= RefreshHud;
            GameEvents.ObjectivesChanged -= RefreshHud;
            GameInput.OnDeviceChanged -= OnDeviceChanged;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnUnitySceneLoaded;
        }

        void OnDeviceChanged(InputDeviceKind _) => RefreshDevicePrompts();
        void OnUnitySceneLoaded(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m) => OnSceneLoaded();

        void BuildCanvas()
        {
            var go = new GameObject("UI", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            _root = (RectTransform)go.transform;
            _hud = UIKit.Stretch(UIKit.Rect(_root, "HUD"));
            _menuRoot = UIKit.Stretch(UIKit.Rect(_root, "Menus"));
            _toastRoot = UIKit.Rect(_root, "Toasts");
            UIKit.Place(_toastRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -120), new Vector2(900, 400));
            var v = _toastRoot.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 8; v.childAlignment = TextAnchor.UpperCenter; v.childControlHeight = true; v.childControlWidth = false; v.childForceExpandHeight = false;
            _bannerRoot = UIKit.Stretch(UIKit.Rect(_root, "Banners"));
            _modalRoot = UIKit.Stretch(UIKit.Rect(_root, "Modals"));
            _topRoot = UIKit.Stretch(UIKit.Rect(_root, "Top"));
            _fade = UIKit.Panel(_topRoot, "Fade", new Color(0, 0, 0, 0), false);
            UIKit.Stretch(_fade.rectTransform);
            _fade.raycastTarget = false;
            _hud.gameObject.SetActive(false);
        }

        void OnSceneLoaded()
        {
            if (this == null || _modalRoot == null || _menuRoot == null) return;
            _modals.Clear();
            UIKit.Clear(_modalRoot);
            UIKit.Clear(_menuRoot);
            ShowDialogue(false);
            HidePhone();
            InGameplay = false;
            if (_hud != null) _hud.gameObject.SetActive(false);
            _lastMoney = int.MinValue;
            if (_minimapRoot != null) _minimapRoot.gameObject.SetActive(false);
            if (_fade != null) _fade.color = new Color(0, 0, 0, 0);
        }

        // ------------------------------------------------------------- modal bookkeeping
        public void OpenModal(string key)
        {
            _modals.Add(key);
            GameManager.Instance.Lock("ui_" + key);
        }

        public static bool ForceFreeCursor;
        bool _lastFreeCursor;
        bool _hasAppliedCursor;

        public void CloseModal(string key)
        {
            _modals.Remove(key);
            GameManager.Instance.Unlock("ui_" + key);
        }

        void Update()
        {
            GameInput.PollDevice();
            bool dialogueChoices = _choicesRoot != null && _choicesRoot.gameObject.activeSelf;
            bool phoneButtons = _phoneRoot != null && _phoneRoot.gameObject.activeSelf;
            bool inOverlay = (ModeSwitchManager.Instance != null && ModeSwitchManager.Instance.Active)
                          || (CinematicQTE.Instance != null && CinematicQTE.Instance.Active)
                          || (EdgarWrightDirector.Instance != null && EdgarWrightDirector.Instance.Active);

            bool free = !InGameplay || ModalOpen || dialogueChoices || phoneButtons || inOverlay || ForceFreeCursor
                     || (GameManager.Instance != null && GameManager.Instance.Paused);
            if (AutoPilot.Active) free = true;
            if (!_hasAppliedCursor || _lastFreeCursor != free || (!free && GameInput.MouseLeftDown && Cursor.lockState != CursorLockMode.Locked))
            {
                _hasAppliedCursor = true;
                _lastFreeCursor = free;
                Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = free;
            }

            if (InGameplay && LevelManager.Instance != null && !LevelManager.Instance.Finished)
            {
                if (!inOverlay && (GameInput.PausePressed || (ModalOpen && GameInput.CancelPressed)))
                {
                    if (_modals.Contains("debug_quests")) CloseDebugQuests();
                    else if (_modals.Contains("pause")) ClosePause();
                    else if (_modals.Contains("settings")) CloseSettings();
                    else if (_modals.Contains("inventory")) CloseInventory();
                    else if (_modals.Contains("shop")) CloseShop();
                    else if (_modals.Contains("inspect")) CloseInspect();
                    else if (_modals.Contains("checkout")) CloseCheckout();
                    else if (!ModalOpen && !DialogueManager.Instance.IsActive && GameInput.PausePressed) OpenPause();
                }
                else if (GameInput.InventoryPressed && !DialogueManager.Instance.IsActive)
                {
                    if (_modals.Contains("inventory")) CloseInventory();
                    else if (!ModalOpen) OpenInventory();
                }
                UpdateTimerHud();
                UpdateArcadeHud();
            }
            else if (!InGameplay && GameInput.CancelPressed)
            {
                if (_modals.Contains("settings")) CloseSettings();
                else if (_menuRoot != null && _menuRoot.Find("MainMenu") == null && _menuRoot.childCount > 0) ShowMainMenu();
            }
            UpdateToasts();
            UpdateHudExtras();
        }

        // ------------------------------------------------------------- HUD
        Image Chip(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color c, out RtlText label, int fontSize = 30)
        {
            var img = UIKit.Bordered(parent, name, c, UIKit.Dark, 3f);
            UIKit.Place(img.rectTransform, anchor, pivot, pos, size);
            img.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -4);
            label = UIKit.Label(img.transform, "", fontSize, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)label.transform, 10, 2, 10, 2);
            return img;
        }

        void BuildHud()
        {
            // Level title (top centre)
            Chip(_hud, "LevelTitle", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(620, 64), UIKit.DeepTeal, out _levelTitle, 28);

            // Money / timer / missed calls (top-left)
            Chip(_hud, "Money", new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -18), new Vector2(300, 64), UIKit.Green, out _money, 30);
            _timerBg = Chip(_hud, "Timer", new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -92), new Vector2(300, 64), UIKit.Brown, out _timer, 32);
            _missedBg = Chip(_hud, "Missed", new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -166), new Vector2(300, 56), UIKit.Red, out _missed, 24);
            _extraBg = Chip(_hud, "Extra", new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -232), new Vector2(300, 56), UIKit.Teal, out _extra, 24);
            _extraBg.gameObject.SetActive(false);

            // Objectives (top-right)
            var obj = UIKit.Bordered(_hud, "Objectives", new Color(1f, 0.965f, 0.89f, 0.93f), UIKit.Dark, 3f);
            UIKit.Place(obj.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -18), new Vector2(540, 330));
            _objPanel = obj.rectTransform;
            var objHead = UIKit.Panel(obj.transform, "Head", UIKit.DeepTeal);
            UIKit.Place(objHead.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(520, 46));
            var oh = UIKit.Label(objHead.transform, "المهمة", 28, UIKit.Gold, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)oh.transform);
            _objectives = UIKit.Label(obj.transform, "", 23, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Stretch((RectTransform)_objectives.transform, 16, 10, 18, 60);

            // Shopping list (right, below objectives)
            var list = UIKit.Bordered(_hud, "ShoppingList", new Color(1f, 0.965f, 0.89f, 0.93f), UIKit.Dark, 3f);
            UIKit.Place(list.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -360), new Vector2(540, 330));
            _listPanel = list.rectTransform;
            var lh = UIKit.Panel(list.transform, "Head", UIKit.Red);
            UIKit.Place(lh.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(520, 46));
            var lht = UIKit.Label(lh.transform, "قائمة ماما", 28, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)lht.transform);
            _shopping = UIKit.Label(list.transform, "", 23, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Stretch((RectTransform)_shopping.transform, 16, 10, 18, 60);

            // Bag summary (bottom-left)
            Chip(_hud, "Bag", new Vector2(0, 0), new Vector2(0, 0), new Vector2(24, 24), new Vector2(460, 60), UIKit.Brown, out _bag, 24);

            // Interaction prompt (bottom centre)
            _promptBg = UIKit.Bordered(_hud, "Prompt", UIKit.Cream, UIKit.Dark, 3f);
            UIKit.Place(_promptBg.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(560, 64));
            _prompt = UIKit.Label(_promptBg.transform, "", 28, UIKit.Ink, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)_prompt.transform, 10, 2, 10, 2);
            _promptBg.gameObject.SetActive(false);

            // controls hint (updates live between Keyboard and Controller)
            _controlsHint = UIKit.Label(_hud, "", 20, new Color(1, 1, 1, 0.88f), TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)_controlsHint.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(1400, 34));
            RefreshDevicePrompts();
        }

        void RefreshDevicePrompts()
        {
            if (_controlsHint != null)
            {
                _controlsHint.Set(GameInput.UsingGamepad
                    ? "LS حركة  |  RS كاميرا  |  RT جري  |  A نط  |  X تفاعل  |  Select الشنطة  |  Start إيقاف"
                    : "WASD حركة  |  Shift جري  |  Space نط  |  E تفاعل  |  Tab الشنطة  |  Esc إيقاف");
            }
            if (!string.IsNullOrEmpty(_lastPromptText) && _promptBg != null && _promptBg.gameObject.activeSelf)
                _prompt.Set(GameInput.Glyph("interact") + " " + _lastPromptText);
        }

        public void EnterGameplay(LevelConfig cfg)
        {
            InGameplay = true;
            _hud.gameObject.SetActive(true);
            _levelTitle.Set("المرحلة " + cfg.index + ": " + cfg.titleAr + "  (" + Difficulty.NameAr + ")");
            SetupMinimap(LevelManager.Instance != null && !LevelManager.Instance.indoor);
            SetExtraHud(null);
            RefreshHud();
            StartCoroutine(IntroBanner(cfg));
        }

        public void SetExtraHud(string text)
        {
            _extraBg.gameObject.SetActive(!string.IsNullOrEmpty(text));
            if (!string.IsNullOrEmpty(text)) _extra.Set(text);
        }

        public void RefreshHud()
        {
            if (_money == null || GameManager.Instance == null) return;
            var run = GameManager.Instance.Run;
            _money.Set("الفلوس: " + run.money + " جنيه");
            _missed.Set("مكالمات فايتة: " + run.missedCalls);
            _missedBg.gameObject.SetActive(run.missedCalls > 0);

            // objectives
            var q = QuestManager.Instance;
            if (q != null)
            {
                var sb = new System.Text.StringBuilder();
                foreach (var o in q.Visible)
                {
                    string mark = o.done ? "[تم] " : "- ";
                    string opt = o.def.optional ? " (إضافي)" : "";
                    string color = o.done ? "#3FA34D" : o.def.optional ? "#9A6A1F" : "#3B2418";
                    sb.Append("<color=").Append(color).Append(">").Append(mark).Append(o.text).Append(opt).Append("</color>\n");
                }
                _objectives.Set(sb.ToString().TrimEnd('\n'));
            }

            // shopping list
            var entries = ShoppingListManager.Entries;
            if (entries.Count == 0) _shopping.Set("لسه ماما ماقالتش حاجة...");
            else
            {
                var sb = new System.Text.StringBuilder();
                foreach (var e in entries)
                {
                    bool ok = ShoppingListManager.IsComplete(e);
                    int have = InventoryManager.Count(e.id);
                    string name = ContentDatabase.NameOf(e.id);
                    string qty = e.qty > 1 ? " ×" + e.qty : "";
                    string prog = ok ? "[تم] " : "- ";
                    string color = ok ? "#3FA34D" : "#3B2418";
                    string alt = !string.IsNullOrEmpty(e.altId) && InventoryManager.Count(e.altId) > 0 && !ok ? " (" + InventoryManager.Count(e.altId) + "/" + e.altQty + " " + ContentDatabase.NameOf(e.altId) + ")" : "";
                    string partial = !ok && have > 0 ? " (" + have + "/" + e.qty + ")" : "";
                    sb.Append("<color=").Append(color).Append(">").Append(prog).Append(name).Append(qty).Append(partial).Append(alt).Append("</color>\n");
                }
                sb.Append("<color=#9A6A1F>- ومتنساش الباقي!</color>");
                _shopping.Set(sb.ToString());
            }

            LayoutLists();
            int items = InventoryManager.TotalItems;
            bool heavy = PlayerController.Instance != null && PlayerController.Instance.BagSlowdown < 0.9f;
            _bag.Set(items == 0 ? "الشنطة فاضية  [Tab]" : "الشنطة: " + items + " حاجات" + (heavy ? " (تقيلة!)" : "") + "  [Tab]");
        }

        /// <summary>Sizes the objectives and shopping-list panels to their content so long lists never overflow.</summary>
        void LayoutLists()
        {
            int objLines = QuestManager.Instance != null ? QuestManager.Instance.Visible.Count() : 1;
            int listLines = ShoppingListManager.Entries.Count + 1;
            int total = objLines + listLines;
            int font = total > 20 ? 18 : total > 15 ? 20 : 23;
            float lineH = font * 1.32f;
            _objectives.Text.fontSize = font; _shopping.Text.fontSize = font;
            float objH = Mathf.Max(130f, 74f + objLines * lineH);
            float listH = Mathf.Max(130f, 74f + listLines * lineH);
            _objPanel.sizeDelta = new Vector2(540, objH);
            _listPanel.anchoredPosition = new Vector2(-24, -18 - objH - 12);
            _listPanel.sizeDelta = new Vector2(540, listH);
            _objectives.Apply(); _shopping.Apply();
        }

        void UpdateTimerHud()
        {
            var t = TimerManager.Instance;
            if (t == null) return;
            _timer.Set("الوقت " + TimerManager.Format(t.Elapsed));
            var fill = _timerBg.transform.Find("Fill").GetComponent<Image>();
            fill.color = t.Stage == PatienceStage.Red ? Color.Lerp(UIKit.Red, UIKit.Brown, Mathf.PingPong(Time.time * 3f, 1f)) : UIKit.Brown;
        }

        public void SetPrompt(string text)
        {
            _lastPromptText = text;
            if (_promptBg == null) return;
            bool show = !string.IsNullOrEmpty(text) && InGameplay;
            if (_promptBg.gameObject.activeSelf != show) _promptBg.gameObject.SetActive(show);
            if (show) _prompt.Set(GameInput.Glyph("interact") + " " + text);
        }

        // ------------------------------------------------------------- toasts / banners
        class ToastItem { public GameObject go; public float until; public CanvasGroup cg; }
        readonly List<ToastItem> _toasts = new List<ToastItem>();

        public static void Toast(string text, Color color, float seconds = 3f)
        {
            if (Instance == null) { Debug.Log("[Toast] " + text); return; }
            Instance.AddToast(text, color, seconds);
        }

        void AddToast(string text, Color color, float seconds)
        {
            if (_toasts.Count >= 4) { Destroy(_toasts[0].go); _toasts.RemoveAt(0); }
            var img = UIKit.Bordered(_toastRoot, "Toast", color, UIKit.Dark, 3f);
            img.rectTransform.sizeDelta = new Vector2(860, 58);
            UIKit.Size(img, 58, 860);
            var l = UIKit.Label(img.transform, text, 26, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)l.transform, 14, 2, 14, 2);
            var cg = img.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            _toasts.Add(new ToastItem { go = img.gameObject, until = Time.unscaledTime + seconds, cg = cg });
            Debug.Log("[Toast] " + text);
        }

        void UpdateToasts()
        {
            for (int i = _toasts.Count - 1; i >= 0; i--)
            {
                var t = _toasts[i];
                if (t.go == null) { _toasts.RemoveAt(i); continue; }
                float left = t.until - Time.unscaledTime;
                t.cg.alpha = Mathf.Clamp01(left / 0.4f);
                if (left <= 0f) { Destroy(t.go); _toasts.RemoveAt(i); }
            }
        }

        public void ShowSms(string text)
        {
            AddToast("رسالة: " + text, UIKit.DeepTeal, 6f);
        }

        IEnumerator IntroBanner(LevelConfig cfg)
        {
            var bg = UIKit.Panel(_bannerRoot, "Intro", new Color(0.1f, 0.06f, 0.03f, 0.8f), false);
            UIKit.Place(bg.rectTransform, new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 230));
            bg.raycastTarget = false;
            var num = UIKit.Label(bg.transform, "المرحلة " + cfg.index + "  -  LEVEL 0" + cfg.index, 30, UIKit.Gold, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)num.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(1200, 40));
            var title = UIKit.Label(bg.transform, cfg.titleAr, 72, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(1400, 90));
            var sub = UIKit.Label(bg.transform, cfg.introAr + "   " + cfg.titleEn.ToUpper(), 28, new Color(1, 1, 1, 0.85f), TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)sub.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(1500, 40));
            var cg = bg.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            for (float t = 0; t < 0.4f; t += Time.unscaledDeltaTime) { cg.alpha = t / 0.4f; yield return null; }
            cg.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.6f);
            for (float t = 0; t < 0.6f; t += Time.unscaledDeltaTime) { cg.alpha = 1f - t / 0.6f; yield return null; }
            Destroy(bg.gameObject);
        }

        public void ShowEventBanner(string title, string desc)
        {
            AudioManager.Play("whoosh", 0.7f);
            StartCoroutine(EventBanner(title, desc));
        }

        IEnumerator EventBanner(string title, string desc)
        {
            var bg = UIKit.Bordered(_bannerRoot, "EventBanner", UIKit.Gold, UIKit.Dark, 4f);
            UIKit.Place(bg.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 130));
            bg.raycastTarget = false;
            var t1 = UIKit.Label(bg.transform, "حدث مفاجئ: " + title, 40, UIKit.Dark, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)t1.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(860, 56));
            var t2 = UIKit.Label(bg.transform, desc, 26, UIKit.Ink, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)t2.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(860, 44));
            var cg = bg.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false;
            for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime) { bg.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.4f, 1f, t / 0.25f); yield return null; }
            bg.rectTransform.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(2.6f);
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime) { cg.alpha = 1f - t / 0.5f; yield return null; }
            Destroy(bg.gameObject);
        }

        public void ShowAchievement(AchievementDef a)
        {
            StartCoroutine(AchievementPopup(a));
        }

        IEnumerator AchievementPopup(AchievementDef a)
        {
            var bg = UIKit.Bordered(_topRoot, "Achievement", UIKit.DeepTeal, UIKit.Gold, 4f);
            UIKit.Place(bg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(720, 120));
            bg.raycastTarget = false;
            var t1 = UIKit.Label(bg.transform, "إنجاز جديد: " + a.titleAr, 34, UIKit.Gold, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)t1.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(680, 50));
            var t2 = UIKit.Label(bg.transform, a.descAr, 24, UIKit.Cream, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)t2.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(680, 40));
            var cg = bg.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false;
            yield return new WaitForSecondsRealtime(3.2f);
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime) { cg.alpha = 1f - t / 0.5f; yield return null; }
            Destroy(bg.gameObject);
        }

        // ------------------------------------------------------------- fade
        public IEnumerator Fade(float to, float duration)
        {
            float from = _fade.color.a;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                _fade.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            _fade.color = new Color(0, 0, 0, to);
        }
    }
}
