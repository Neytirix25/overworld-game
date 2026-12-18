using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    [Serializable]
    public class FlagWeight
    {
        [Tooltip("While this story flag is set...")]
        public string flag;
        [Tooltip("...add this to the entry's weight (e.g. Ulum parties hunt the player once UlumAware).")]
        public float addWeight = 2f;
    }

    [Serializable]
    public class EncounterEntry
    {
        public FactionDefinition faction;
        public float weight = 1f;
        public List<string> requiredFlags = new List<string>();
        public List<string> forbiddenFlags = new List<string>();
        public List<FlagWeight> weightModifiers = new List<FlagWeight>();

        public bool Eligible => faction != null && StoryFlags.AllOf(requiredFlags) && StoryFlags.NoneOf(forbiddenFlags);

        public float CurrentWeight
        {
            get
            {
                float w = weight;
                foreach (var m in weightModifiers) if (StoryFlags.Has(m.flag)) w += m.addWeight;
                return Mathf.Max(0, w);
            }
        }
    }

    /// <summary>
    /// A region's encounter rules. Encounters are very frequent on the Astral Plane and rare in the capital.
    /// The exact rates per zone are OPEN; the demo values are placeholders.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Encounters/Zone", fileName = "Zone")]
    public class ZoneDefinition : ScriptableObject
    {
        public string displayName = "Zone";
        public WorldPlane plane = WorldPlane.Real;
        [Range(0, 1)] public float encounterChance = 0.25f;
        [Tooltip("Of the hits, the share that are friendly (travelers, merchants, refugees). OPEN.")]
        [Range(0, 1)] public float friendlyShare = 0.15f;
        [Tooltip("Region difficulty. Not shown to the player.")]
        public Vector2Int levelRange = new Vector2Int(1, 3);
        public List<EncounterEntry> entries = new List<EncounterEntry>();
    }
}
