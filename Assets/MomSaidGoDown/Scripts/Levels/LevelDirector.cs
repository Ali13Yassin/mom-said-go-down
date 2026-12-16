using System;
using System.Collections;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Base class for each level's scripted flow. Subclasses react to GameEvents
    /// (interact:, enter:, bought:, call_end:, dialogue choices...) and drive the QuestManager.
    /// </summary>
    public abstract class LevelDirector : MonoBehaviour
    {
        protected LevelManager LM;
        protected QuestManager Quest => LM.Quest;
        protected RunState Run => GameManager.Instance.Run;

        public void Begin(LevelManager lm)
        {
            LM = lm;
            GameEvents.OnEvent += HandleEvent;
            OnBegin();
        }

        protected virtual void OnDestroy()
        {
            GameEvents.OnEvent -= HandleEvent;
        }

        void HandleEvent(string e)
        {
            if (LM == null || LM.Finished) return;
            try { OnEvent(e); }
            catch (Exception ex) { Debug.LogException(ex); }
        }

        protected abstract void OnBegin();
        protected abstract void OnEvent(string e);

        // ------------------------------------------------------------ helpers
        protected void Say(string dialogueId, Action onDone = null, CharacterRig rig = null, bool mom = false)
        {
            var d = ContentDatabase.Dialogue(dialogueId);
            DialogueManager.Instance.Play(d, rig, mom, onDone);
        }

        protected void Think(string text, Action onDone = null)
        {
            DialogueManager.Instance.PlayLine(GameContent.Me, text, null, false, onDone);
        }

        protected void Call(string id) => PhoneCallManager.Instance.Call(id);
        protected void Complete(string id) => Quest.Complete(id);
        protected void Reveal(string id) => Quest.Reveal(id);
        protected bool Done(string id) => Quest.IsDone(id);
        protected void Mark(string interactableId, float h = 2.6f) => LM.Marker.SetTarget(interactableId, h);
        protected void Mark(Transform t, float h = 2.6f) => LM.Marker.SetTarget(t, h);
        protected void Toast(string s, Color c, float seconds = 3f) => UIManager.Toast(s, c, seconds);

        protected void After(float seconds, Action a) => StartCoroutine(AfterRoutine(seconds, a));
        IEnumerator AfterRoutine(float s, Action a) { yield return new WaitForSeconds(s); if (!LM.Finished) a?.Invoke(); }

        protected static bool Is(string e, string prefix, out string arg)
        {
            if (e.StartsWith(prefix)) { arg = e.Substring(prefix.Length); return true; }
            arg = null; return false;
        }

        /// <summary>Confirm leaving with missing items; calls onLeave if the player confirms.</summary>
        protected void ConfirmLeave(Action onLeave, Action onCancel)
        {
            _leaveOk = onLeave; _leaveCancel = onCancel;
            Say("leave_missing");
        }
        Action _leaveOk, _leaveCancel;
        protected bool HandleLeaveChoice(string e)
        {
            if (e == "leave_confirm") { var a = _leaveOk; _leaveOk = null; a?.Invoke(); return true; }
            if (e == "leave_cancel") { var a = _leaveCancel; _leaveCancel = null; a?.Invoke(); return true; }
            return false;
        }

        protected void PushPlayerBack(Vector3 dir, float force = 6f)
        {
            if (PlayerController.Instance != null) PlayerController.Instance.Knockback(dir, force);
        }
    }
}
