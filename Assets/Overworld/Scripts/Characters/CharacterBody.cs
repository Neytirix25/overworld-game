using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Shared top-down movement for every character: desired velocity, 4-way facing,
    /// dashes (dodge), knockback, and being held by telekinesis.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterBody : MonoBehaviour
    {
        [SerializeField] Facing facing = Facing.Down;
        [Range(0, 1)] public float knockbackResistance;
        public float knockbackRecovery = 14f;

        Rigidbody2D rb;
        Vector2 desired;
        Vector2 knockback;
        Vector2 dashVelocity;
        float dashUntil;

        public Facing Facing => facing;
        public Vector2 FacingVector => FacingUtil.ToVector(facing);
        public bool IsDashing => Time.time < dashUntil;
        /// <summary>Set by telekinesis; while held, the TK grab moves the body instead.</summary>
        public bool IsHeld { get; set; }
        public Vector2 Velocity => rb.linearVelocity;
        public Rigidbody2D Rigidbody => rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        public void SetDesiredVelocity(Vector2 v) { desired = v; }
        public void SetFacing(Facing f) { facing = f; }
        public void FaceToward(Vector2 dir) { facing = FacingUtil.FromVector(dir, facing); }

        public void Dash(Vector2 velocity, float duration)
        {
            dashVelocity = velocity;
            dashUntil = Time.time + duration;
        }

        public void ApplyKnockback(Vector2 impulse)
        {
            knockback += impulse * (1f - knockbackResistance);
        }

        public void Stop() { desired = Vector2.zero; knockback = Vector2.zero; dashUntil = 0; rb.linearVelocity = Vector2.zero; }

        void FixedUpdate()
        {
            if (IsHeld) { knockback = Vector2.zero; return; }
            Vector2 v = IsDashing ? dashVelocity : desired;
            v += knockback;
            rb.linearVelocity = v;
            knockback = Vector2.MoveTowards(knockback, Vector2.zero, knockbackRecovery * Time.fixedDeltaTime);
        }
    }
}
