using UnityEngine;

namespace MomGame
{
    /// <summary>Generic interactable that raises "interact:&lt;id&gt;" for the level director.</summary>
    public class EventInteractable : Interactable
    {
        public bool oneShot;
        public string sound = "";

        public override void Interact(PlayerInteraction player)
        {
            if (!string.IsNullOrEmpty(sound)) AudioManager.Play(sound);
            GameEvents.Raise("interact:" + id);
            if (oneShot) interactable = false;
        }
    }
}
