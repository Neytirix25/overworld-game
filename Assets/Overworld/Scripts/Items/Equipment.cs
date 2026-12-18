using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Focus, seven magic items and up to three relic slots. Relic slots 2 and 3 open through quests
    /// and stay hidden until earned (the HUD only draws unlocked slots).
    /// </summary>
    [RequireComponent(typeof(CharacterStats))]
    public class Equipment : MonoBehaviour
    {
        public const int MaxRelicSlots = 3;

        [SerializeField, Range(1, MaxRelicSlots)] int unlockedRelicSlots = 1;
        [SerializeField] FocusDefinition startingFocus;
        [SerializeField] List<RelicDefinition> startingRelics = new List<RelicDefinition>();

        CharacterStats stats;
        readonly Dictionary<EquipSlot, ItemInstance> slots = new Dictionary<EquipSlot, ItemInstance>();
        readonly ItemInstance[] relics = new ItemInstance[MaxRelicSlots];
        readonly object[] relicKeys = { new object(), new object(), new object() };

        public event Action Changed;
        public int UnlockedRelicSlots => unlockedRelicSlots;

        void Awake() { stats = GetComponent<CharacterStats>(); }

        void Start()
        {
            if (startingFocus != null) Equip(new ItemInstance(startingFocus, 1, startingFocus.rarity));
            for (int i = 0; i < startingRelics.Count && i < unlockedRelicSlots; i++)
                if (startingRelics[i] != null) EquipRelic(new ItemInstance(startingRelics[i], 1, Rarity.Artifact), i);
        }

        public FocusDefinition Focus => slots.TryGetValue(EquipSlot.Focus, out var f) ? f?.definition as FocusDefinition : null;
        public ItemInstance Get(EquipSlot slot) => slots.TryGetValue(slot, out var i) ? i : null;
        public ItemInstance GetRelic(int index) => index >= 0 && index < unlockedRelicSlots ? relics[index] : null;

        public void UnlockRelicSlot() { unlockedRelicSlots = Mathf.Min(MaxRelicSlots, unlockedRelicSlots + 1); Changed?.Invoke(); }

        /// <summary>Equips into the definition's slot (rings fill ring 1, then ring 2). Returns what was replaced.</summary>
        public ItemInstance Equip(ItemInstance item)
        {
            if (!(item?.definition is EquipmentDefinition def)) return null;
            EquipSlot slot = def.slot;
            if (slot == EquipSlot.Ring1 || slot == EquipSlot.Ring2)
                slot = Get(EquipSlot.Ring1) == null ? EquipSlot.Ring1 : (Get(EquipSlot.Ring2) == null ? EquipSlot.Ring2 : EquipSlot.Ring1);

            slots.TryGetValue(slot, out var previous);
            slots[slot] = item;
            var mods = new List<StatModifier>(def.ModifiersAt(item.itemLevel + item.upgradeLevel));
            mods.AddRange(item.rolledBonuses);
            stats.SetSource(SlotKey(slot), mods, def.resistances);
            Changed?.Invoke();
            return previous;
        }

        /// <summary>Re-applies an item's stats after an upgrade.</summary>
        public void Reapply(ItemInstance item)
        {
            foreach (var kv in slots)
                if (kv.Value == item && item.definition is EquipmentDefinition def)
                {
                    var mods = new List<StatModifier>(def.ModifiersAt(item.itemLevel + item.upgradeLevel));
                    mods.AddRange(item.rolledBonuses);
                    stats.SetSource(SlotKey(kv.Key), mods, def.resistances);
                    Changed?.Invoke();
                    return;
                }
            for (int i = 0; i < MaxRelicSlots; i++)
                if (relics[i] == item) { relics[i] = null; EquipRelic(item, i); return; }
        }

        public IEnumerable<ItemInstance> AllEquipped()
        {
            foreach (var kv in slots) if (kv.Value != null) yield return kv.Value;
            for (int i = 0; i < unlockedRelicSlots; i++) if (relics[i] != null) yield return relics[i];
        }

        public ItemInstance Unequip(EquipSlot slot)
        {
            if (!slots.TryGetValue(slot, out var item)) return null;
            slots.Remove(slot);
            stats.RemoveSource(SlotKey(slot));
            Changed?.Invoke();
            return item;
        }

        public ItemInstance EquipRelic(ItemInstance relic, int index)
        {
            if (index < 0 || index >= unlockedRelicSlots || !(relic?.definition is RelicDefinition def)) return null;
            var previous = relics[index];
            relics[index] = relic;
            var mods = new List<StatModifier>(def.modifiers);
            for (int u = 0; u < relic.upgradeLevel; u++) mods.AddRange(def.perUpgradeBonuses);
            stats.SetSource(relicKeys[index], mods, null, def.cooldownOverrides);
            Changed?.Invoke();
            return previous;
        }

        public ItemInstance UnequipRelic(int index)
        {
            if (index < 0 || index >= MaxRelicSlots || relics[index] == null) return null;
            var r = relics[index];
            relics[index] = null;
            stats.RemoveSource(relicKeys[index]);
            Changed?.Invoke();
            return r;
        }

        /// <summary>Stamina a relic attaches to a tagged attack (0 by default: attacks are free).</summary>
        public float AttackStaminaCost(IList<string> tags)
        {
            if (tags == null) return 0;
            float cost = 0;
            for (int i = 0; i < unlockedRelicSlots; i++)
            {
                if (!(relics[i]?.definition is RelicDefinition def)) continue;
                foreach (var c in def.staminaCosts)
                    for (int t = 0; t < tags.Count; t++) if (tags[t] == c.tag) cost += c.cost;
            }
            return cost;
        }

        readonly Dictionary<EquipSlot, object> slotKeys = new Dictionary<EquipSlot, object>();
        object SlotKey(EquipSlot s)
        {
            if (!slotKeys.TryGetValue(s, out var k)) { k = new object(); slotKeys[s] = k; }
            return k;
        }
    }
}
