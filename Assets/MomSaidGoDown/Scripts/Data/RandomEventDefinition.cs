using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [CreateAssetMenu(menuName = "Mom Said Go Down/Random Event", fileName = "Event")]
    public class RandomEventDefinition : ScriptableObject
    {
        public string id;
        public RandomEventType type;
        public string titleAr;
        [TextArea] public string descriptionAr;
        public float weight = 1f;
        public bool oneShot = true;
        public string param;
    }
}
