using UnityEngine;

namespace Overworld
{
    /// <summary>Push (away) or Pull (toward the caster), with optional damage. Telekinesis.</summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Radial Force", fileName = "RadialForce")]
    public class RadialForceEffect : PowerEffect
    {
        public bool pull;
        public bool centeredOnCaster = true;

        public override bool Execute(PowerContext ctx)
        {
            Vector2 center = centeredOnCaster ? ctx.origin : ClampToRange(ctx);
            var targets = Targeting.HostilesInRadius(ctx.casterHealth, center, ctx.rank.radius);
            foreach (var h in targets)
            {
                Vector2 away = ((Vector2)h.transform.position - ctx.origin).normalized;
                if (away.sqrMagnitude < 0.01f) away = ctx.aimDirection;
                Vector2 push = (pull ? -away : away) * ctx.rank.force;
                if (ctx.rank.damage > 0) h.TakeDamage(ctx.Damage(ctx.rank.damage, push));
                else h.GetComponent<CharacterBody>()?.ApplyKnockback(push);
            }
            PowerFx.Ring(center, ctx.rank.radius, pull ? new Color(0.5f, 0.8f, 1f) : new Color(0.7f, 0.9f, 1f));
            return true;
        }

        public static Vector2 ClampToRange(PowerContext ctx) =>
            ctx.origin + Vector2.ClampMagnitude(ctx.aimPoint - ctx.origin, ctx.rank.range);
    }

    /// <summary>Damage in an area at the cursor, optionally shredding physical resistance (Crush, Unravel).</summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Area Damage", fileName = "AreaDamage")]
    public class AreaDamageEffect : PowerEffect
    {
        public bool shredArmor;
        public Color fxColor = new Color(1f, 0.6f, 0.9f);

        public override bool Execute(PowerContext ctx)
        {
            Vector2 center = RadialForceEffect.ClampToRange(ctx);
            foreach (var h in Targeting.HostilesInRadius(ctx.casterHealth, center, ctx.rank.radius))
            {
                if (shredArmor) h.GetComponent<StatusEffectReceiver>()?.Apply(StatusKind.ArmorShred, ctx.rank.duration, ctx.rank.magnitude);
                h.TakeDamage(ctx.Damage(ctx.rank.damage, Vector2.zero));
            }
            PowerFx.Ring(center, ctx.rank.radius, fxColor);
            return true;
        }
    }

    /// <summary>Fires a projectile toward the cursor (Mind Spike).</summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Projectile", fileName = "ProjectileEffect")]
    public class ProjectileEffect : PowerEffect
    {
        public Projectile prefab;
        public float speed = 12f;
        public bool pierce;
        public StatusKind status = StatusKind.Stagger;
        public bool appliesStatus;

        public override bool Execute(PowerContext ctx)
        {
            if (prefab == null) return false;
            var p = Instantiate(prefab, ctx.origin + ctx.aimDirection * 0.5f, Quaternion.identity);
            var dmg = ctx.Damage(ctx.rank.damage, ctx.aimDirection * 2f);
            p.Launch(ctx.casterHealth, ctx.aimDirection * speed, ctx.rank.range, dmg, pierce,
                appliesStatus ? status : (StatusKind?)null, ctx.rank.duration);
            return true;
        }
    }

    /// <summary>
    /// Applies a status to the hostile nearest the cursor, or to all in the radius (Sleep, Stagger, Charm).
    /// Mental statuses fail on mindless creatures.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Status", fileName = "StatusEffect")]
    public class StatusPowerEffect : PowerEffect
    {
        public StatusKind status = StatusKind.Sleep;
        public bool affectAllInRadius;
        public Color fxColor = new Color(0.8f, 0.6f, 1f);

        public override bool Execute(PowerContext ctx)
        {
            Vector2 center = RadialForceEffect.ClampToRange(ctx);
            if (affectAllInRadius)
            {
                foreach (var h in Targeting.HostilesInRadius(ctx.casterHealth, center, ctx.rank.radius)) Hit(ctx, h);
            }
            else
            {
                var h = Targeting.NearestHostile(ctx.casterHealth, center, ctx.rank.radius);
                if (h == null) return false;
                Hit(ctx, h);
            }
            PowerFx.Ring(center, ctx.rank.radius, fxColor);
            return true;
        }

        void Hit(PowerContext ctx, Health h)
        {
            var r = h.GetComponent<StatusEffectReceiver>();
            bool applied = r == null || r.Apply(status, ctx.rank.duration);
            if (!applied) { PowerFx.Text(h.transform.position, "Immune"); return; }
            if (ctx.rank.damage > 0 && status != StatusKind.Sleep) h.TakeDamage(ctx.Damage(ctx.rank.damage, Vector2.zero));
        }
    }

    /// <summary>Short-range blink toward the cursor that stops at walls (Astral Shaping: Teleport).</summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Teleport", fileName = "Teleport")]
    public class TeleportEffect : PowerEffect
    {
        public LayerMask blockingLayers;
        public float invulnerability = 0.2f;

        public override bool Execute(PowerContext ctx)
        {
            Vector2 start = ctx.caster.transform.position;
            Vector2 dir = ctx.aimDirection;
            float dist = Mathf.Min(ctx.rank.range, Vector2.Distance(ctx.origin, ctx.aimPoint));
            var hit = Physics2D.CircleCast(start, 0.3f, dir, dist, blockingLayers);
            if (hit.collider != null) dist = Mathf.Max(0, hit.distance - 0.1f);
            if (dist < 0.3f) return false;
            PowerFx.Ring(start, 0.6f, new Color(0.6f, 0.4f, 1f));
            ctx.body.Rigidbody.position = start + dir * dist;
            ctx.caster.transform.position = start + dir * dist;
            ctx.casterHealth.SetInvulnerable(invulnerability);
            PowerFx.Ring(start + dir * dist, 0.6f, new Color(0.6f, 0.4f, 1f));
            return true;
        }
    }

    /// <summary>A telekinetic barrier: take less damage for a while (Aegis). magnitude = % reduction.</summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Effects/Aegis", fileName = "Aegis")]
    public class AegisEffect : PowerEffect
    {
        public override bool Execute(PowerContext ctx)
        {
            var runner = ctx.caster.GetComponent<MonoBehaviour>();
            if (runner == null) return false;
            runner.StartCoroutine(Run(ctx.casterHealth, ctx.rank.magnitude, ctx.rank.duration));
            PowerFx.Ring(ctx.origin, 0.8f, new Color(0.6f, 1f, 0.9f));
            return true;
        }

        static System.Collections.IEnumerator Run(Health h, float percent, float duration)
        {
            float mult = 1f - Mathf.Clamp01(percent / 100f);
            h.damageTakenMultiplier *= mult;
            yield return new WaitForSeconds(duration);
            h.damageTakenMultiplier /= mult;
        }
    }
}
