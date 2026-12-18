using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    [Serializable]
    public class Thought
    {
        [Tooltip("Mind Reading rank needed to hear this thought.")]
        public int requiredRank = 1;
        [TextArea] public string text;
        [Tooltip("Optional: a password, hidden location or clue becomes known.")]
        public string setsFlag;
    }

    /// <summary>
    /// Most people and creatures have an extra thought you can hear with Mind Reading, mostly for flavor,
    /// sometimes a password or a hidden location. Psychically prepared targets notice and react (use sparingly).
    /// </summary>
    public class MindReadable : MonoBehaviour
    {
        public string displayName = "Stranger";
        public List<Thought> thoughts = new List<Thought>();
        public bool prepared;
        [TextArea] public string preparedReaction = "Get out of my head!";
        public bool preparedTurnsHostile;

        int nextIndex;

        public string Read(int rank, out bool noticed)
        {
            noticed = prepared;
            if (prepared && preparedTurnsHostile)
            {
                var h = GetComponent<Health>();
                if (h != null && h.faction != null) h.faction = h.faction.hostileVariant != null ? h.faction.hostileVariant : h.faction;
            }
            for (int tries = 0; tries < thoughts.Count; tries++)
            {
                var t = thoughts[(nextIndex + tries) % thoughts.Count];
                if (t.requiredRank > rank) continue;
                nextIndex = (nextIndex + tries + 1) % thoughts.Count;
                StoryFlags.Set(t.setsFlag);
                return prepared ? t.text + "\n" + preparedReaction : t.text;
            }
            int needed = int.MaxValue;
            foreach (var t in thoughts) needed = Mathf.Min(needed, t.requiredRank);
            if (needed == int.MaxValue) return prepared ? preparedReaction : "(Nothing you can make out.)";
            return $"(This mind is closed to you. Mind Reading {needed} needed.)";
        }
    }
}
