using System;
using UnityEngine;

namespace Overworld
{
    public enum MartialPage { OneHanded, TwoHanded, DualWield, Fists }

    public enum WeaponBranch
    {
        TelekineticFists,
        Sword, Rapier, Axe, Mace, Dagger,             // one-handed page
        Greatsword, Greataxe, Maul, Spear,             // two-handed page
        DualSwords, DualAxes, DualMaces, DualDaggers   // dual-wield page
    }

    [Serializable]
    public class AttackStep
    {
        public string name = "Strike";
        public float damage = 10f;
        [Tooltip("How far in front the hit box reaches, in world units (1 unit = 32 px).")]
        public float reach = 1.1f;
        public float width = 1f;
        public float windup = 0.08f;
        public float recovery = 0.18f;
        [Tooltip("Time after recovery in which the next press continues the combo.")]
        public float comboWindow = 0.35f;
        public float knockback = 3f;
        [Tooltip("Base cooldown. Usually 0 for melee; relics can override by tag.")]
        public float cooldown = 0f;
        public StatusKind appliesStatus = StatusKind.Stagger;
        public float statusDuration = 0f;
        [Tooltip("Tags pick up tag-limited bonuses and relic overrides, e.g. tk_fist, telekinesis.")]
        public string[] tags = new string[0];
    }

    /// <summary>
    /// A weapon moveset: a small light combo and a heavy combo. Foci switch forms;
    /// with a neutral Focus or none, the player's chosen default form is used (Telekinetic Fists to start).
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Weapon Form", fileName = "WeaponForm")]
    public class WeaponFormDefinition : ScriptableObject
    {
        public string displayName = "Telekinetic Fists";
        public MartialPage page = MartialPage.Fists;
        public WeaponBranch branch = WeaponBranch.TelekineticFists;
        public DamageType damageType = DamageType.Bludgeoning;
        public AttackStep[] lightCombo = { new AttackStep() };
        public AttackStep[] heavyCombo = { new AttackStep { name = "Heavy", damage = 22f, windup = 0.25f, recovery = 0.35f, knockback = 7f } };
        [Tooltip("Used in place of the heavy attack once the shield node reaches rank 3 (proposed).")]
        public AttackStep shieldSlam = new AttackStep { name = "Shield Slam", damage = 14f, windup = 0.15f, recovery = 0.3f, knockback = 8f, statusDuration = 0.6f };

        public bool AllowsShield => page == MartialPage.OneHanded;
    }
}
