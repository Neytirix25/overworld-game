using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Story progress, quest outcomes and world changes as simple named flags.
    /// Encounter tables, mind-reading clues and Compel results read and write these.
    /// Examples: "UlumAware", "Mon_Restoration1", "Romance_Professor_Closed".
    /// </summary>
    public class StoryFlags : MonoBehaviour
    {
        public static StoryFlags Instance { get; private set; }

        [SerializeField] List<string> startingFlags = new List<string>();
        readonly HashSet<string> flags = new HashSet<string>();

        public event Action<string> FlagSet;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            foreach (var f in startingFlags) flags.Add(f);
        }

        public static bool Has(string flag) => !string.IsNullOrEmpty(flag) && Instance != null && Instance.flags.Contains(flag);

        public static void Set(string flag)
        {
            if (string.IsNullOrEmpty(flag) || Instance == null) return;
            if (Instance.flags.Add(flag)) Instance.FlagSet?.Invoke(flag);
        }

        public static void Clear(string flag) { if (Instance != null) Instance.flags.Remove(flag); }

        public static bool AllOf(IEnumerable<string> required)
        {
            if (required == null) return true;
            foreach (var f in required) if (!string.IsNullOrEmpty(f) && !Has(f)) return false;
            return true;
        }

        public static bool NoneOf(IEnumerable<string> forbidden)
        {
            if (forbidden == null) return true;
            foreach (var f in forbidden) if (Has(f)) return false;
            return true;
        }

        public IEnumerable<string> All => flags;
    }
}
