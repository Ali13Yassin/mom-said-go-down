using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [Serializable]
    public class ItemStack
    {
        public string id;
        public int qty;
    }

    public enum PatienceStage { Calm = 0, Yellow = 1, Orange = 2, Red = 3 }

    /// <summary>Everything carried across a single arcade run in Sharea Al-Mahatta.</summary>
    [Serializable]
    public class RunState
    {
        public int money = 200;
        public int startMoney = 200;
        public bool hasUnbroken200 = true;
        public int chicletsCount;
        public bool hasFakkaCard;
        public int bonusScore;
        public float chaosMultiplier = 1f;
        public int sideQuestsDone;
        public string dayModifierId = "";
        public string walletScenario = "";
        public int runSeed;

        public List<ItemStack> inventory = new List<ItemStack>();
        public List<ListEntry> shoppingList = new List<ListEntry>();
        public int mistakes;
        public int missedCalls;
        public int answeredCalls;
        public int carHits;
        public int priceExtra;
        public float totalTime;
        public List<string> optionalDone = new List<string>();
        public List<string> flags = new List<string>();
        public List<string> log = new List<string>();
        public int levelReached = 1;

        public bool HasFlag(string f) => flags.Contains(f);
        public void SetFlag(string f) { if (!flags.Contains(f)) flags.Add(f); }

        public RunState Clone() => JsonUtility.FromJson<RunState>(JsonUtility.ToJson(this));
    }
}
