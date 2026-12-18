using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    public struct DamageInfo
    {
        public float amount;
        public DamageType type;
        public GameObject source;
        public bool isCrit;
        public Vector2 knockback;
        public IList<string> tags;

        public static bool IsPhysical(DamageType t) =>
            t == DamageType.Bludgeoning || t == DamageType.Slashing || t == DamageType.Piercing || t == DamageType.Force;
    }

    /// <summary>Builds outgoing damage from an attacker's stats, so every attack uses the same rules.</summary>
    public static class DamageCalculator
    {
        public static DamageInfo Build(GameObject attacker, float baseDamage, DamageType type, IList<string> tags, Vector2 knockback)
        {
            float amount = baseDamage;
            bool crit = false;
            var stats = attacker != null ? attacker.GetComponent<CharacterStats>() : null;
            if (stats != null)
            {
                amount *= stats.DamageMultiplier(tags);
                amount *= stats.RollCrit(out crit);
            }
            // The player hits harder on the Astral Plane.
            var health = attacker != null ? attacker.GetComponent<Health>() : null;
            if (health != null && health.IsPlayer && PlaneManager.CurrentPlane == WorldPlane.Astral)
                amount *= GameBalance.Get.astralPlayerDamageMultiplier;

            return new DamageInfo { amount = amount, type = type, source = attacker, isCrit = crit, knockback = knockback, tags = tags };
        }
    }
}
