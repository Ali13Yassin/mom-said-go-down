using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [CreateAssetMenu(menuName = "Mom Said Go Down/Level Config", fileName = "Level")]
    public class LevelConfig : ScriptableObject
    {
        public int index;
        public string sceneName;
        public string titleAr;
        public string titleEn;
        [TextArea] public string introAr;
        public float timeLimit = 300f;
        public float parTime = 150f;
        public List<ObjectiveDef> objectives = new List<ObjectiveDef>();
        public List<string> randomEvents = new List<string>();
        public Color ambientTint = Color.white;
    }
}
