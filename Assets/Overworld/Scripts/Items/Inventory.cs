using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    [Serializable]
    public class ItemStack
    {
        public ItemDefinition item;
        public int count;
    }

    public class Inventory : MonoBehaviour
    {
        public List<ItemStack> stacks = new List<ItemStack>();
        public List<ItemInstance> equipmentBag = new List<ItemInstance>();
        public event Action Changed;

        public void Add(ItemDefinition item, int count = 1)
        {
            if (item == null || count <= 0) return;
            var s = stacks.Find(x => x.item == item);
            if (s == null) stacks.Add(new ItemStack { item = item, count = count });
            else s.count += count;
            Changed?.Invoke();
        }

        public void AddEquipment(ItemInstance instance)
        {
            if (instance == null) return;
            equipmentBag.Add(instance);
            Changed?.Invoke();
        }

        public bool TryRemove(ItemDefinition item, int count = 1)
        {
            var s = stacks.Find(x => x.item == item);
            if (s == null || s.count < count) return false;
            s.count -= count;
            if (s.count == 0) stacks.Remove(s);
            Changed?.Invoke();
            return true;
        }

        public int Count(ItemDefinition item) { var s = stacks.Find(x => x.item == item); return s?.count ?? 0; }

        public ConsumableDefinition FirstConsumable(ConsumableCategory category)
        {
            foreach (var s in stacks)
                if (s.item is ConsumableDefinition c && c.category == category && s.count > 0) return c;
            return null;
        }
    }
}
