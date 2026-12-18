using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Every tunable number in one asset so play-testing never needs a code change.
    /// Values marked OPEN are placeholders for design points the doc leaves open;
    /// see OPEN_QUESTIONS.md before treating any of them as settled.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Game Balance", fileName = "GameBalance")]
    public class GameBalance : ScriptableObject
    {
        [Header("Stamina (doc starting values)")]
        public float baseStamina = 10f;
        public float dodgeCost = 5f;
        [Tooltip("Stamina per second, continuous and fractional.")]
        public float staminaRegenPerSecond = 1f;

        [Header("Movement and dodge (feel values, tune freely)")]
        public float moveSpeed = 5f;
        public float dodgeSpeed = 11f;
        public float dodgeDuration = 0.22f;
        public float dodgeInvulnerability = 0.18f;
        [Tooltip("Melee aims toward the cursor, snapped to 4 directions. Off = attack where you face.")]
        public bool aimAttacksAtCursor = true;

        [Header("Consumables (doc)")]
        [Tooltip("Shared cooldown per category: Health, Combat, Utility.")]
        public float consumableCategoryCooldown = 90f;

        [Header("Leveling (doc: two different stats, +1% each per level)")]
        public float percentPerLevelPick = 1f;
        [Tooltip("OPEN: XP curve isn't in the doc. XP to next = base * level ^ exponent.")]
        public float xpBase = 100f;
        public float xpExponent = 1.5f;

        [Header("Diminishing stats (OPEN: thresholds and caps)")]
        [Tooltip("Cooldown Reduction % before gains start to diminish.")]
        public float cdrThreshold = 20f;
        [Tooltip("Fraction of each pick kept past the threshold.")]
        public float cdrEfficiencyPastThreshold = 0.5f;
        [Tooltip("Hard cap on total Cooldown Reduction %.")]
        public float cdrHardCap = 40f;
        public float critThreshold = 20f;
        public float critEfficiencyPastThreshold = 0.5f;
        public float critHardCap = 50f;

        [Header("Critical hits (OPEN: not in the doc)")]
        public float baseCritChancePercent = 5f;
        public float critDamageMultiplier = 1.5f;

        [Header("Defense (OPEN: formula not in the doc)")]
        [Tooltip("Physical damage taken = damage * k / (k + armor).")]
        public float armorConstant = 100f;

        [Header("Astral Plane")]
        [Tooltip("OPEN: the doc says the player deals more damage on the Astral Plane but gives no number.")]
        public float astralPlayerDamageMultiplier = 1.25f;
        [Tooltip("OPEN: default extra health for Astral natives when their definition doesn't set one.")]
        public float astralNativeHealthMultiplier = 1.5f;

        [Header("Telekinesis (explorer power)")]
        [Tooltip("Heaviest weight liftable at each TK rank (index 0 = rank 1).")]
        public float[] tkMaxWeightPerRank = { 2f, 6f, 15f, 40f };
        [Tooltip("Each TK rank adds this % to telekinetic damage (doc: 'a bit').")]
        public float tkDamagePercentPerRank = 10f;
        public float throwBaseDamage = 6f;
        [Tooltip("Extra throw damage per unit of object size.")]
        public float throwDamagePerSize = 8f;
        public float throwSpeed = 14f;
        public float tkRange = 5f;
        [Tooltip("A creature can't be grabbed again for this many seconds.")]
        public float creatureRegrabCooldown = 4f;
        [Tooltip("Choking Grasp damage per second while holding a creature.")]
        public float chokingGraspDps = 6f;

        [Header("Mind Reading")]
        [Tooltip("Each Mind Reading rank adds this % to telepathy damage (doc: higher ranks increase it).")]
        public float mindReadingTelepathyPercentPerRank = 10f;
        public float mindReadRange = 4f;

        [Header("Project")]
        public float projectRange = 3f;

        [Header("Encounters (OPEN: rates per zone come from ZoneDefinition)")]
        [Tooltip("Seconds after an encounter before another can roll.")]
        public float encounterCooldown = 30f;
        [Tooltip("Added to the zone's chance after each failed roll (pity).")]
        public float encounterPityPerMiss = 0.05f;
        [Tooltip("Minimum distance from the player when placing a party.")]
        public float encounterMinSpawnDistance = 6f;

        [Header("Loot")]
        [Tooltip("OPEN: item level offset from the enemy level, per rarity (Common, Uncommon, Rare, Artifact).")]
        public int[] itemLevelOffsetByRarity = { -3, -1, 0, 0 };
        [Tooltip("OPEN: drop chance per rarity roll.")]
        public float[] rarityWeights = { 70f, 25f, 5f, 0f };
        [Tooltip("OPEN: highest item level an ordinary random drop can reach, so signature artifacts stay stronger.")]
        public int randomDropItemLevelCeiling = 45;

        [Header("Gear upgrades (OPEN: costs and caps). Gold for ordinary gear, prisms for special drops and relics.")]
        public int upgradeGoldBase = 50;
        public int upgradeGoldPerLevel = 30;
        public int upgradePrismBase = 1;
        public int upgradePrismPerLevel = 1;
        public int maxUpgradeLevel = 10;

        static GameBalance cached;
        /// <summary>Loads Resources/GameBalance, or falls back to code defaults.</summary>
        public static GameBalance Get
        {
            get
            {
                if (cached == null) cached = Resources.Load<GameBalance>("GameBalance");
                if (cached == null) cached = CreateInstance<GameBalance>();
                return cached;
            }
        }
    }
}
