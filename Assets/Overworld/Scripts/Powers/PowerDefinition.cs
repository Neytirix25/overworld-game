using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>Numbers for one rank. Higher ranks can raise damage, duration, area or valid targets.</summary>
    [Serializable]
    public class PowerRank
    {
        public float cooldown = 6f;
        public float damage = 15f;
        public float radius = 2f;
        public float range = 6f;
        public float duration = 2f;
        public float force = 8f;
        [Tooltip("Effect-specific: armor shred %, damage reduction %, max target size...")]
        public float magnitude = 0f;
    }

    /// <summary>
    /// A combat power for slots 1-4 or the ultimate. How many ranks each power has, and how ranks
    /// split between level requirements, discoveries and talent points, is OPEN: just add or remove ranks.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Power", fileName = "Power")]
    public class PowerDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        public Discipline discipline;
        [TextArea] public string description;
        public Sprite icon;
        public bool isUltimate;
        public PowerEffect effect;
        public DamageType damageType = DamageType.Force;
        public PowerRank[] ranks = { new PowerRank() };
        public string[] extraTags = new string[0];

        public PowerRank Rank(int rank) => ranks[Mathf.Clamp(rank - 1, 0, ranks.Length - 1)];
        public int MaxRank => ranks.Length;

        List<string> tagCache;
        /// <summary>Discipline tag (e.g. "telepathy") plus extra tags, for tag-limited bonuses.</summary>
        public IList<string> Tags
        {
            get
            {
                if (tagCache == null)
                {
                    tagCache = new List<string> { DisciplineTag(discipline), "power" };
                    if (extraTags != null) tagCache.AddRange(extraTags);
                }
                return tagCache;
            }
        }

        public static string DisciplineTag(Discipline d)
        {
            switch (d)
            {
                case Discipline.Telekinesis: return "telekinesis";
                case Discipline.Telepathy: return "telepathy";
                case Discipline.Biokinesis: return "biokinesis";
                case Discipline.AstralShaping: return "astral_shaping";
                default: return "martial";
            }
        }

        void OnValidate() { tagCache = null; }
    }

    public struct PowerContext
    {
        public GameObject caster;
        public Health casterHealth;
        public CharacterBody body;
        public Vector2 origin;
        public Vector2 aimPoint;
        public Vector2 aimDirection;
        public PowerDefinition power;
        public PowerRank rank;

        public DamageInfo Damage(float baseDamage, Vector2 knockback) =>
            DamageCalculator.Build(caster, baseDamage, power.damageType, power.Tags, knockback);
    }

    /// <summary>What a power does. Effects are assets, so one effect can serve several powers with different numbers.</summary>
    public abstract class PowerEffect : ScriptableObject
    {
        /// <returns>True if the power fired (and should go on cooldown).</returns>
        public abstract bool Execute(PowerContext ctx);
    }
}
