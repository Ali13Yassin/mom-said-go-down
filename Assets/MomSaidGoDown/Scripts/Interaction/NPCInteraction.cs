using UnityEngine;

namespace MomGame
{
    /// <summary>Talk to an NPC: plays a dialogue asset, or a random one-line "bark".</summary>
    public class NPCInteraction : Interactable
    {
        public string npcName = "";
        public string dialogueId = "";
        public string[] barks;
        public bool isMom;
        public NPCController npc;

        void Awake()
        {
            if (npc == null) npc = GetComponent<NPCController>();
        }

        public override string Prompt => string.IsNullOrEmpty(prompt) || prompt == "اتكلم" ? "كلّم " + npcName : prompt;

        public override void Interact(PlayerInteraction player)
        {
            if (npc != null) npc.FaceTarget(player.transform, 3f);
            var def = ContentDatabase.Dialogue(dialogueId);
            if (def != null)
            {
                DialogueManager.Instance.Play(def, npc != null ? npc.rig : null, isMom, () => GameEvents.Raise("talked:" + id));
            }
            else if (barks != null && barks.Length > 0)
            {
                string line = barks[Random.Range(0, barks.Length)];
                DialogueManager.Instance.PlayLine(npcName, line, npc != null ? npc.rig : null, isMom, () => GameEvents.Raise("talked:" + id));
            }
            else GameEvents.Raise("talked:" + id);
        }
    }
}
