using System;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Levels and the level-up choice: each level, pick two different stats for +1% each.
    /// Unspent picks wait until the player opens the level-up menu.
    /// </summary>
    [RequireComponent(typeof(CharacterStats))]
    public class LevelProgression : MonoBehaviour
    {
        public static readonly StatType[] PickableStats =
            { StatType.MaxHealth, StatType.MaxStamina, StatType.Damage, StatType.CooldownReduction, StatType.CritChance };

        [SerializeField] int level = 1;
        [SerializeField] float xp;
        [SerializeField] int unspentLevelUps;

        CharacterStats stats;
        public event Action LeveledUp;

        public int Level => level;
        public float Xp => xp;
        public int UnspentLevelUps => unspentLevelUps;
        public float XpToNext => GameBalance.Get.xpBase * Mathf.Pow(level, GameBalance.Get.xpExponent);

        void Awake() { stats = GetComponent<CharacterStats>(); }

        public void AddXp(float amount)
        {
            xp += amount;
            while (xp >= XpToNext)
            {
                xp -= XpToNext;
                level++;
                unspentLevelUps++;
                LeveledUp?.Invoke();
            }
        }

        /// <summary>Spends one level-up on two different stats. Returns false if the pair isn't allowed.</summary>
        public bool TrySpend(StatType a, StatType b)
        {
            if (unspentLevelUps <= 0 || a == b) return false;
            if (Array.IndexOf(PickableStats, a) < 0 || Array.IndexOf(PickableStats, b) < 0) return false;
            stats.AddLevelPick(a);
            stats.AddLevelPick(b);
            unspentLevelUps--;
            return true;
        }
    }
}
