using System;
using UnityEngine;

namespace Overworld
{
    public enum StatType
    {
        MaxHealth, MaxStamina, Damage, CooldownReduction, CritChance, Armor, AttackSpeed, MoveSpeed
    }

    public enum ModifierKind
    {
        /// <summary>Adds percent points to the stat's bucket. All of these add together (doc: 100% + 20% + 70% = 190%).</summary>
        AdditivePercent,
        /// <summary>An explicitly separate multiplier, meant mainly for Foci and relics (doc: x1.5 turns 190 into 285).</summary>
        Multiplier,
        /// <summary>Adds to the base value before percentages.</summary>
        Flat
    }

    /// <summary>
    /// One stat change. A tag limits it to attacks or powers carrying that tag
    /// ("throw", "tk_fist", "telepathy", "telekinesis"...). An empty tag applies to everything.
    /// </summary>
    [Serializable]
    public struct StatModifier
    {
        public StatType stat;
        public ModifierKind kind;
        public float value;
        public string tag;

        public StatModifier(StatType stat, ModifierKind kind, float value, string tag = "")
        {
            this.stat = stat; this.kind = kind; this.value = value; this.tag = tag;
        }
    }

    [Serializable]
    public struct ResistanceModifier
    {
        public DamageType type;
        [Tooltip("Percent of that damage type ignored.")]
        public float percent;
    }

    /// <summary>A relic or talent that replaces an attack's cooldown, e.g. TK Fist's fixed 4 seconds.</summary>
    [Serializable]
    public struct CooldownOverride
    {
        public string tag;
        public float cooldownSeconds;
        [Tooltip("When on, Cooldown Reduction can't shorten it.")]
        public bool ignoresCooldownReduction;
    }
}
