using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>Four equipped combat powers (keys 1-4) and an ultimate (key 5), with cooldowns.</summary>
    public class AbilityLoadout : MonoBehaviour
    {
        public const int Slots = 4;

        public PowerDefinition[] equipped = new PowerDefinition[Slots];
        public PowerDefinition ultimate;
        [Tooltip("Powers the player knows and at which rank.")]
        public List<KnownPower> known = new List<KnownPower>();

        [System.Serializable]
        public class KnownPower { public PowerDefinition power; public int rank = 1; }

        readonly Dictionary<PowerDefinition, float> readyAt = new Dictionary<PowerDefinition, float>();
        CharacterStats stats;
        Health health;
        CharacterBody body;
        DirectionalSpriteAnimator anim;

        void Awake()
        {
            stats = GetComponent<CharacterStats>();
            health = GetComponent<Health>();
            body = GetComponent<CharacterBody>();
            anim = GetComponentInChildren<DirectionalSpriteAnimator>();
            foreach (var p in equipped) EnsureKnown(p);
            EnsureKnown(ultimate);
        }

        void EnsureKnown(PowerDefinition p) { if (p != null && RankOf(p) == 0) known.Add(new KnownPower { power = p, rank = 1 }); }

        public int RankOf(PowerDefinition p)
        {
            foreach (var k in known) if (k.power == p) return k.rank;
            return 0;
        }

        public void Learn(PowerDefinition p, int rank)
        {
            foreach (var k in known) if (k.power == p) { k.rank = Mathf.Max(k.rank, rank); return; }
            known.Add(new KnownPower { power = p, rank = rank });
        }

        /// <summary>Makes every power ready now (training yard test menu).</summary>
        public void ResetCooldowns() { readyAt.Clear(); }

        public float CooldownRemaining(PowerDefinition p) => p != null && readyAt.TryGetValue(p, out var t) ? Mathf.Max(0, t - Time.time) : 0;

        public bool TryCastSlot(int slot, Vector2 aimPoint) => slot >= 0 && slot < Slots && TryCast(equipped[slot], aimPoint);
        public bool TryCastUltimate(Vector2 aimPoint) => TryCast(ultimate, aimPoint);

        public bool TryCast(PowerDefinition p, Vector2 aimPoint)
        {
            if (p == null || p.effect == null || CooldownRemaining(p) > 0) return false;
            int rank = RankOf(p);
            if (rank <= 0) return false;
            var r = p.Rank(rank);
            Vector2 origin = Targeting.BodyCenter(transform);
            Vector2 dir = aimPoint - origin;
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : body.FacingVector;
            body.FaceToward(dir);

            var ctx = new PowerContext
            {
                caster = gameObject, casterHealth = health, body = body, origin = origin,
                aimPoint = aimPoint, aimDirection = dir, power = p, rank = r
            };
            if (!p.effect.Execute(ctx)) return false;
            readyAt[p] = Time.time + (stats != null ? stats.ModifiedCooldown(r.cooldown, p.Tags) : r.cooldown);
            if (anim != null) anim.PlayOneShot(AnimState.Cast, 0.35f);   // visual only: how long the cast animation plays
            SpriteFx.PsionicCast(SpriteFx.Chest(transform) + dir * 0.5f, dir);
            return true;
        }
    }
}
