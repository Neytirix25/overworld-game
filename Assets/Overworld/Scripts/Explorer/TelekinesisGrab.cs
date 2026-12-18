using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// The Telekinesis explorer power: lift progressively heavier things and throw them.
    /// Higher TK ranks lift more and raise telekinetic damage (applied by ExplorerPowers as a tag bonus).
    /// Choking Grasp (a discipline talent): rank 1 damages a held creature, rank 2 also stuns regular enemies.
    /// </summary>
    public class TelekinesisGrab : MonoBehaviour
    {
        [Range(0, 2)] public int chokingGraspRank;
        public float holdDistance = 1.2f;
        public float followSpeed = 14f;

        Liftable held;
        Health self;
        CharacterStats stats;
        static readonly string[] ThrowTags = { "throw", "telekinesis" };

        public Liftable Held => held;

        void Awake()
        {
            self = GetComponent<Health>();
            stats = GetComponent<CharacterStats>();
        }

        public static float MaxWeightForRank(int rank)
        {
            var w = GameBalance.Get.tkMaxWeightPerRank;
            if (rank <= 0 || w.Length == 0) return 0;
            return w[Mathf.Clamp(rank - 1, 0, w.Length - 1)];
        }

        /// <summary>Grabs the liftable nearest the cursor, or throws what is held.</summary>
        public void Use(int rank, Vector2 cursor)
        {
            if (held != null) { ThrowHeld(cursor); return; }

            var b = GameBalance.Get;
            Vector2 origin = Targeting.BodyCenter(transform);
            Liftable best = null;
            float bestD = float.MaxValue;
            bool tooHeavy = false;
            foreach (var c in Physics2D.OverlapCircleAll(cursor, 1.2f))
            {
                var l = c.GetComponentInParent<Liftable>();
                if (l == null || l.gameObject == gameObject || !l.CanBeGrabbed) continue;
                if (Vector2.Distance(origin, l.transform.position) > b.tkRange) continue;
                if (l.weight > MaxWeightForRank(rank)) { tooHeavy = true; continue; }
                float d = ((Vector2)l.transform.position - cursor).sqrMagnitude;
                if (d < bestD) { bestD = d; best = l; }
            }
            if (best == null)
            {
                if (tooHeavy) PowerFx.Text(cursor, "Too heavy for your Telekinesis rank");
                return;
            }
            held = best;
            held.BeginHold();
        }

        public void ThrowHeld(Vector2 cursor)
        {
            if (held == null) return;
            var b = GameBalance.Get;
            Vector2 from = held.transform.position;
            Vector2 dir = (cursor - from);
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.right;
            float baseDmg = b.throwBaseDamage + held.size * b.throwDamagePerSize;
            var dmg = DamageCalculator.Build(gameObject, baseDmg, DamageType.Bludgeoning, ThrowTags, dir * 6f);
            float flight = b.tkRange * 1.5f / b.throwSpeed;
            held.Throw(self, dir * b.throwSpeed, dmg, flight);
            held = null;
        }

        public void Release() { if (held != null) { held.Drop(); held = null; } }

        void FixedUpdate()
        {
            if (held == null) return;
            if (held.Health != null && held.Health.IsDead) { Release(); return; }

            Vector2 cursor = GameInput.Instance != null ? GameInput.Instance.PointerWorld : (Vector2)transform.position;
            Vector2 origin = Targeting.BodyCenter(transform);
            Vector2 dir = (cursor - origin);
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.right;
            held.DriveTo(origin + dir * holdDistance, followSpeed);

            if (held.IsCreature && chokingGraspRank >= 1)
            {
                var info = DamageCalculator.Build(gameObject, GameBalance.Get.chokingGraspDps * Time.fixedDeltaTime,
                    DamageType.Force, new List<string> { "telekinesis", "choking_grasp" }, Vector2.zero);
                held.Health.TakeDamage(info);
                if (chokingGraspRank >= 2) held.GetComponent<StatusEffectReceiver>()?.Apply(StatusKind.Stun, 0.2f);
            }
        }
    }
}
