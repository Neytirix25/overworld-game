using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Stat buckets for a character. Final value = (base + flat) * (1 + sum of percents) * product of separate multipliers.
    /// Level-up picks feed the percent bucket at the full +1% of base each (Health, Stamina, Damage),
    /// while Cooldown Reduction and Critical Chance diminish past a threshold and stop at a hard cap.
    /// </summary>
    public class CharacterStats : MonoBehaviour
    {
        [SerializeField] float baseMaxHealth = 100f;
        [SerializeField] float baseArmor = 0f;
        [SerializeField] float maxResistancePercent = 75f;

        readonly Dictionary<object, List<StatModifier>> modsBySource = new Dictionary<object, List<StatModifier>>();
        readonly Dictionary<object, List<ResistanceModifier>> resistBySource = new Dictionary<object, List<ResistanceModifier>>();
        readonly Dictionary<object, List<CooldownOverride>> cdOverridesBySource = new Dictionary<object, List<CooldownOverride>>();
        readonly Dictionary<StatType, int> levelPicks = new Dictionary<StatType, int>();

        public event Action Changed;

        public float BaseMaxHealth { get => baseMaxHealth; set { baseMaxHealth = value; Changed?.Invoke(); } }

        // ---------- sources ----------
        public void SetSource(object source, IEnumerable<StatModifier> mods,
            IEnumerable<ResistanceModifier> resists = null, IEnumerable<CooldownOverride> overrides = null)
        {
            modsBySource[source] = mods != null ? new List<StatModifier>(mods) : new List<StatModifier>();
            resistBySource[source] = resists != null ? new List<ResistanceModifier>(resists) : new List<ResistanceModifier>();
            cdOverridesBySource[source] = overrides != null ? new List<CooldownOverride>(overrides) : new List<CooldownOverride>();
            Changed?.Invoke();
        }

        public void RemoveSource(object source)
        {
            bool any = modsBySource.Remove(source) | resistBySource.Remove(source) | cdOverridesBySource.Remove(source);
            if (any) Changed?.Invoke();
        }

        public void AddLevelPick(StatType stat)
        {
            levelPicks.TryGetValue(stat, out int n);
            levelPicks[stat] = n + 1;
            Changed?.Invoke();
        }

        public int LevelPicks(StatType stat) => levelPicks.TryGetValue(stat, out int n) ? n : 0;

        // ---------- queries ----------
        static bool TagMatches(string modTag, IList<string> tags)
        {
            if (string.IsNullOrEmpty(modTag)) return true;
            if (tags == null) return false;
            for (int i = 0; i < tags.Count; i++) if (tags[i] == modTag) return true;
            return false;
        }

        public float PercentBonus(StatType stat, IList<string> tags = null)
        {
            float pct = LevelPicks(stat) * GameBalance.Get.percentPerLevelPick;
            foreach (var list in modsBySource.Values)
                foreach (var m in list)
                    if (m.stat == stat && m.kind == ModifierKind.AdditivePercent && TagMatches(m.tag, tags)) pct += m.value;
            return pct;
        }

        public float SeparateMultiplier(StatType stat, IList<string> tags = null)
        {
            float mult = 1f;
            foreach (var list in modsBySource.Values)
                foreach (var m in list)
                    if (m.stat == stat && m.kind == ModifierKind.Multiplier && TagMatches(m.tag, tags)) mult *= m.value;
            return mult;
        }

        public float Flat(StatType stat, IList<string> tags = null)
        {
            float f = 0f;
            foreach (var list in modsBySource.Values)
                foreach (var m in list)
                    if (m.stat == stat && m.kind == ModifierKind.Flat && TagMatches(m.tag, tags)) f += m.value;
            return f;
        }

        public float Final(StatType stat, float baseValue, IList<string> tags = null)
            => (baseValue + Flat(stat, tags)) * (1f + PercentBonus(stat, tags) / 100f) * SeparateMultiplier(stat, tags);

        public float MaxHealth => Final(StatType.MaxHealth, baseMaxHealth);
        public float MaxStamina => Final(StatType.MaxStamina, GameBalance.Get.baseStamina);
        public float Armor => Final(StatType.Armor, baseArmor);
        public float MoveSpeedMultiplier => Final(StatType.MoveSpeed, 1f);
        public float AttackSpeedMultiplier => Mathf.Max(0.1f, Final(StatType.AttackSpeed, 1f));

        /// <summary>Multiply a base hit by this. Tags pick up tag-limited bonuses such as "throw".</summary>
        public float DamageMultiplier(IList<string> tags = null)
            => (1f + PercentBonus(StatType.Damage, tags) / 100f) * SeparateMultiplier(StatType.Damage, tags);

        static float Diminish(float raw, float threshold, float efficiency, float cap)
        {
            float v = raw <= threshold ? raw : threshold + (raw - threshold) * efficiency;
            return Mathf.Min(v, cap);
        }

        public float CooldownReductionPercent
        {
            get
            {
                var b = GameBalance.Get;
                return Diminish(PercentBonus(StatType.CooldownReduction), b.cdrThreshold, b.cdrEfficiencyPastThreshold, b.cdrHardCap);
            }
        }

        public float CritChancePercent
        {
            get
            {
                var b = GameBalance.Get;
                return Diminish(b.baseCritChancePercent + PercentBonus(StatType.CritChance), b.critThreshold, b.critEfficiencyPastThreshold, b.critHardCap);
            }
        }

        /// <summary>Applies Cooldown Reduction and any relic override for the given tags.</summary>
        public float ModifiedCooldown(float baseCooldown, IList<string> tags = null)
        {
            foreach (var list in cdOverridesBySource.Values)
                foreach (var o in list)
                    if (TagMatches(o.tag, tags) && !string.IsNullOrEmpty(o.tag))
                        return o.ignoresCooldownReduction ? o.cooldownSeconds : o.cooldownSeconds * (1f - CooldownReductionPercent / 100f);
            return baseCooldown * (1f - CooldownReductionPercent / 100f);
        }

        public float ResistancePercent(DamageType type)
        {
            float r = 0f;
            foreach (var list in resistBySource.Values)
                foreach (var m in list)
                    if (m.type == type) r += m.percent;
            return Mathf.Clamp(r, -100f, maxResistancePercent);
        }

        /// <summary>Rolls a crit and returns the multiplier to apply (1 when no crit).</summary>
        public float RollCrit(out bool isCrit)
        {
            isCrit = UnityEngine.Random.value * 100f < CritChancePercent;
            return isCrit ? GameBalance.Get.critDamageMultiplier : 1f;
        }
    }
}
