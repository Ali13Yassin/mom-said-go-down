using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [CreateAssetMenu(menuName = "Mom Said Go Down/Phone Call", fileName = "Call")]
    public class PhoneCallDefinition : ScriptableObject
    {
        public string id;
        public string caller = "ماما";
        [TextArea] public List<string> lines = new List<string>();
        public List<string> responses = new List<string>();
        public List<ListEntry> addItems = new List<ListEntry>();
        public List<string> removeItems = new List<string>();
        [TextArea] public string smsIfMissed;
    }
}
