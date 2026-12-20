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
        [Tooltip("Lowest Telekinesis rank that can lift this, whatever its weight (1 = any rank).")]
        [Range(1, 6)] public int minRank = 1;
        [Tooltip("Bolted or strapped down: can't be lifted at any rank. Give its art visible brackets or straps.")]
        public bool secured;
        [Tooltip("Hits it survives when thrown before it breaks. 0 = never breaks (breaksOnImpact still breaks it on the first hit).")]
        public int durability;
        [Tooltip("How far the sprite rises while held, in tiles. The shadow stays on the ground.")]
        public float liftHeight = 0.35f;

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

        int hitsTaken;
        Collider2D col;
        Transform visual;
        Vector3 visualRest;
        Vector2 lastClearSpot;
        static readonly System.Collections.Generic.List<Collider2D> overlaps = new System.Collections.Generic.List<Collider2D>();

        public bool IsCreature => health != null;
        public bool IsHeld => state == State.Held;
        public Health Health => health;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            body = GetComponent<CharacterBody>();
            health = GetComponent<Health>();
            col = GetComponent<Collider2D>();
            var sprite = transform.Find("Sprite");
            if (sprite != null) { visual = sprite; visualRest = sprite.localPosition; }
            rb.gravityScale = 0;
            if (!IsCreature)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
                rb.linearDamping = 8f;
            }
            idleConstraints = IsCreature ? RigidbodyConstraints2D.FreezeRotation : rb.constraints;
        }

        public bool CanBeGrabbed => state == State.Idle && Time.time >= regrabReadyAt && (health == null || !health.IsDead);

        /// <summary>The lowest Telekinesis rank that can lift this: its minimum rank or the rank its weight needs.</summary>
        public int RankNeeded
        {
            get
            {
                int r = 1;
                while (r < 6 && TelekinesisGrab.MaxWeightForRank(r) < weight && TelekinesisGrab.MaxWeightForRank(r + 1) > TelekinesisGrab.MaxWeightForRank(r)) r++;
                if (TelekinesisGrab.MaxWeightForRank(r) < weight) r = 99; // nothing lifts it (bosses)
                return Mathf.Max(r, minRank);
            }
        }

        /// <summary>The one eligibility check every Telekinesis ability shares. Range and targeting stay with each ability.</summary>
        public LiftStatus GetLiftStatus(int rank)
        {
            if (state == State.Held) return LiftStatus.AlreadyHeld;
            if (!CanBeGrabbed) return LiftStatus.NotReady;
            if (secured) return LiftStatus.Secured;
            if (rank < RankNeeded) return LiftStatus.TooHeavy;
            return LiftStatus.Ready;
        }

        public void BeginHold()
        {
            state = State.Held;
            lastClearSpot = rb.position;
            if (visual != null) visual.localPosition = visualRest + Vector3.up * liftHeight;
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

        /// <summary>Sets a held object down. If it's inside a wall, it goes back to the last clear spot it passed.</summary>
        public void Drop()
        {
            if (state == State.Held && InsideWall()) { rb.position = lastClearSpot; transform.position = lastClearSpot; }
            EndFlight();
        }

        bool InsideWall()
        {
            if (col == null) return false;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(1 << OverworldSetupLayers.Obstacle);
            filter.useTriggers = false;
            overlaps.Clear();
            col.Overlap(filter, overlaps);
            return overlaps.Count > 0;
        }

        void EndFlight()
        {
            state = State.Idle;
            if (visual != null) visual.localPosition = visualRest;
            rb.linearVelocity = Vector2.zero;
            rb.constraints = idleConstraints;
            if (body != null) body.IsHeld = false;
            if (IsCreature) regrabReadyAt = Time.time + GameBalance.Get.creatureRegrabCooldown;
        }

        void FixedUpdate()
        {
            if (state == State.Held) { if (!InsideWall()) lastClearSpot = rb.position; return; }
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
            if (!IsCreature && durability > 0) hitsTaken++;
            bool broken = !IsCreature && (breaksOnImpact || (durability > 0 && hitsTaken >= durability));
            if (broken)
            {
                PowerFx.Ring(transform.position, 0.5f, new Color(0.8f, 0.6f, 0.3f));
                Destroy(gameObject);
            }
        }
    }
}
