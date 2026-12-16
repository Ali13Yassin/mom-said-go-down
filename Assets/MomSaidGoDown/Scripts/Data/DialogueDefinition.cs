using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [CreateAssetMenu(menuName = "Mom Said Go Down/Dialogue", fileName = "Dialogue")]
    public class DialogueDefinition : ScriptableObject
    {
        public string id;
        public List<DialogueLine> lines = new List<DialogueLine>();
    }
}
