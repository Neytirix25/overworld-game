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

        static readonly List<Collider2D> found = new List<Collider2D>();

        /// <summary>
        /// Finds what Telekinesis would pick up at the cursor: the nearest liftable within reach that has no wall
        /// between it and the player. Status says whether this rank can lift it. Shared by pickup and the aim hint.
        /// </summary>
        public Liftable FindTarget(int rank, Vector2 cursor, out LiftStatus status)
        {
            var b = GameBalance.Get;
            Vector2 origin = Targeting.BodyCenter(transform);
            var filter = new ContactFilter2D();
            filter.SetLayerMask((1 << OverworldSetupLayers.Props) | (1 << OverworldSetupLayers.Enemy));
            filter.useTriggers = false;
            found.Clear();
            Physics2D.OverlapCircle(cursor, 1.2f, filter, found);

            Liftable best = null, blocked = null;
            LiftStatus blockedStatus = LiftStatus.Ready;
            float bestD = float.MaxValue, blockedD = float.MaxValue;
            foreach (var c in found)
            {
                var l = c.GetComponentInParent<Liftable>();
                if (l == null || l.gameObject == gameObject) continue;
                Vector2 at = l.transform.position;
                if (Vector2.Distance(origin, at) > b.tkRange) continue;
                if (Physics2D.Linecast(origin, at + Vector2.up * 0.3f, 1 << OverworldSetupLayers.Obstacle).collider != null) continue;
                float d = (at - cursor).sqrMagnitude;
                var st = l.GetLiftStatus(rank);
                if (st == LiftStatus.Ready) { if (d < bestD) { bestD = d; best = l; } }
                else if (d < blockedD) { blockedD = d; blocked = l; blockedStatus = st; }
            }
            if (best != null) { status = LiftStatus.Ready; return best; }
            status = blockedStatus;
            return blocked;
        }

        /// <summary>A short line for why Telekinesis can't lift this, or null when it can.</summary>
        public static string Explain(Liftable l, LiftStatus status)
        {
            switch (status)
            {
                case LiftStatus.TooHeavy: return l.RankNeeded > 6 ? "Too heavy to lift" : $"Too heavy: needs Telekinesis {l.RankNeeded}";
                case LiftStatus.Secured: return "Secured in place";
                case LiftStatus.AlreadyHeld: return "Already held";
                case LiftStatus.NotReady: return "Not ready yet";
                default: return null;
            }
        }

        /// <summary>Grabs the liftable nearest the cursor, or throws what is held.</summary>
        public void Use(int rank, Vector2 cursor)
        {
            if (held != null) { ThrowHeld(cursor); return; }
            var target = FindTarget(rank, cursor, out var status);
            if (target == null) return;
            if (status != LiftStatus.Ready) { PowerFx.Text(target.transform.position, Explain(target, status)); return; }
            held = target;
            held.BeginHold();
        }

        /// <summary>What the aim hint shows: a liftable under the cursor that this rank can't lift, updated each frame.</summary>
        public Liftable HintTarget { get; private set; }
        public LiftStatus HintStatus { get; private set; }
        ExplorerPowers explorer;

        void Update()
        {
            HintTarget = null;
            if (held != null) return;
            if (explorer == null) explorer = GetComponent<ExplorerPowers>();
            if (explorer == null || GameInput.Instance == null) return;
            int rank = explorer.RankOf(ExplorerKind.Telekinesis);
            if (rank <= 0) return;
            var t = FindTarget(rank, GameInput.Instance.PointerWorld, out var st);
            if (t != null && st != LiftStatus.Ready && st != LiftStatus.AlreadyHeld) { HintTarget = t; HintStatus = st; }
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
