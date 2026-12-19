using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Light and heavy melee with short combos. The active form comes from the equipped Focus,
    /// else the player's default form. Attacks are free of stamina unless a relic adds a cost.
    /// </summary>
    [RequireComponent(typeof(CharacterBody))]
    public class MeleeCombat : MonoBehaviour
    {
        public WeaponFormDefinition fallbackForm;
        public LayerMask hitMask = ~0;

        CharacterBody body;
        CharacterStats stats;
        Health self;
        Equipment equipment;
        MartialTalents talents;
        Stamina stamina;
        DirectionalSpriteAnimator anim;

        float busyUntil;
        float comboUntil;
        int comboIndex;
        bool lastWasHeavy;
        int buffered; // 0 none, 1 light, 2 heavy
        readonly Dictionary<string, float> readyAt = new Dictionary<string, float>();
        WeaponFormDefinition lastForm;

        public bool IsAttacking => Time.time < busyUntil;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            stats = GetComponent<CharacterStats>();
            self = GetComponent<Health>();
            equipment = GetComponent<Equipment>();
            talents = GetComponent<MartialTalents>();
            stamina = GetComponent<Stamina>();
            anim = GetComponentInChildren<DirectionalSpriteAnimator>();
        }

        public WeaponFormDefinition ActiveForm
        {
            get
            {
                var focus = equipment != null ? equipment.Focus : null;
                if (focus != null && focus.weaponForm != null) return focus.weaponForm;
                if (talents != null && talents.defaultForm != null) return talents.defaultForm;
                return fallbackForm;
            }
        }

        void Update()
        {
            var form = ActiveForm;
            if (form != lastForm) { lastForm = form; comboIndex = 0; if (talents != null) talents.RefreshFor(form); }
            if (buffered != 0 && !IsAttacking)
            {
                bool heavy = buffered == 2;
                buffered = 0;
                TryAttack(heavy, Vector2.zero);
            }
        }

        /// <param name="aimDirection">Zero = use current facing.</param>
        public bool TryAttack(bool heavy, Vector2 aimDirection)
        {
            var form = ActiveForm;
            if (form == null) return false;
            if (IsAttacking) { buffered = heavy ? 2 : 1; return false; }

            AttackStep step;
            bool slam = heavy && talents != null && talents.ShieldSlamUnlocked && form.AllowsShield;
            if (slam) { step = form.shieldSlam; comboIndex = 0; }
            else
            {
                var steps = heavy ? form.heavyCombo : form.lightCombo;
                if (steps == null || steps.Length == 0) return false;
                if (Time.time > comboUntil || heavy != lastWasHeavy) comboIndex = 0;
                step = steps[comboIndex % steps.Length];
                comboIndex = (comboIndex + 1) % steps.Length;
            }

            string cdKey = step.tags != null && step.tags.Length > 0 ? step.tags[0] : null;
            if (cdKey != null && readyAt.TryGetValue(cdKey, out float t) && Time.time < t) return false;

            // Relics can attach a stamina cost to a tagged attack.
            float staminaCost = equipment != null ? equipment.AttackStaminaCost(step.tags) : 0f;
            if (staminaCost > 0 && stamina != null && !stamina.TrySpend(staminaCost)) return false;

            if (aimDirection.sqrMagnitude > 0.001f) body.FaceToward(aimDirection);
            lastWasHeavy = heavy;

            float speed = stats != null ? stats.AttackSpeedMultiplier : 1f;
            float windup = step.windup / speed, recovery = step.recovery / speed;
            busyUntil = Time.time + windup + recovery;
            comboUntil = busyUntil + step.comboWindow;

            if (cdKey != null)
            {
                float cd = stats != null ? stats.ModifiedCooldown(step.cooldown, step.tags) : step.cooldown;
                if (cd > 0) readyAt[cdKey] = Time.time + cd;
            }

            if (anim != null) anim.PlayOneShot(AnimState.Attack, windup + recovery);
            StartCoroutine(HitAfter(windup, step, form));
            return true;
        }

        IEnumerator HitAfter(float delay, AttackStep step, WeaponFormDefinition form)
        {
            if (delay > 0) yield return new WaitForSeconds(delay);
            Vector2 dir = body.FacingVector;
            Vector2 center = (Vector2)transform.position + Vector2.up * 0.5f + dir * (step.reach * 0.5f + 0.2f);
            Vector2 size = Mathf.Abs(dir.x) > 0 ? new Vector2(step.reach, step.width) : new Vector2(step.width, step.reach);

            var type = form.damageType;
            var focus = equipment != null ? equipment.Focus : null;
            if (focus != null && focus.convertsDamageType) type = focus.damageType;

            // Weapon swings show the arc; telekinetic punches don't.
            if (form.branch != WeaponBranch.TelekineticFists)
                SpriteFx.SwordArc(SpriteFx.Chest(transform) + dir * 0.6f, dir, 0.18f);

            var hits = Physics2D.OverlapBoxAll(center, size, 0f, hitMask);
            var done = new HashSet<Health>();
            foreach (var c in hits)
            {
                var h = c.GetComponentInParent<Health>();
                if (h == null || done.Contains(h) || !Health.AreHostile(self, h)) continue;
                done.Add(h);
                var info = DamageCalculator.Build(gameObject, step.damage, type, step.tags, dir * step.knockback);
                h.TakeDamage(info);
                if (step.statusDuration > 0)
                    h.GetComponent<StatusEffectReceiver>()?.Apply(step.appliesStatus, step.statusDuration);
            }
        }

        /// <summary>Seconds left on a tagged attack's cooldown (for the HUD).</summary>
        public float CooldownRemaining(string tag) => readyAt.TryGetValue(tag, out float t) ? Mathf.Max(0, t - Time.time) : 0;
    }
}
