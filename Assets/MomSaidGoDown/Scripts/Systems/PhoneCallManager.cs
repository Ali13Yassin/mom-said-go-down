using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Mom's phone calls: ringing (Q to answer), call screen with her instructions, player reply,
    /// dynamic shopping-list changes. Missed calls are counted and arrive as an SMS instead,
    /// so the instructions are never lost and the game stays completable.
    /// </summary>
    public class PhoneCallManager : MonoBehaviour
    {
        public static PhoneCallManager Instance { get; private set; }
        public static bool AutoAnswer;      // AutoPilot
        public static bool AutoIgnore;      // AutoPilot (missed-call test)

        public float ringSeconds = 9f;
        public bool Busy { get; private set; }
        public bool Ringing { get; private set; }

        readonly Queue<PhoneCallDefinition> _queue = new Queue<PhoneCallDefinition>();
        int _answer; // 0 waiting, 1 answer, 2 decline
        int _response = -1;
        bool _advance;

        void Awake() { Instance = this; }

        public void Call(string id)
        {
            var c = ContentDatabase.Call(id);
            if (c == null) { Debug.LogWarning("[Phone] Unknown call " + id); return; }
            _queue.Enqueue(c);
        }

        public void ClearAll()
        {
            StopAllCoroutines();
            _queue.Clear();
            Busy = false; Ringing = false;
            AudioManager.Ring(false);
            if (GameManager.Instance != null) GameManager.Instance.Unlock(this);
            if (UIManager.Instance != null) UIManager.Instance.HidePhone();
        }

        public void Answer() { _answer = 1; }
        public void Decline() { _answer = 2; }
        public void Respond(int i) { _response = i; }
        public void AdvanceLine() { _advance = true; }

        void Update()
        {
            if (Busy || _queue.Count == 0) return;
            if (LevelManager.Instance == null || LevelManager.Instance.Finished) return;
            if (SceneLoader.IsLoading) return;
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsActive) return;
            if (UIManager.Instance != null && UIManager.Instance.ModalOpen) return;
            StartCoroutine(RunCall(_queue.Dequeue()));
        }

        IEnumerator RunCall(PhoneCallDefinition c)
        {
            Busy = true; Ringing = true;
            var ui = UIManager.Instance;
            var run = GameManager.Instance.Run;
            _answer = 0;
            AudioManager.Ring(true);
            ui.ShowIncomingCall(c.caller);
            GameEvents.Raise("call_ring:" + c.id);
            float t = 0f;
            while (_answer == 0 && t < ringSeconds)
            {
                if (GameInput.AnswerPressed || AutoAnswer) _answer = 1;
                if (AutoIgnore) _answer = 2;
                t += Time.deltaTime;
                yield return null;
            }
            AudioManager.Ring(false);
            Ringing = false;

            if (_answer != 1)
            {
                run.missedCalls++;
                ui.HidePhone();
                AudioManager.Play("error", 0.6f);
                UIManager.Toast("مكالمة فايتة من ماما! (" + run.missedCalls + ")", UIKit.Red);
                GameEvents.RaiseMoney(); // refresh HUD badge
                yield return new WaitForSeconds(1.2f);
                AudioManager.Play("notify");
                ui.ShowSms(string.IsNullOrEmpty(c.smsIfMissed) ? "ماما: رد على التليفون يا ولد!" : c.smsIfMissed);
                Apply(c);
                GameEvents.Raise("call_missed:" + c.id);
                GameEvents.Raise("call_end:" + c.id);
                Busy = false;
                yield break;
            }

            run.answeredCalls++;
            GameManager.Instance.Lock(this);
            ui.ShowCallScreen(c.caller);
            yield return null;
            foreach (var line in c.lines)
            {
                AudioManager.Voice(true);
                ui.SetCallLine(line);
                _advance = false;
                float wait = 0f;
                yield return null;
                while (true)
                {
                    wait += Time.deltaTime;
                    if (_advance || GameInput.AdvancePressed) break;
                    if (AutoAnswer && wait > 0.3f) break;
                    yield return null;
                }
                AudioManager.Play("click", 0.4f);
                yield return null;
            }
            if (c.responses != null && c.responses.Count > 0)
            {
                _response = -1;
                ui.ShowCallResponses(c.responses, Respond);
                float w = 0f;
                while (_response < 0)
                {
                    w += Time.deltaTime;
                    if (AutoAnswer && w > 0.3f) _response = 0;
                    yield return null;
                }
                ui.ShowCallResponses(null, null);
                ui.SetCallLine("إنت: " + c.responses[_response]);
                AudioManager.Play("click");
                yield return new WaitForSeconds(AutoAnswer ? 0.2f : 0.9f);
            }
            ui.HidePhone();
            GameManager.Instance.Unlock(this);
            Apply(c);
            GameEvents.Raise("call_end:" + c.id);
            Busy = false;
        }

        static void Apply(PhoneCallDefinition c)
        {
            foreach (var r in c.removeItems) ShoppingListManager.Remove(r);
            foreach (var a in c.addItems) ShoppingListManager.Add(a);
        }
    }
}
