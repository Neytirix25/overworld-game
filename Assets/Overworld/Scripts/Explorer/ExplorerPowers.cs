using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Overworld
{
    /// <summary>
    /// The utility bar: every known explorer power, two quick-access slots (Q/E placeholders)
    /// and optional per-power hotkeys. Ranks here also feed combat (TK and Mind Reading damage bonuses).
    /// </summary>
    public class ExplorerPowers : MonoBehaviour
    {
        [Serializable]
        public class Known { public ExplorerPowerDefinition power; [Range(0, 6)] public int rank = 1; }

        public List<Known> known = new List<Known>();
        public ExplorerPowerDefinition quickA;
        public ExplorerPowerDefinition quickB;

        TelekinesisGrab tk;
        CharacterStats stats;
        readonly List<(InputAction action, ExplorerPowerDefinition power)> hotkeys = new List<(InputAction, ExplorerPowerDefinition)>();

        public event Action Changed;

        void Awake()
        {
            tk = GetComponent<TelekinesisGrab>();
            stats = GetComponent<CharacterStats>();
        }

        void Start()
        {
            ApplyRankBonuses();
            if (GameInput.Instance == null) return;
            foreach (var k in known)
                if (k.power != null && !string.IsNullOrEmpty(k.power.optionalHotkey))
                    hotkeys.Add((GameInput.Instance.CreateHotkey("Utility_" + k.power.id, k.power.optionalHotkey), k.power));
        }

        void Update()
        {
            foreach (var (action, power) in hotkeys) if (action.WasPressedThisFrame()) Activate(power);
        }

        public int RankOf(ExplorerKind kind)
        {
            foreach (var k in known) if (k.power != null && k.power.kind == kind) return k.rank;
            return 0;
        }

        public int RankOf(ExplorerPowerDefinition p)
        {
            foreach (var k in known) if (k.power == p) return k.rank;
            return 0;
        }

        public void SetRank(ExplorerPowerDefinition p, int rank)
        {
            foreach (var k in known) if (k.power == p) { k.rank = Mathf.Clamp(rank, 0, p.maxRank); ApplyRankBonuses(); return; }
            known.Add(new Known { power = p, rank = Mathf.Clamp(rank, 0, p.maxRank) });
            ApplyRankBonuses();
        }

        /// <summary>TK ranks raise telekinetic damage; Mind Reading ranks raise telepathy damage.</summary>
        void ApplyRankBonuses()
        {
            if (stats == null) return;
            var b = GameBalance.Get;
            stats.SetSource(this, new[]
            {
                new StatModifier(StatType.Damage, ModifierKind.AdditivePercent, RankOf(ExplorerKind.Telekinesis) * b.tkDamagePercentPerRank, "telekinesis"),
                new StatModifier(StatType.Damage, ModifierKind.AdditivePercent, RankOf(ExplorerKind.MindReading) * b.mindReadingTelepathyPercentPerRank, "telepathy"),
            });
            Changed?.Invoke();
        }

        public void Activate(ExplorerPowerDefinition power)
        {
            if (power == null) return;
            int rank = RankOf(power);
            if (rank <= 0) return;
            Vector2 cursor = GameInput.Instance != null ? GameInput.Instance.PointerWorld : (Vector2)transform.position;
            switch (power.kind)
            {
                case ExplorerKind.Telekinesis: if (tk != null) tk.Use(rank, cursor); break;
                case ExplorerKind.Project: Project(rank, cursor); break;
                case ExplorerKind.MindReading: ReadMind(rank, cursor); break;
                case ExplorerKind.Compel: Compel(rank, cursor); break;
            }
        }

        static T NearestTo<T>(Vector2 point, Vector2 origin, float maxFromOrigin, float pickRadius) where T : Component
        {
            T best = null;
            float bestD = float.MaxValue;
            foreach (var c in Physics2D.OverlapCircleAll(point, pickRadius))
            {
                var t = c.GetComponentInParent<T>();
                if (t == null || Vector2.Distance(origin, t.transform.position) > maxFromOrigin) continue;
                float d = ((Vector2)t.transform.position - point).sqrMagnitude;
                if (d < bestD) { bestD = d; best = t; }
            }
            return best;
        }

        public static MaterialTier StrongestTierForRank(int rank) => (MaterialTier)Mathf.Clamp(rank, 1, 4);

        void Project(int rank, Vector2 cursor)
        {
            var b = GameBalance.Get;
            Vector2 origin = Targeting.BodyCenter(transform);
            Vector2 dir = (cursor - origin).normalized;
            if (dir.sqrMagnitude < 0.01f) dir = GetComponent<CharacterBody>().FacingVector;
            GetComponent<CharacterBody>()?.FaceToward(dir);
            Vector2 center = origin + dir * (b.projectRange * 0.5f);
            bool anyTooTough = false, anyBroken = false;
            foreach (var c in Physics2D.OverlapCircleAll(center, b.projectRange * 0.5f))
            {
                var br = c.GetComponentInParent<Breakable>();
                if (br == null) continue;
                if (br.TryBreak(StrongestTierForRank(rank))) anyBroken = true; else anyTooTough = true;
            }
            PowerFx.Ring(center, b.projectRange * 0.5f, new Color(1f, 0.9f, 0.6f), 0.15f);
            if (!anyBroken && anyTooTough) PowerFx.Text(center, "Too tough for your Project rank");
        }

        void ReadMind(int rank, Vector2 cursor)
        {
            var b = GameBalance.Get;
            var target = NearestTo<MindReadable>(cursor, transform.position, b.mindReadRange, 1.2f);
            if (target == null) return;
            string text = target.Read(rank, out _);
            DebugHud.ShowThought(target.displayName, text);
        }

        void Compel(int rank, Vector2 cursor)
        {
            var target = NearestTo<CompelTarget>(cursor, transform.position, GameBalance.Get.mindReadRange, 1.2f);
            if (target == null) return;
            target.TryCompel(rank, out string line);
            if (!string.IsNullOrEmpty(line)) DebugHud.ShowThought(target.displayName, line);
        }
    }
}
