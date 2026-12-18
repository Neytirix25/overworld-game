using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Anything telekinesis can lift: crates, carts and creatures. Thrown damage depends on the
    /// object's size and the player's TK rank. Grabbing a creature does not stun it, so a held boss can still hit you.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Liftable : MonoBehaviour
    {
        [Tooltip("Compared with the TK rank's lifting limit.")]
        public float weight = 1f;
        [Tooltip("Size used for thrown damage (crate ~1, cart ~3).")]
        public float size = 1f;
        public bool breaksOnImpact;
        [Tooltip("Thrown creatures take this fraction of the impact damage themselves.")]
        public float selfDamageFraction = 1f;

        Rigidbody2D rb;
        CharacterBody body;
        Health health;
        RigidbodyConstraints2D idleConstraints;
        float regrabReadyAt;

        enum State { Idle, Held, Thrown }
        State state;
        Health thrower;
        DamageInfo impact;
        float flightEnds;

        public bool IsCreature => health != null;
        public bool IsHeld => state == State.Held;
        public Health Health => health;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            body = GetComponent<CharacterBody>();
            health = GetComponent<Health>();
            rb.gravityScale = 0;
            if (!IsCreature)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
                rb.linearDamping = 8f;
            }
            idleConstraints = IsCreature ? RigidbodyConstraints2D.FreezeRotation : rb.constraints;
        }

        public bool CanBeGrabbed => state == State.Idle && Time.time >= regrabReadyAt && (health == null || !health.IsDead);

        public void BeginHold()
        {
            state = State.Held;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            if (body != null) body.IsHeld = true;
            if (IsCreature) regrabReadyAt = float.MaxValue;
        }

        /// <summary>Moves the held object toward the hold point (called by TelekinesisGrab every physics step).</summary>
        public void DriveTo(Vector2 point, float followSpeed)
        {
            Vector2 delta = point - rb.position;
            rb.linearVelocity = delta * followSpeed;
        }

        public void Throw(Health by, Vector2 velocity, DamageInfo damage, float maxFlightTime)
        {
            state = State.Thrown;
            thrower = by;
            impact = damage;
            rb.linearVelocity = velocity;
            flightEnds = Time.time + maxFlightTime;
        }

        public void Drop() { EndFlight(); }

        void EndFlight()
        {
            state = State.Idle;
            rb.linearVelocity = Vector2.zero;
            rb.constraints = idleConstraints;
            if (body != null) body.IsHeld = false;
            if (IsCreature) regrabReadyAt = Time.time + GameBalance.Get.creatureRegrabCooldown;
        }

        void FixedUpdate()
        {
            if (state != State.Thrown) return;
            foreach (var h in Targeting.HostilesInRadius(thrower, rb.position + Vector2.up * 0.4f, 0.6f))
            {
                if (h == health) continue;
                Impact(h);
                return;
            }
            if (Time.time >= flightEnds) EndFlight();
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            if (state != State.Thrown) return;
            var h = c.collider.GetComponentInParent<Health>();
            if (h != null && h != health && Health.AreHostile(thrower, h)) { Impact(h); return; }
            if (h == null) Impact(null); // hit a wall or prop
        }

        void Impact(Health target)
        {
            if (target != null) target.TakeDamage(impact);
            if (IsCreature)
            {
                var self = impact;
                self.amount *= selfDamageFraction;
                health.TakeDamage(self);
            }
            EndFlight();
            if (breaksOnImpact && !IsCreature)
            {
                PowerFx.Ring(transform.position, 0.5f, new Color(0.8f, 0.6f, 0.3f));
                Destroy(gameObject);
            }
        }
    }
}
