using UnityEngine;

namespace Overworld
{
    /// <summary>Reads the controls and drives the player's movement, dodge, melee, powers and utilities.</summary>
    [RequireComponent(typeof(CharacterBody), typeof(Health), typeof(Stamina))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        /// <summary>For the on-screen movement check: the last move input and the speed asked of the body.</summary>
        public Vector2 LastMoveInput { get; private set; }
        public float LastMoveSpeed { get; private set; }

        CharacterBody body;
        Health health;
        Stamina stamina;
        CharacterStats stats;
        MeleeCombat melee;
        AbilityLoadout abilities;
        ExplorerPowers explorer;
        TelekinesisGrab tk;
        ConsumableUser consumables;
        DirectionalSpriteAnimator anim;

        void Awake()
        {
            Instance = this;
            body = GetComponent<CharacterBody>();
            health = GetComponent<Health>();
            stamina = GetComponent<Stamina>();
            stats = GetComponent<CharacterStats>();
            melee = GetComponent<MeleeCombat>();
            abilities = GetComponent<AbilityLoadout>();
            explorer = GetComponent<ExplorerPowers>();
            tk = GetComponent<TelekinesisGrab>();
            consumables = GetComponent<ConsumableUser>();
            anim = GetComponentInChildren<DirectionalSpriteAnimator>();
        }

        void Update()
        {
            var input = GameInput.Instance;
            if (input == null) return;
            var b = GameBalance.Get;

            if (health.IsDead) { body.SetDesiredVelocity(Vector2.zero); return; }

            // Menus
            if (input.UtilityBar.WasPressedThisFrame()) DebugHud.ToggleUtilityBar();
            if (input.LevelMenu.WasPressedThisFrame()) DebugHud.ToggleLevelMenu();
            bool menuOpen = DebugHud.MenuOpen;

            // Movement
            Vector2 move = input.Move.ReadValue<Vector2>();
            if (move.sqrMagnitude > 1f) move.Normalize();
            float speed = b.moveSpeed * (stats != null ? stats.MoveSpeedMultiplier : 1f);
            LastMoveInput = move; LastMoveSpeed = speed;
            if (melee != null && melee.IsAttacking) speed *= 0.35f;
            body.SetDesiredVelocity(move * speed);
            if (move.sqrMagnitude > 0.01f && (melee == null || !melee.IsAttacking)) body.FaceToward(move);

            // Dodge: the only standard action that costs stamina.
            if (input.Dodge.WasPressedThisFrame() && !body.IsDashing && stamina.TrySpend(b.dodgeCost))
            {
                Vector2 dir = move.sqrMagnitude > 0.01f ? move.normalized : body.FacingVector;
                body.Dash(dir * b.dodgeSpeed, b.dodgeDuration);
                health.SetInvulnerable(b.dodgeInvulnerability);
                if (anim != null) anim.PlayOneShot(AnimState.Dodge, b.dodgeDuration);
            }

            if (menuOpen) return;
            Vector2 cursor = input.PointerWorld;
            Vector2 aim = cursor - Targeting.BodyCenter(transform);

            // Melee (a held TK object is thrown with the light attack instead)
            if (input.LightAttack.WasPressedThisFrame())
            {
                if (tk != null && tk.Held != null) tk.ThrowHeld(cursor);
                else melee?.TryAttack(false, b.aimAttacksAtCursor ? aim : Vector2.zero);
            }
            if (input.HeavyAttack.WasPressedThisFrame()) melee?.TryAttack(true, b.aimAttacksAtCursor ? aim : Vector2.zero);

            // Combat powers 1-4 and ultimate 5
            if (abilities != null)
            {
                for (int i = 0; i < AbilityLoadout.Slots; i++)
                    if (input.Abilities[i].WasPressedThisFrame()) abilities.TryCastSlot(i, cursor);
                if (input.Ultimate.WasPressedThisFrame()) abilities.TryCastUltimate(cursor);
            }

            // Explorer powers
            if (explorer != null)
            {
                if (input.UtilityQuickA.WasPressedThisFrame()) explorer.Activate(explorer.quickA);
                if (input.UtilityQuickB.WasPressedThisFrame()) explorer.Activate(explorer.quickB);
            }

            // Consumables, one key per category
            if (consumables != null)
                for (int i = 0; i < 3; i++)
                    if (input.Consumables[i].WasPressedThisFrame() && !consumables.TryUse((ConsumableCategory)i))
                        DebugHud.Toast(consumables.CooldownRemaining((ConsumableCategory)i) > 0 ? "On cooldown" : "None left", transform.position);

            if (input.Interact.WasPressedThisFrame()) Interact();
        }

        void Interact()
        {
            Component best = null;
            float bestD = 1.6f;
            foreach (var c in Physics2D.OverlapCircleAll(transform.position, 1.6f))
            {
                Component k = c.GetComponentInParent<Npc>();
                if (k == null) k = c.GetComponentInParent<Chest>();
                if (k == null) k = c.GetComponentInParent<GearUpgrader>();
                if (k == null) continue;
                float d = Vector2.Distance(k.transform.position, transform.position);
                if (d < bestD) { bestD = d; best = k; }
            }
            switch (best)
            {
                case Npc n: n.Talk(); break;
                case Chest ch: ch.Open(); break;
                case GearUpgrader g: DebugHud.OpenUpgrader(g); break;
            }
        }
    }
}
