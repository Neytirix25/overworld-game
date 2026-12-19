using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Simple overworld AI: wander near home, notice hostiles (the player or a rival faction),
    /// chase and attack. Being held by telekinesis doesn't stop it attacking.
    /// On death it despawns and leaves a loot bag.
    /// </summary>
    [RequireComponent(typeof(CharacterBody), typeof(Health))]
    public class EnemyController : MonoBehaviour
    {
        public EnemyDefinition definition;
        public FactionDefinition startingFaction;
        public int level = 1;

        CharacterBody body;
        Health health;
        StatusEffectReceiver status;
        DirectionalSpriteAnimator anim;
        Liftable liftable;
        Vector2 home;
        Vector2 wanderTarget;
        float nextWanderAt;
        float nextAttackAt;
        float attackLandsAt = -1;
        Health target;
        float damage;
        bool initialized;

        void Awake()
        {
            body = GetComponent<CharacterBody>();
            health = GetComponent<Health>();
            status = GetComponent<StatusEffectReceiver>();
            anim = GetComponentInChildren<DirectionalSpriteAnimator>();
            liftable = GetComponent<Liftable>();
            health.Died += OnDied;
        }

        void Start()
        {
            if (!initialized && definition != null) Init(definition, level, startingFaction, PlaneManager.CurrentPlane);
        }

        public void Init(EnemyDefinition def, int lvl, FactionDefinition faction, WorldPlane plane)
        {
            initialized = true;
            definition = def; level = Mathf.Max(1, lvl);
            health.faction = faction;
            name = $"{def.displayName} (Lv {level})";

            float hpScale = 1f + def.healthPerLevelPercent / 100f * (level - 1);
            if (plane == WorldPlane.Astral && def.astralNative)
                hpScale *= def.astralHealthMultiplier > 0 ? def.astralHealthMultiplier : GameBalance.Get.astralNativeHealthMultiplier;
            health.SetMaxHealth(def.maxHealth * hpScale);
            health.flatArmorBonus = def.armor;
            damage = def.damage * (1f + def.damagePerLevelPercent / 100f * (level - 1));

            if (status != null) { status.mindless = def.mindless; status.isBoss = def.isBoss; }
            if (liftable != null) { liftable.weight = def.isBoss ? 999f : def.weight; liftable.size = def.size; }
            if (anim != null && def.animationSet != null) anim.animationSet = def.animationSet;
            var sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.color = def.tint;
            home = transform.position;
            wanderTarget = home;
        }

        void Update()
        {
            if (definition == null || health.IsDead) return;
            bool held = body.IsHeld;
            if (status != null && status.IsIncapacitated) { body.SetDesiredVelocity(Vector2.zero); attackLandsAt = -1; return; }

            if (attackLandsAt > 0)
            {
                body.SetDesiredVelocity(Vector2.zero);
                if (Time.time >= attackLandsAt) { LandAttack(); attackLandsAt = -1; }
                return;
            }

            if (target == null || target.IsDead || !Health.AreHostile(health, target) || Distance(target) > definition.aggroRange * 1.6f)
                target = FindTarget();

            if (target != null)
            {
                Vector2 to = (Vector2)target.transform.position - (Vector2)transform.position;
                body.FaceToward(to);
                if (to.magnitude <= definition.attackRange + 0.3f)
                {
                    body.SetDesiredVelocity(Vector2.zero);
                    if (Time.time >= nextAttackAt)
                    {
                        attackLandsAt = Time.time + definition.attackWindup;
                        nextAttackAt = Time.time + definition.attackCooldown;
                        // Psychic attackers (like the Ulum Seeker) use their cast animation when they have one.
                        var set = definition.animationSet;
                        bool casts = definition.damageType == DamageType.Psychic && set != null && set.Has(AnimState.Cast);
                        if (anim != null) anim.PlayOneShot(casts ? AnimState.Cast : AnimState.Attack, definition.attackWindup + 0.1f);
                    }
                }
                else if (!held) body.SetDesiredVelocity(to.normalized * definition.moveSpeed);
            }
            else if (!held) Wander();
        }

        float Distance(Health h) => Vector2.Distance(h.transform.position, transform.position);

        Health FindTarget()
        {
            Health best = null;
            float bestD = definition.aggroRange;
            foreach (var c in Physics2D.OverlapCircleAll(transform.position, definition.aggroRange))
            {
                var h = c.GetComponentInParent<Health>();
                if (h == null || !Health.AreHostile(health, h)) continue;
                if (h.IsPlayer)
                {
                    var stealth = h.GetComponent<ConsumableUser>();
                    if (stealth != null && stealth.IsStealthed) continue;
                }
                float d = Distance(h);
                if (d < bestD) { bestD = d; best = h; }
            }
            return best;
        }

        void Wander()
        {
            if (Time.time >= nextWanderAt)
            {
                wanderTarget = home + Random.insideUnitCircle * 2.5f;
                nextWanderAt = Time.time + Random.Range(2f, 4f);
            }
            Vector2 to = wanderTarget - (Vector2)transform.position;
            body.SetDesiredVelocity(to.magnitude > 0.2f ? to.normalized * definition.moveSpeed * 0.4f : Vector2.zero);
            if (to.magnitude > 0.2f) body.FaceToward(to);
        }

        void LandAttack()
        {
            if (target == null) return;
            if (Distance(target) > definition.attackRange + 0.6f) return;
            Vector2 dir = ((Vector2)target.transform.position - (Vector2)transform.position).normalized;
            var info = new DamageInfo { amount = damage, type = definition.damageType, source = gameObject, knockback = dir * 4f };
            target.TakeDamage(info);
        }

        void OnDied(Health h)
        {
            var player = PlayerController.Instance;
            if (player != null && definition != null) player.GetComponent<LevelProgression>()?.AddXp(definition.xp);
            if (definition != null && definition.loot != null) LootDropper.Drop(definition.loot, level, transform.position);
            Destroy(gameObject);
        }
    }
}
