using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    public abstract class ItemDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;
        public Rarity rarity = Rarity.Common;
        public int goldValue = 10;
    }

    /// <summary>A stat that grows linearly with item level (doc: a linear table sets stats by item level).</summary>
    [Serializable]
    public struct ScaledModifier
    {
        public StatModifier modifier;
        [Tooltip("Added to the value for each item level above 1.")]
        public float perItemLevel;

        public StatModifier At(int itemLevel)
        {
            var m = modifier;
            m.value += perItemLevel * Mathf.Max(0, itemLevel - 1);
            return m;
        }
    }

    /// <summary>The seven magic items (necklace, two rings, back, circlet, belt, boots) and Foci.</summary>
    [CreateAssetMenu(menuName = "Overworld/Items/Magic Item", fileName = "MagicItem")]
    public class EquipmentDefinition : ItemDefinition
    {
        public EquipSlot slot = EquipSlot.Necklace;
        public List<ScaledModifier> modifiers = new List<ScaledModifier>();
        public List<ResistanceModifier> resistances = new List<ResistanceModifier>();
        [Tooltip("Signature artifacts (e.g. Lilith's) sit above the random-drop ceiling for their slot.")]
        public bool isSignatureArtifact;
        [Tooltip("Ordinary and random gear upgrades with gold; special drops with prisms.")]
        public Currency upgradeCurrency = Currency.Gold;

        public IEnumerable<StatModifier> ModifiersAt(int itemLevel)
        {
            foreach (var s in modifiers) yield return s.At(itemLevel);
        }
    }

    /// <summary>
    /// Chosen in the tutorial. A weapon Focus switches the moveset while equipped.
    /// A neutral Focus (no weapon form) keeps the default moveset and can convert its damage type.
    /// Most Foci have no visible model on the character.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Items/Focus", fileName = "Focus")]
    public class FocusDefinition : EquipmentDefinition
    {
        [Tooltip("Leave empty for a neutral Focus.")]
        public WeaponFormDefinition weaponForm;
        public bool convertsDamageType;
        public DamageType damageType = DamageType.Fire;

        void OnValidate() { slot = EquipSlot.Focus; }
    }

    [Serializable]
    public struct TaggedStaminaCost
    {
        public string tag;
        public float cost;
    }

    /// <summary>
    /// Relics change how an ability works or impose a tradeoff.
    /// Example (doc): Shard of Overwhelming Force doubles thrown-object damage, gives Telekinetic Fist +500%,
    /// and gives the fist a fixed 4-second cooldown that Cooldown Reduction can't shorten.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Items/Relic", fileName = "Relic")]
    public class RelicDefinition : ItemDefinition
    {
        public List<StatModifier> modifiers = new List<StatModifier>();
        public List<CooldownOverride> cooldownOverrides = new List<CooldownOverride>();
        [Tooltip("Makes a tagged attack spend stamina, competing with dodges.")]
        public List<TaggedStaminaCost> staminaCosts = new List<TaggedStaminaCost>();
        public Currency upgradeCurrency = Currency.Prism;
        [Tooltip("OPEN: what a relic upgrade does. Each upgrade level adds these once more.")]
        public List<StatModifier> perUpgradeBonuses = new List<StatModifier>();
    }

    /// <summary>
    /// Generic sellable drops, e.g. "Animal Parts": animals drop these instead of specific unique parts,
    /// and vendors buy them for a little gold.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Items/Material", fileName = "Material")]
    public class MaterialItemDefinition : ItemDefinition
    {
    }

    public enum ConsumableEffect { Heal, DamageBuff, Stealth }

    /// <summary>Each category has its own shared cooldown (90 s by default), separate from the others.</summary>
    [CreateAssetMenu(menuName = "Overworld/Items/Consumable", fileName = "Consumable")]
    public class ConsumableDefinition : ItemDefinition
    {
        public ConsumableCategory category = ConsumableCategory.Health;
        public ConsumableEffect effect = ConsumableEffect.Heal;
        [Tooltip("Heal: HP. DamageBuff: +% damage. Stealth: unused.")]
        public float magnitude = 40f;
        public float duration = 0f;
    }

    /// <summary>A rolled copy of an equipment definition with its own item level.</summary>
    [Serializable]
    public class ItemInstance
    {
        public ItemDefinition definition;
        public int itemLevel = 1;
        public Rarity rarity;
        public int upgradeLevel;
        public List<StatModifier> rolledBonuses = new List<StatModifier>();

        public ItemInstance(ItemDefinition def, int level, Rarity rarity)
        {
            definition = def; itemLevel = Mathf.Max(1, level); this.rarity = rarity;
        }

        public string Label => definition == null ? "?" : $"{definition.displayName} (iLvl {itemLevel}, {rarity})";
    }
}
