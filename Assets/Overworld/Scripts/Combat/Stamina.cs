using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Only dodging spends stamina by default. Stamina is fractional and regenerates continuously,
    /// so +10% max (11) leaves 1 after two dodges and allows a third after 4 seconds.
    /// </summary>
    [RequireComponent(typeof(CharacterStats))]
    public class Stamina : MonoBehaviour
    {
        CharacterStats stats;
        float current;

        public float Current => current;
        public float Max => stats.MaxStamina;

        void Awake()
        {
            stats = GetComponent<CharacterStats>();
            current = Max;
        }

        void Update()
        {
            current = Mathf.Min(Max, current + GameBalance.Get.staminaRegenPerSecond * Time.deltaTime);
        }

        public bool CanSpend(float cost) => current >= cost;

        public bool TrySpend(float cost)
        {
            if (current < cost) return false;
            current -= cost;
            return true;
        }

        public void Refill() { current = Max; }
    }
}
