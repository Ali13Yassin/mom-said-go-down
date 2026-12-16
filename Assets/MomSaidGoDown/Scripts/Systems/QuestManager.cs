using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    public class ObjectiveState
    {
        public ObjectiveDef def;
        public string text;
        public bool done;
        public bool visible;
    }

    /// <summary>Mission system: active objectives for the current level (required + optional).</summary>
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }
        public readonly List<ObjectiveState> Objectives = new List<ObjectiveState>();

        void Awake() { Instance = this; }

        public void Init(LevelConfig cfg)
        {
            Objectives.Clear();
            foreach (var o in cfg.objectives)
                Objectives.Add(new ObjectiveState { def = o, text = o.text, done = false, visible = !o.hidden });
            GameEvents.RaiseObjectives();
        }

        ObjectiveState Get(string id) => Objectives.FirstOrDefault(o => o.def.id == id);

        public bool IsDone(string id) { var o = Get(id); return o != null && o.done; }

        public void Reveal(string id)
        {
            var o = Get(id);
            if (o == null || o.visible) return;
            o.visible = true;
            AudioManager.Play("notify", 0.5f);
            UIManager.Toast("مهمة جديدة: " + o.text, UIKit.Teal);
            GameEvents.RaiseObjectives();
        }

        public void SetText(string id, string text)
        {
            var o = Get(id);
            if (o == null || o.text == text) return;
            o.text = text;
            GameEvents.RaiseObjectives();
        }

        public bool Complete(string id)
        {
            var o = Get(id);
            if (o == null || o.done) return false;
            o.done = true;
            o.visible = true;
            if (o.def.optional)
            {
                GameManager.Instance.CompleteOptional(o.def.id);
                UIManager.Toast("مهمة إضافية: " + o.text, UIKit.Gold);
                AudioManager.Play("coin", 0.7f);
            }
            else
            {
                UIManager.Toast("تم: " + o.text, UIKit.Green);
                AudioManager.Play("success", 0.6f);
            }
            GameEvents.RaiseObjectives();
            GameEvents.Raise("objective:" + id);
            return true;
        }

        public bool AllRequiredDone => Objectives.Where(o => !o.def.optional).All(o => o.done);
        public IEnumerable<ObjectiveState> Visible => Objectives.Where(o => o.visible);
    }
}
