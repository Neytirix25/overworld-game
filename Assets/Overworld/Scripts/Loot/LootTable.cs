using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    [Serializable]
    public class WeightedItem
    {
        public EquipmentDefinition item;
        public float weight = 1f;
    }

    /// <summary>
    /// What a creature, chest or barrier drops. Predetermined rewards go in guaranteed items;
    /// random equipment rolls a rarity, then an item level from the source's level, capped by the ceiling.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Loot Table", fileName = "LootTable")]
    public class LootTable : ScriptableObject
    {
        public Vector2Int goldRange = new Vector2Int(3, 10);
        [Range(0, 1)] public float prismChance = 0.05f;
        public Vector2Int prismRange = new Vector2Int(1, 1);
        [Range(0, 1)] public float equipmentChance = 0.15f;
        public List<WeightedItem> randomEquipment = new List<WeightedItem>();
        public List<ItemDefinition> guaranteedItems = new List<ItemDefinition>();
        [Tooltip("OPEN: per-source ceiling. 0 = use GameBalance.randomDropItemLevelCeiling.")]
        public int itemLevelCeiling;
    }

    public class LootRoll
    {
        public int gold;
        public int prisms;
        public List<ItemInstance> equipment = new List<ItemInstance>();
        public List<ItemDefinition> items = new List<ItemDefinition>();
        public bool IsEmpty => gold == 0 && prisms == 0 && equipment.Count == 0 && items.Count == 0;
    }

    public static class LootGenerator
    {
        public static Rarity RollRarity()
        {
            var w = GameBalance.Get.rarityWeights;
            float total = 0;
            for (int i = 0; i < w.Length; i++) total += w[i];
            float r = UnityEngine.Random.value * total;
            for (int i = 0; i < w.Length; i++) { r -= w[i]; if (r <= 0) return (Rarity)i; }
            return Rarity.Common;
        }

        /// <summary>Item level from the source's level and rarity, limited by the source ceiling.</summary>
        public static int ItemLevelFor(int sourceLevel, Rarity rarity, int ceiling)
        {
            var b = GameBalance.Get;
            int offset = (int)rarity < b.itemLevelOffsetByRarity.Length ? b.itemLevelOffsetByRarity[(int)rarity] : 0;
            int cap = ceiling > 0 ? Mathf.Min(ceiling, b.randomDropItemLevelCeiling) : b.randomDropItemLevelCeiling;
            return Mathf.Clamp(sourceLevel + offset, 1, cap);
        }

        public static LootRoll Roll(LootTable table, int sourceLevel)
        {
            var roll = new LootRoll();
            if (table == null) return roll;
            roll.gold = UnityEngine.Random.Range(table.goldRange.x, table.goldRange.y + 1);
            if (UnityEngine.Random.value < table.prismChance)
                roll.prisms = UnityEngine.Random.Range(table.prismRange.x, table.prismRange.y + 1);
            roll.items.AddRange(table.guaranteedItems);

            if (table.randomEquipment.Count > 0 && UnityEngine.Random.value < table.equipmentChance)
            {
                float total = 0;
                foreach (var w in table.randomEquipment) total += w.weight;
                float r = UnityEngine.Random.value * total;
                foreach (var w in table.randomEquipment)
                {
                    r -= w.weight;
                    if (r > 0 || w.item == null) continue;
                    var rarity = RollRarity();
                    if (rarity == Rarity.Artifact) rarity = Rarity.Rare; // artifacts are never random
                    roll.equipment.Add(new ItemInstance(w.item, ItemLevelFor(sourceLevel, rarity, table.itemLevelCeiling), rarity));
                    break;
                }
            }
            return roll;
        }
    }

    public static class LootDropper
    {
        public static void Drop(LootTable table, int level, Vector2 at)
        {
            var roll = LootGenerator.Roll(table, level);
            if (roll.IsEmpty) return;
            var db = GameDatabase.Get;
            if (db == null || db.lootBagPrefab == null) return;
            var bag = UnityEngine.Object.Instantiate(db.lootBagPrefab, at, Quaternion.identity);
            bag.contents = roll;
        }
    }
}
