using UnityEngine;

namespace Overworld
{
    [CreateAssetMenu(menuName = "Overworld/Encounters/Enemy", fileName = "Enemy")]
    public class EnemyDefinition : ScriptableObject
    {
        public string displayName = "Bandit";
        [Tooltip("Optional. Empty = the generic enemy prefab from the GameDatabase.")]
        public GameObject prefab;
        public SpriteAnimationSet animationSet;
        public Color tint = Color.white;

        [Header("Combat")]
        public float maxHealth = 30f;
        public float damage = 6f;
        public DamageType damageType = DamageType.Slashing;
        public float attackRange = 0.9f;
        public float attackWindup = 0.35f;
        public float attackCooldown = 1.2f;
        public float moveSpeed = 2.8f;
        public float aggroRange = 5f;
        public float armor;
        [Tooltip("OPEN: per-level scaling isn't in the doc.")]
        public float healthPerLevelPercent = 10f;
        public float damagePerLevelPercent = 8f;

        [Header("Telekinesis")]
        public float weight = 1.5f;
        public float size = 1f;

        [Header("Traits")]
        [Tooltip("Constructs, some elementals: immune to mental effects.")]
        public bool mindless;
        public bool isBoss;
        [Tooltip("Native to the Astral Plane: more health there.")]
        public bool astralNative;
        [Tooltip("0 = use GameBalance default.")]
        public float astralHealthMultiplier;

        [Header("Rewards")]
        public float xp = 20f;
        public LootTable loot;
    }
}
