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

    /// <summary>Everything that carries from level to level during one errand.</summary>
    [Serializable]
    public class RunState
    {
        public int money;
        public int startMoney;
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
