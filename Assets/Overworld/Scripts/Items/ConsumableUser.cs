using System.Collections;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Drinking an HP potion puts only Health items on the 90-second cooldown;
    /// Combat and Utility consumables stay ready.
    /// </summary>
    [RequireComponent(typeof(Inventory))]
    public class ConsumableUser : MonoBehaviour
    {
        readonly float[] readyAt = new float[3];
        Inventory inventory;
        Health health;
        CharacterStats stats;

        /// <summary>While true, enemies don't notice the player.</summary>
        public bool IsStealthed => Time.time < stealthUntil;
        float stealthUntil;

        void Awake()
        {
            inventory = GetComponent<Inventory>();
            health = GetComponent<Health>();
            stats = GetComponent<CharacterStats>();
        }

        /// <summary>Makes every consumable ready now (training yard test menu).</summary>
        public void ResetCooldowns() { for (int i = 0; i < readyAt.Length; i++) readyAt[i] = 0; }

        public float CooldownRemaining(ConsumableCategory c) => Mathf.Max(0, readyAt[(int)c] - Time.time);

        public bool TryUse(ConsumableCategory category)
        {
            if (CooldownRemaining(category) > 0) return false;
            var item = inventory.FirstConsumable(category);
            if (item == null || !inventory.TryRemove(item)) return false;
            readyAt[(int)category] = Time.time + GameBalance.Get.consumableCategoryCooldown;
            Apply(item);
            return true;
        }

        void Apply(ConsumableDefinition item)
        {
            switch (item.effect)
            {
                case ConsumableEffect.Heal:
                    health?.Heal(item.magnitude);
                    break;
                case ConsumableEffect.DamageBuff:
                    if (stats != null) StartCoroutine(TimedBuff(item));
                    break;
                case ConsumableEffect.Stealth:
                    stealthUntil = Time.time + item.duration;
                    break;
            }
        }

        IEnumerator TimedBuff(ConsumableDefinition item)
        {
            var key = new object();
            stats.SetSource(key, new[] { new StatModifier(StatType.Damage, ModifierKind.AdditivePercent, item.magnitude) });
            yield return new WaitForSeconds(item.duration);
            stats.RemoveSource(key);
        }
    }
}
