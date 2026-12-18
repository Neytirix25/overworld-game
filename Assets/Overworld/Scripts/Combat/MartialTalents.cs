using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// The parts of Martial Psionics the doc already fixes: separate talent points, a default form
    /// chosen per branch side node, and the one-handed page's three-rank shield node.
    /// The remaining weapon talents and the rate of earning martial points are OPEN.
    /// </summary>
    [RequireComponent(typeof(CharacterStats))]
    public class MartialTalents : MonoBehaviour
    {
        public WeaponFormDefinition defaultForm;
        public List<WeaponFormDefinition> unlockedDefaults = new List<WeaponFormDefinition>();
        public int martialPoints;
        [Range(0, 3)] public int shieldRank;

        [Header("Shield node values (OPEN: exact bonuses)")]
        public float shieldArmorRank1 = 15f;
        public float shieldAttackSpeedPenaltyPercent = -10f;
        public float shieldExtraArmorRank3 = 5f;

        CharacterStats stats;
        WeaponFormDefinition lastForm;

        void Awake() { stats = GetComponent<CharacterStats>(); }

        public bool ShieldSlamUnlocked => shieldRank >= 3;

        public bool TrySetDefault(WeaponFormDefinition form)
        {
            if (form == null || (!unlockedDefaults.Contains(form) && form.branch != WeaponBranch.TelekineticFists)) return false;
            defaultForm = form;
            return true;
        }

        /// <summary>Called when the active form changes so shield bonuses only apply to one-handed weapons.</summary>
        public void RefreshFor(WeaponFormDefinition activeForm)
        {
            lastForm = activeForm;
            if (activeForm == null || !activeForm.AllowsShield || shieldRank <= 0) { stats.RemoveSource(this); return; }
            var mods = new List<StatModifier> { new StatModifier(StatType.Armor, ModifierKind.Flat, shieldArmorRank1) };
            if (shieldRank == 1) mods.Add(new StatModifier(StatType.AttackSpeed, ModifierKind.AdditivePercent, shieldAttackSpeedPenaltyPercent));
            if (shieldRank >= 3) mods.Add(new StatModifier(StatType.Armor, ModifierKind.Flat, shieldExtraArmorRank3));
            stats.SetSource(this, mods);
        }

        public void SetShieldRank(int rank) { shieldRank = Mathf.Clamp(rank, 0, 3); RefreshFor(lastForm); }
    }
}
