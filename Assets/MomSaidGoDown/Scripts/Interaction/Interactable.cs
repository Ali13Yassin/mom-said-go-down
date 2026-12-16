using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>Base for everything the player can press E on.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();

        public string id;
        public string prompt = "اتكلم";
        public float radius = 2.3f;
        public bool interactable = true;
        public Vector3 focusOffset = new Vector3(0, 1f, 0);

        public Vector3 FocusPoint => transform.position + transform.rotation * focusOffset;

        protected virtual void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        protected virtual void OnDisable() { All.Remove(this); }

        public virtual string Prompt => prompt;
        public virtual bool CanInteract => interactable && isActiveAndEnabled;

        public abstract void Interact(PlayerInteraction player);

        public static Interactable Find(string id)
        {
            foreach (var i in All) if (i != null && i.id == id) return i;
            return null;
        }
    }
}
