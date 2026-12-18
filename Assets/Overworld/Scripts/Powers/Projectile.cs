using UnityEngine;

namespace Overworld
{
    public class Projectile : MonoBehaviour
    {
        public LayerMask wallLayers;
        public float hitRadius = 0.3f;

        Health owner;
        Vector2 velocity;
        float travelLeft;
        DamageInfo damage;
        bool pierce;
        StatusKind? status;
        float statusDuration;
        readonly System.Collections.Generic.HashSet<Health> hit = new System.Collections.Generic.HashSet<Health>();

        public void Launch(Health owner, Vector2 velocity, float range, DamageInfo damage, bool pierce, StatusKind? status, float statusDuration)
        {
            this.owner = owner; this.velocity = velocity; travelLeft = range; this.damage = damage;
            this.pierce = pierce; this.status = status; this.statusDuration = statusDuration;
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        void Update()
        {
            Vector2 step = velocity * Time.deltaTime;
            Vector2 pos = transform.position;
            if (Physics2D.CircleCast(pos, hitRadius * 0.5f, step.normalized, step.magnitude, wallLayers).collider != null)
            { Destroy(gameObject); return; }

            transform.position = pos + step;
            travelLeft -= step.magnitude;

            foreach (var h in Targeting.HostilesInRadius(owner, transform.position, hitRadius))
            {
                if (hit.Contains(h)) continue;
                hit.Add(h);
                h.TakeDamage(damage);
                if (status.HasValue) h.GetComponent<StatusEffectReceiver>()?.Apply(status.Value, statusDuration);
                if (!pierce) { Destroy(gameObject); return; }
            }
            if (travelLeft <= 0) Destroy(gameObject);
        }
    }
}
