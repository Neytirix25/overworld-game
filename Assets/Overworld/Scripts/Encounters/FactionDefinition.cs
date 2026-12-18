using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    [Serializable]
    public class WeightedEnemy
    {
        public EnemyDefinition enemy;
        public float weight = 1f;
    }

    /// <summary>A party style, e.g. a scouting party and a raiding party drawing from different enemy sets.</summary>
    [Serializable]
    public class PartyTemplate
    {
        public string name = "Patrol";
        public float weight = 1f;
        public Vector2Int sizeRange = new Vector2Int(2, 3);
        public List<WeightedEnemy> members = new List<WeightedEnemy>();
    }

    /// <summary>Follows the doc's faction template. Zone notes, leaders and lore are still to be written.</summary>
    [CreateAssetMenu(menuName = "Overworld/Encounters/Faction", fileName = "Faction")]
    public class FactionDefinition : ScriptableObject
    {
        public string displayName = "Faction";
        [Tooltip("Zones in which they can be found (reference only; encounter eligibility lives on each zone).")]
        public List<ZoneDefinition> zonesFoundIn = new List<ZoneDefinition>();
        public string factionLeader;
        public Vector2Int levelRange = new Vector2Int(1, 3);
        public List<string> notableMembers = new List<string>();
        [Header("Behavior")]
        public bool hostileToPlayer = true;
        [Tooltip("Factions this one attacks on sight, so parties can clash.")]
        public List<FactionDefinition> hostileTo = new List<FactionDefinition>();
        [Tooltip("Optional: what members switch to when provoked (e.g. a prepared mind that notices Mind Reading).")]
        public FactionDefinition hostileVariant;
        [Header("Random encounter styles/templates")]
        public List<PartyTemplate> partyTemplates = new List<PartyTemplate>();

        public bool IsHostileTo(FactionDefinition other) => other != null && hostileTo.Contains(other);
    }
}
