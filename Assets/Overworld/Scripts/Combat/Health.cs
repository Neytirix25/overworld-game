using System;
using UnityEngine;

namespace Overworld
{
    /// <summary>Hit points, defenses and whose side a character is on.</summary>
    public class Health : MonoBehaviour
    {
        [SerializeField] bool isPlayer;
        [SerializeField] float maxHealthIfNoStats = 30f;
        [Tooltip("Set at spawn for enemies and NPCs. Null for the player.")]
        public FactionDefinition faction;

        CharacterStats stats;
        StatusEffectReceiver status;
        CharacterBody body;
        float current;
        float invulnerableUntil;

        /// <summary>Temporary multiplier on damage taken (Aegis and similar). 1 = normal.</summary>
        public float damageTakenMultiplier = 1f;
        public float flatArmorBonus;
        public float healthMultiplier = 1f;

        public event Action<DamageInfo, float> Damaged;
        public event Action<Health> Died;
        public event Action Healed;

        public bool IsPlayer => isPlayer;
        public bool IsDead { get; private set; }
        public float Current => current;
        public float Max => (stats != null ? stats.MaxHealth : maxHealthIfNoStats) * healthMultiplier;
        public float Fraction => Max > 0 ? current / Max : 0;

        void Awake()
        {
            stats = GetComponent<CharacterStats>();
            status = GetComponent<StatusEffectReceiver>();
            body = GetComponent<CharacterBody>();
            current = Max;
            if (stats != null) stats.Changed += ClampToMax;
        }

        void OnDestroy() { if (stats != null) stats.Changed -= ClampToMax; }

        void ClampToMax() { current = Mathf.Min(current, Max); }

        public void SetMaxHealth(float value, bool refill = true)
        {
            maxHealthIfNoStats = value;
            if (stats != null) stats.BaseMaxHealth = value;
            if (refill) current = Max;
        }

        public void ResetFull() { IsDead = false; current = Max; }

        public void SetInvulnerable(float seconds) { invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds); }
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        public float TakeDamage(DamageInfo info)
        {
            if (IsDead || IsInvulnerable || info.amount <= 0) return 0;

            float dmg = info.amount;
            if (DamageInfo.IsPhysical(info.type))
            {
                float armor = (stats != null ? stats.Armor : 0) + flatArmorBonus;
                if (status != null) armor *= 1f - status.ArmorShredPercent / 100f;
                float k = GameBalance.Get.armorConstant;
                dmg *= k / (k + Mathf.Max(0, armor));
            }
            if (stats != null) dmg *= 1f - stats.ResistancePercent(info.type) / 100f;
            dmg *= damageTakenMultiplier;
            dmg = Mathf.Max(0, dmg);

            current -= dmg;
            status?.OnDamaged();
            if (body != null && info.knockback.sqrMagnitude > 0) body.ApplyKnockback(info.knockback);
            Damaged?.Invoke(info, dmg);
            if (dmg > 0) SpriteFx.HitSpark(SpriteFx.Chest(transform));

            if (current <= 0)
            {
                current = 0;
                IsDead = true;
                Died?.Invoke(this);
            }
            return dmg;
        }

        public void Heal(float amount)
        {
            if (IsDead) return;
            current = Mathf.Min(Max, current + amount);
            Healed?.Invoke();
        }

        /// <summary>Who fights whom: the player vs hostile factions, factions vs factions they're hostile to, charm flips sides.</summary>
        public static bool AreHostile(Health a, Health b)
        {
            if (a == null || b == null || a == b || a.IsDead || b.IsDead) return false;
            bool aCharmed = a.status != null && a.status.IsCharmed;
            bool bCharmed = b.status != null && b.status.IsCharmed;
            bool aPlayerSide = a.isPlayer || aCharmed;
            bool bPlayerSide = b.isPlayer || bCharmed;
            if (aPlayerSide && bPlayerSide) return false;
            if (aPlayerSide) return b.faction == null || b.faction.hostileToPlayer || bCharmed != aCharmed;
            if (bPlayerSide) return a.faction == null || a.faction.hostileToPlayer || aCharmed != bCharmed;
            if (a.faction == null || b.faction == null || a.faction == b.faction) return false;
            return a.faction.IsHostileTo(b.faction) || b.faction.IsHostileTo(a.faction);
        }
    }
}
