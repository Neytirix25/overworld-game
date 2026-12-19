using UnityEngine;
using UnityEngine.InputSystem;

namespace Overworld
{
    /// <summary>
    /// Keyboard and mouse controls, built in code with the new Input System so no
    /// .inputactions asset is needed. Every action can still be rebound at runtime
    /// (InputAction.PerformInteractiveRebinding) once a settings menu exists.
    ///
    /// From the design doc ("proposed" controls):
    ///   Move WASD (arrow keys too), Dodge Shift, Light/Heavy melee LMB/RMB, combat abilities 1-4, Ultimate 5.
    /// Placeholders the doc doesn't name (see OPEN_QUESTIONS.md):
    ///   Utility quick slots Q/E, utility bar Tab, interact F, consumables Z/X/C, level-up menu L.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameInput : MonoBehaviour
    {
        public static GameInput Instance { get; private set; }

        public InputActionMap Gameplay { get; private set; }

        public InputAction Move { get; private set; }
        public InputAction Dodge { get; private set; }
        public InputAction LightAttack { get; private set; }
        public InputAction HeavyAttack { get; private set; }
        public InputAction[] Abilities { get; private set; }
        public InputAction Ultimate { get; private set; }
        public InputAction UtilityQuickA { get; private set; }
        public InputAction UtilityQuickB { get; private set; }
        public InputAction UtilityBar { get; private set; }
        public InputAction Interact { get; private set; }
        public InputAction[] Consumables { get; private set; }
        public InputAction LevelMenu { get; private set; }
        public InputAction Point { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Build();
        }

        void Build()
        {
            Gameplay = new InputActionMap("Gameplay");

            Move = Gameplay.AddAction("Move", InputActionType.Value);
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            Move.AddBinding("<Gamepad>/leftStick"); // also driven by the on-screen joystick on phones

            Dodge = Gameplay.AddAction("Dodge", InputActionType.Button, "<Keyboard>/leftShift");
            LightAttack = Gameplay.AddAction("LightAttack", InputActionType.Button, "<Mouse>/leftButton");
            HeavyAttack = Gameplay.AddAction("HeavyAttack", InputActionType.Button, "<Mouse>/rightButton");

            Abilities = new InputAction[4];
            for (int i = 0; i < 4; i++)
                Abilities[i] = Gameplay.AddAction("Ability" + (i + 1), InputActionType.Button, "<Keyboard>/" + (i + 1));
            Ultimate = Gameplay.AddAction("Ultimate", InputActionType.Button, "<Keyboard>/5");

            UtilityQuickA = Gameplay.AddAction("UtilityQuickA", InputActionType.Button, "<Keyboard>/q");
            UtilityQuickB = Gameplay.AddAction("UtilityQuickB", InputActionType.Button, "<Keyboard>/e");
            UtilityBar = Gameplay.AddAction("UtilityBar", InputActionType.Button, "<Keyboard>/tab");
            Interact = Gameplay.AddAction("Interact", InputActionType.Button, "<Keyboard>/f");

            // Gamepad bindings. The phone's on-screen buttons press these same controls.
            LightAttack.AddBinding("<Gamepad>/buttonSouth");
            HeavyAttack.AddBinding("<Gamepad>/buttonWest");
            Dodge.AddBinding("<Gamepad>/buttonEast");
            Interact.AddBinding("<Gamepad>/buttonNorth");
            UtilityQuickA.AddBinding("<Gamepad>/leftShoulder");
            UtilityQuickB.AddBinding("<Gamepad>/rightShoulder");

            Consumables = new InputAction[3];
            Consumables[0] = Gameplay.AddAction("ConsumableHealth", InputActionType.Button, "<Keyboard>/z");
            Consumables[1] = Gameplay.AddAction("ConsumableCombat", InputActionType.Button, "<Keyboard>/x");
            Consumables[2] = Gameplay.AddAction("ConsumableUtility", InputActionType.Button, "<Keyboard>/c");

            LevelMenu = Gameplay.AddAction("LevelMenu", InputActionType.Button, "<Keyboard>/l");
            Point = Gameplay.AddAction("Point", InputActionType.Value, "<Mouse>/position");
        }

        /// <summary>Creates an extra button action, used for the optional per-utility hotkeys.</summary>
        public InputAction CreateHotkey(string name, string bindingPath)
        {
            bool wasEnabled = Gameplay.enabled;
            if (wasEnabled) Gameplay.Disable();
            var action = Gameplay.AddAction(name, InputActionType.Button, bindingPath);
            if (wasEnabled) Gameplay.Enable();
            return action;
        }

        void OnEnable() { Gameplay?.Enable(); }
        void OnDisable() { Gameplay?.Disable(); }
        void OnDestroy() { Gameplay?.Dispose(); if (Instance == this) Instance = null; }

        /// <summary>
        /// On phones there's no cursor, so aiming picks a target for you: the nearest enemy, else the nearest
        /// thing you can lift, read, compel or break in front of you, else a point ahead of you.
        /// </summary>
        public bool UseAutoAim { get; set; }

        /// <summary>Mouse cursor position in world space, or the auto-aim point on touch screens.</summary>
        public Vector2 PointerWorld
        {
            get
            {
                if (UseAutoAim) return AutoAimPoint();
                var cam = Camera.main;
                if (cam == null) return Vector2.zero;
                Vector2 screen = Point.ReadValue<Vector2>();
                return cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            }
        }

        public const float AutoAimEnemyRange = 6f;
        public const float AutoAimObjectRange = 4.5f;

        static Vector2 AutoAimPoint()
        {
            var player = PlayerController.Instance;
            if (player == null) return Vector2.zero;
            var body = player.GetComponent<CharacterBody>();
            Vector2 origin = Targeting.BodyCenter(player.transform);
            var enemy = Targeting.NearestHostile(player.GetComponent<Health>(), origin, AutoAimEnemyRange);
            if (enemy != null) return Targeting.BodyCenter(enemy.transform);

            Vector2 forward = body != null ? body.FacingVector : Vector2.down;
            Transform best = null;
            float bestScore = float.MaxValue;
            foreach (var c in Physics2D.OverlapCircleAll(origin, AutoAimObjectRange))
            {
                if (c.transform.IsChildOf(player.transform)) continue;
                Component k = c.GetComponentInParent<Liftable>();
                if (k is Liftable l && l.IsHeld) k = null;
                if (k == null) k = c.GetComponentInParent<MindReadable>();
                if (k == null) k = c.GetComponentInParent<CompelTarget>();
                if (k == null) k = c.GetComponentInParent<Breakable>();
                if (k == null) continue;
                Vector2 to = (Vector2)k.transform.position - origin;
                float facing = Vector2.Dot(to.normalized, forward);
                if (facing < 0.2f) continue;
                float score = to.magnitude - facing * 2f;
                if (score < bestScore) { bestScore = score; best = k.transform; }
            }
            if (best != null) return (Vector2)best.position + Vector2.up * 0.4f;
            return origin + forward * 2.5f;
        }
    }
}
