using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    public enum ProductShape { Bag, Box, Carton, Bottle, Loaf, Can, Jar, Cloth, Card, Plate, Produce }


    [Serializable]
    public class DialogueChoice
    {
        public string text;
        /// <summary>-2 = next line, -1 = end dialogue, >=0 = jump to line index.</summary>
        public int next = -2;
        public string eventId;
    }

    [Serializable]
    public class DialogueLine
    {
        public string speaker;
        [TextArea] public string text;
        public string eventOnShow;
        public string expression; // happy, angry, surprised, sad
        public List<DialogueChoice> choices = new List<DialogueChoice>();
    }


    [Serializable]
    public class ListEntry
    {
        public string id;
        public int qty = 1;
        public bool optional;
        /// <summary>Acceptable alternative product (e.g. two 5-pound cards instead of one 10).</summary>
        public string altId;
        public int altQty;

        public ListEntry Clone() => (ListEntry)MemberwiseClone();
    }


    [Serializable]
    public class ObjectiveDef
    {
        public string id;
        public string text;
        public bool optional;
        public bool hidden;
    }


    public enum RandomEventType { PowerOutage, NeighborHelp, DogChase, ProductUnavailable, ListChange, PriceIncrease, BrokenElevator, CousinEncounter }

}
