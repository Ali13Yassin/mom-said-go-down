using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MomGame
{
    /// <summary>Runtime lookup for all ScriptableObject content.</summary>
    public static class ContentDatabase
    {
        static bool _loaded;
        static readonly Dictionary<string, ProductDefinition> _products = new Dictionary<string, ProductDefinition>();
        static readonly Dictionary<string, DialogueDefinition> _dialogues = new Dictionary<string, DialogueDefinition>();
        static readonly Dictionary<string, PhoneCallDefinition> _calls = new Dictionary<string, PhoneCallDefinition>();
        static readonly Dictionary<string, RandomEventDefinition> _events = new Dictionary<string, RandomEventDefinition>();
        static readonly List<LevelConfig> _levels = new List<LevelConfig>();

        public static bool LoadedFromAssets { get; private set; }

        static void Ensure()
        {
            if (_loaded) return;
            _loaded = true;
            var products = Resources.LoadAll<ProductDefinition>("Content/Products");
            var dialogues = Resources.LoadAll<DialogueDefinition>("Content/Dialogues");
            var calls = Resources.LoadAll<PhoneCallDefinition>("Content/Calls");
            var levels = Resources.LoadAll<LevelConfig>("Content/Levels");
            var events = Resources.LoadAll<RandomEventDefinition>("Content/Events");
            if (products.Length > 0 && levels.Length == 5)
            {
                LoadedFromAssets = true;
                Fill(products, dialogues, calls, levels, events);
            }
            else
            {
                var s = GameContent.CreateAll();
                Fill(s.products, s.dialogues, s.calls, s.levels, s.events);
            }
        }

        static void Fill(IEnumerable<ProductDefinition> p, IEnumerable<DialogueDefinition> d, IEnumerable<PhoneCallDefinition> c,
            IEnumerable<LevelConfig> l, IEnumerable<RandomEventDefinition> e)
        {
            foreach (var x in p) _products[x.id] = x;
            foreach (var x in d) _dialogues[x.id] = x;
            foreach (var x in c) _calls[x.id] = x;
            foreach (var x in e) _events[x.id] = x;
            _levels.AddRange(l.OrderBy(x => x.index));
        }

        public static ProductDefinition Product(string id) { Ensure(); return id != null && _products.TryGetValue(id, out var v) ? v : null; }
        public static DialogueDefinition Dialogue(string id) { Ensure(); return id != null && _dialogues.TryGetValue(id, out var v) ? v : null; }
        public static PhoneCallDefinition Call(string id) { Ensure(); return id != null && _calls.TryGetValue(id, out var v) ? v : null; }
        public static RandomEventDefinition Event(string id) { Ensure(); return id != null && _events.TryGetValue(id, out var v) ? v : null; }
        public static LevelConfig Level(int index) { Ensure(); return _levels.FirstOrDefault(x => x.index == index); }
        public static IReadOnlyList<LevelConfig> Levels { get { Ensure(); return _levels; } }
        public static IEnumerable<ProductDefinition> Products { get { Ensure(); return _products.Values; } }

        public static string NameOf(string productId)
        {
            var p = Product(productId);
            return p != null ? p.nameAr : productId;
        }

        public static int TotalOptional => GameContent.TotalOptionalObjectives(Levels);
    }
}
