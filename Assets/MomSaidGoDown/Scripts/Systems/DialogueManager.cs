using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Plays dialogue (typewriter text, speaker name, choices, events, expressions, placeholder
    /// voices). Locks player movement while active. Queues requests that arrive mid-dialogue.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }
        public static bool AutoAdvance;        // AutoPilot
        public static int AutoChoice;          // AutoPilot: index of choice to pick
        public static Func<DialogueLine, int> AutoChoiceSelector;

        public bool IsActive { get; private set; }
        public CharacterRig ActiveRig { get; private set; }
        public float charsPerSecond = 50f;

        readonly Queue<Action> _queue = new Queue<Action>();
        int _choice = -1;
        bool _advance;

        void Awake() { Instance = this; }

        public void Play(DialogueDefinition def, CharacterRig rig, bool isMom, Action onDone)
        {
            if (def == null) { onDone?.Invoke(); return; }
            PlayLines(def.lines, rig, isMom, onDone);
        }

        public void PlayLine(string speaker, string text, CharacterRig rig, bool isMom, Action onDone)
        {
            PlayLines(new List<DialogueLine> { new DialogueLine { speaker = speaker, text = text } }, rig, isMom, onDone);
        }

        public void PlayLines(List<DialogueLine> lines, CharacterRig rig, bool isMom, Action onDone)
        {
            if (IsActive) { _queue.Enqueue(() => PlayLines(lines, rig, isMom, onDone)); return; }
            StartCoroutine(Run(lines, rig, isMom, onDone));
        }

        public void Choose(int index) { _choice = index; }
        public void Advance() { _advance = true; }

        IEnumerator Run(List<DialogueLine> lines, CharacterRig rig, bool isMom, Action onDone)
        {
            IsActive = true;
            ActiveRig = rig;
            GameManager.Instance.Lock(this);
            var ui = UIManager.Instance;
            ui.ShowDialogue(true);
            if (CameraController.Instance != null && rig != null) CameraController.Instance.focusOverride = rig.transform;
            yield return null; // swallow the key press that opened the dialogue

            int i = 0;
            int guard = 0;
            while (i >= 0 && i < lines.Count && guard++ < 200)
            {
                var line = lines[i];
                GameEvents.Raise(line.eventOnShow);
                bool playerSpeaks = line.speaker == GameContent.Me;
                CharacterRig speakerRig = playerSpeaks ? PlayerController.Instance?.rig : rig;
                if (speakerRig != null)
                {
                    speakerRig.Talk(Mathf.Clamp(line.text.Length / 18f, 1f, 4f));
                    if (!string.IsNullOrEmpty(line.expression)) speakerRig.SetExpression(line.expression, 4f);
                }
                AudioManager.Voice(!playerSpeaks && isMom);

                // typewriter
                _advance = false;
                float shown = 0f;
                string full = line.text ?? "";
                while (shown < full.Length)
                {
                    shown += Time.unscaledDeltaTime * charsPerSecond;
                    int n = Mathf.Min(full.Length, Mathf.FloorToInt(shown));
                    ui.SetDialogue(line.speaker, full.Substring(0, n), isMom && !playerSpeaks);
                    if (_advance || GameInput.AdvancePressed || AutoAdvance) { _advance = false; break; }
                    yield return null;
                }
                ui.SetDialogue(line.speaker, full, isMom && !playerSpeaks);
                yield return null;

                if (line.choices != null && line.choices.Count > 0)
                {
                    _choice = -1;
                    var texts = new List<string>();
                    foreach (var c in line.choices) texts.Add(c.text);
                    ui.ShowChoices(texts, Choose);
                    float autoT = 0f;
                    while (_choice < 0)
                    {
                        if (AutoAdvance)
                        {
                            autoT += Time.unscaledDeltaTime;
                            if (autoT > 0.3f)
                            {
                                int pick = AutoChoiceSelector != null ? AutoChoiceSelector(line) : AutoChoice;
                                _choice = Mathf.Clamp(pick, 0, line.choices.Count - 1);
                            }
                        }
                        yield return null;
                    }
                    ui.ShowChoices(null, null);
                    var ch = line.choices[_choice];
                    AudioManager.Play("click");
                    GameEvents.Raise(ch.eventId);
                    if (ch.next == -1) break;
                    i = ch.next == -2 ? i + 1 : ch.next;
                }
                else
                {
                    ui.ShowAdvanceHint(true);
                    float autoT = 0f;
                    while (true)
                    {
                        if (_advance || GameInput.AdvancePressed) break;
                        if (AutoAdvance) { autoT += Time.unscaledDeltaTime; if (autoT > 0.25f) break; }
                        yield return null;
                    }
                    _advance = false;
                    ui.ShowAdvanceHint(false);
                    AudioManager.Play("click", 0.4f);
                    i++;
                }
                yield return null;
            }

            ui.ShowDialogue(false);
            if (CameraController.Instance != null) CameraController.Instance.focusOverride = null;
            GameManager.Instance.Unlock(this);
            IsActive = false;
            ActiveRig = null;
            onDone?.Invoke();
            if (_queue.Count > 0) _queue.Dequeue()?.Invoke();
        }

        void OnDisable()
        {
            IsActive = false;
        }

        public void StopAll()
        {
            StopAllCoroutines();
            _queue.Clear();
            IsActive = false;
            ActiveRig = null;
            if (GameManager.Instance != null) GameManager.Instance.Unlock(this);
            if (UIManager.Instance != null) UIManager.Instance.ShowDialogue(false);
        }
    }
}
