using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public partial class UIManager
    {
        RectTransform _dialogueRoot, _choicesRoot;
        RtlText _speaker, _dialogueText, _advanceHint;
        Image _speakerTag;

        RectTransform _phoneRoot, _phoneButtons, _phoneResponses;
        RtlText _phoneCaller, _phoneStatus, _phoneLine;
        Image _phoneAvatar;
        Button _answerBtn, _declineBtn, _nextLineBtn;

        RectTransform _loadingRoot;
        RtlText _loadingTip;
        Image _loadingBar;

        // ------------------------------------------------------------- dialogue
        void BuildDialogue()
        {
            _dialogueRoot = UIKit.Rect(_root, "Dialogue");
            UIKit.Place(_dialogueRoot, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(1320, 250));
            var box = UIKit.Bordered(_dialogueRoot, "Box", UIKit.Cream, UIKit.DeepTeal, 6f);
            UIKit.Stretch(box.rectTransform);
            box.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -6);
            var btn = box.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => DialogueManager.Instance?.Advance());
            // pattern strip
            var strip = UIKit.Panel(box.transform, "Pattern", new Color(0.06f, 0.37f, 0.39f, 0.12f), false);
            strip.sprite = UIKit.Pattern; strip.type = Image.Type.Tiled; strip.raycastTarget = false;
            UIKit.Stretch(strip.rectTransform, 6, 6, 6, 6);

            _speakerTag = UIKit.Bordered(_dialogueRoot, "Speaker", UIKit.Red, UIKit.Dark, 3f);
            UIKit.Place(_speakerTag.rectTransform, new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(340, 60));
            _speaker = UIKit.Label(_speakerTag.transform, "", 30, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)_speaker.transform);

            _dialogueText = UIKit.Label(_dialogueRoot, "", 34, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Stretch((RectTransform)_dialogueText.transform, 40, 30, 40, 46);

            _advanceHint = UIKit.Label(_dialogueRoot, "(مسافة / E) كمّل", 20, new Color(0.24f, 0.14f, 0.09f, 0.7f), TextAnchor.LowerLeft);
            UIKit.Place((RectTransform)_advanceHint.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(28, 14), new Vector2(300, 30));

            _choicesRoot = UIKit.Rect(_root, "Choices");
            UIKit.Place(_choicesRoot, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 310), new Vector2(900, 260));
            UIKit.VList(_choicesRoot.gameObject, 12, 0, TextAnchor.LowerCenter);
            _choicesRoot.gameObject.SetActive(false);
            _dialogueRoot.gameObject.SetActive(false);
        }

        public void ShowDialogue(bool on)
        {
            if (_dialogueRoot == null) return;
            _dialogueRoot.gameObject.SetActive(on);
            if (!on) ShowChoices(null, null);
            if (_hud != null && InGameplay) _hud.gameObject.SetActive(!on);
        }

        public void SetDialogue(string speaker, string text, bool mom)
        {
            _speaker.Set(speaker);
            _speakerTag.transform.Find("Fill").GetComponent<Image>().color = mom ? UIKit.Red : speaker == GameContent.Me ? UIKit.DeepTeal : UIKit.Brown;
            _dialogueText.Set(text);
        }

        public void ShowAdvanceHint(bool on) { if (_advanceHint != null) _advanceHint.gameObject.SetActive(on); }

        public void ShowChoices(List<string> choices, Action<int> onPick)
        {
            UIKit.Clear(_choicesRoot);
            bool on = choices != null && choices.Count > 0;
            _choicesRoot.gameObject.SetActive(on);
            ShowAdvanceHint(false);
            if (!on) return;
            for (int i = 0; i < choices.Count; i++)
            {
                int idx = i;
                var b = UIKit.Btn(_choicesRoot, (i + 1) + ". " + choices[i], i == 0 ? UIKit.Teal : UIKit.Brown, UIKit.Cream, 28, () => onPick?.Invoke(idx));
                UIKit.Size(b, 66);
            }
            UIKit.SelectFirst(_choicesRoot);
        }

        // ------------------------------------------------------------- phone
        void BuildPhone()
        {
            _phoneRoot = UIKit.Rect(_root, "Phone");
            UIKit.Place(_phoneRoot, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-600, -60), new Vector2(380, 640));
            var body = UIKit.Bordered(_phoneRoot, "Body", UIKit.Dark, Pal.H("#111111"), 6f);
            UIKit.Stretch(body.rectTransform);
            body.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6, -8);
            var screen = UIKit.Panel(body.transform, "Screen", Pal.H("#16454A"));
            UIKit.Stretch(screen.rectTransform, 18, 60, 18, 50);
            var pat = UIKit.Panel(screen.transform, "Pattern", new Color(1, 1, 1, 0.06f), false);
            pat.sprite = UIKit.Pattern; pat.type = Image.Type.Tiled; UIKit.Stretch(pat.rectTransform); pat.raycastTarget = false;
            var speakerSlot = UIKit.Panel(body.transform, "Earpiece", Pal.H("#333333"));
            UIKit.Place(speakerSlot.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(90, 12));

            _phoneAvatar = UIKit.Panel(screen.transform, "Avatar", UIKit.Red);
            _phoneAvatar.sprite = UIKit.Circle; _phoneAvatar.type = Image.Type.Simple;
            UIKit.Place(_phoneAvatar.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(130, 130));
            var initial = UIKit.Label(_phoneAvatar.transform, "م", 70, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Stretch((RectTransform)initial.transform);

            _phoneCaller = UIKit.Label(screen.transform, "ماما", 40, UIKit.Cream, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)_phoneCaller.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -185), new Vector2(320, 50));
            _phoneStatus = UIKit.Label(screen.transform, "بتتصل...", 26, UIKit.Gold, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)_phoneStatus.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(320, 40));

            _phoneLine = UIKit.Label(screen.transform, "", 25, UIKit.Cream, TextAnchor.UpperCenter, false);
            UIKit.Place((RectTransform)_phoneLine.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -270), new Vector2(310, 200));

            _phoneButtons = UIKit.Rect(screen.transform, "Buttons");
            UIKit.Place(_phoneButtons, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(320, 80));
            _answerBtn = UIKit.Btn(_phoneButtons, "رد (Q)", UIKit.Green, Color.white, 28, () => PhoneCallManager.Instance.Answer());
            UIKit.Place((RectTransform)_answerBtn.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(150, 70));
            _declineBtn = UIKit.Btn(_phoneButtons, "تجاهل", UIKit.Red, Color.white, 28, () => PhoneCallManager.Instance.Decline());
            UIKit.Place((RectTransform)_declineBtn.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(150, 70));

            _nextLineBtn = UIKit.Btn(screen.transform, "كمّل (مسافة)", UIKit.Teal, Color.white, 24, () => PhoneCallManager.Instance.AdvanceLine());
            UIKit.Place((RectTransform)_nextLineBtn.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(240, 60));

            _phoneResponses = UIKit.Rect(screen.transform, "Responses");
            UIKit.Place(_phoneResponses, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(320, 150));
            UIKit.VList(_phoneResponses.gameObject, 8, 0, TextAnchor.LowerCenter);
            _phoneRoot.gameObject.SetActive(false);
        }

        public void ShowIncomingCall(string caller)
        {
            _phoneRoot.gameObject.SetActive(true);
            _phoneCaller.Set(caller);
            _phoneStatus.Set("بتتصل... ماما بتتصل تاني!");
            _phoneLine.Set("");
            _phoneButtons.gameObject.SetActive(true);
            _nextLineBtn.gameObject.SetActive(false);
            UIKit.Clear(_phoneResponses);
            StopCoroutine(nameof(PhoneShake));
            StartCoroutine(nameof(PhoneShake));
        }

        System.Collections.IEnumerator PhoneShake()
        {
            while (PhoneCallManager.Instance != null && PhoneCallManager.Instance.Ringing)
            {
                _phoneRoot.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 40f) * 4f);
                yield return null;
            }
            _phoneRoot.localRotation = Quaternion.identity;
        }

        public void ShowCallScreen(string caller)
        {
            _phoneRoot.gameObject.SetActive(true);
            _phoneStatus.Set("في مكالمة...");
            _phoneButtons.gameObject.SetActive(false);
            _nextLineBtn.gameObject.SetActive(true);
            if (_hud != null) _hud.gameObject.SetActive(true);
        }

        public void SetCallLine(string line) { _phoneLine.Set(line); }

        public void ShowCallResponses(List<string> responses, Action<int> onPick)
        {
            UIKit.Clear(_phoneResponses);
            bool on = responses != null && responses.Count > 0;
            _nextLineBtn.gameObject.SetActive(!on && _phoneRoot.gameObject.activeSelf && !_phoneButtons.gameObject.activeSelf);
            if (!on) return;
            for (int i = 0; i < responses.Count; i++)
            {
                int idx = i;
                var b = UIKit.Btn(_phoneResponses, responses[i], i == 0 ? UIKit.Teal : UIKit.Brown, Color.white, 22, () => onPick?.Invoke(idx));
                UIKit.Size(b, 64);
            }
        }

        public void HidePhone()
        {
            if (_phoneRoot != null) _phoneRoot.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------- loading
        void BuildLoading()
        {
            _loadingRoot = UIKit.Stretch(UIKit.Rect(_topRoot, "Loading"));
            var bg = UIKit.Panel(_loadingRoot, "BG", UIKit.DeepTeal, false);
            UIKit.Stretch(bg.rectTransform);
            var pat = UIKit.Panel(_loadingRoot, "Pattern", new Color(1f, 0.85f, 0.5f, 0.12f), false);
            pat.sprite = UIKit.Pattern; pat.type = Image.Type.Tiled; UIKit.Stretch(pat.rectTransform);
            var title = UIKit.Label(_loadingRoot, "أمك قالتلك انزل", 96, UIKit.Gold, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)title.transform, new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 130));
            var sub = UIKit.Label(_loadingRoot, "MOM SAID GO DOWN!", 40, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Place((RectTransform)sub.transform, new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 60));
            var barBg = UIKit.Bordered(_loadingRoot, "BarBG", new Color(0, 0, 0, 0.35f), UIKit.Gold, 3f);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0.32f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 40));
            _loadingBar = UIKit.Panel(barBg.transform, "Bar", UIKit.Gold);
            _loadingBar.rectTransform.anchorMin = new Vector2(0, 0); _loadingBar.rectTransform.anchorMax = new Vector2(0, 1);
            _loadingBar.rectTransform.pivot = new Vector2(0, 0.5f);
            _loadingBar.rectTransform.offsetMin = new Vector2(6, 6); _loadingBar.rectTransform.offsetMax = new Vector2(6, -6);
            _loadingTip = UIKit.Label(_loadingRoot, "", 30, UIKit.Cream, TextAnchor.MiddleCenter, false);
            UIKit.Place((RectTransform)_loadingTip.transform, new Vector2(0.5f, 0.22f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 60));
            var loadingWord = UIKit.Label(_loadingRoot, "بنحمّل... استنى شوية", 28, UIKit.Sand, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)loadingWord.transform, new Vector2(0.5f, 0.38f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 40));
            _loadingRoot.gameObject.SetActive(false);
        }

        public void ShowLoading(bool on, string tip)
        {
            _loadingRoot.gameObject.SetActive(on);
            if (on) _loadingTip.Set(tip ?? "");
        }

        public void SetLoadingProgress(float p)
        {
            float w = (900 - 12) * Mathf.Clamp01(p);
            _loadingBar.rectTransform.sizeDelta = new Vector2(w, _loadingBar.rectTransform.sizeDelta.y);
        }
    }
}
