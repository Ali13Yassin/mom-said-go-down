using UnityEngine;

namespace MomGame
{
    /// <summary>Finds the best interactable in front of the player, shows the prompt, handles E.</summary>
    public class PlayerInteraction : MonoBehaviour
    {
        public static PlayerInteraction Instance { get; private set; }
        public Interactable Current { get; private set; }
        public PlayerController Controller { get; private set; }

        void Awake()
        {
            Instance = this;
            Controller = GetComponent<PlayerController>();
        }

        void Update()
        {
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;
            Current = locked ? null : FindBest();
            if (UIManager.Instance != null) UIManager.Instance.SetPrompt(Current != null ? Current.Prompt : null);
            if (Current != null && GameInput.InteractPressed) Use(Current);
        }

        public void Use(Interactable i)
        {
            if (i == null || !i.CanInteract) return;
            if (Controller != null && Controller.rig != null) Controller.rig.InteractPose();
            // face the target
            Vector3 d = i.transform.position - transform.position; d.y = 0;
            if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(d);
            AudioManager.Play("interact", 0.6f);
            i.Interact(this);
        }

        Interactable FindBest()
        {
            Interactable best = null;
            float bestScore = float.MaxValue;
            Vector3 p = transform.position + Vector3.up * 0.9f;
            Vector3 fwd = transform.forward;
            foreach (var i in Interactable.All)
            {
                if (i == null || !i.CanInteract) continue;
                Vector3 to = i.FocusPoint - p;
                float vertical = Mathf.Abs(to.y);
                to.y = 0;
                float dist = to.magnitude;
                if (dist > i.radius || vertical > 2.2f) continue;
                float facing = dist > 0.01f ? Vector3.Dot(fwd, to / dist) : 1f;
                float score = dist - facing * 0.8f;
                if (score < bestScore) { bestScore = score; best = i; }
            }
            return best;
        }
    }
}
