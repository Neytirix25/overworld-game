using System;
using UnityEngine;

namespace Overworld
{
    /// <summary>Gold for most things; prisms (placeholder name Dissonant Prism) for special equipment, relics and later Monastery work.</summary>
    public class Wallet : MonoBehaviour
    {
        [SerializeField] int gold;
        [SerializeField] int prisms;
        public event Action Changed;

        public int Gold => gold;
        public int Prisms => prisms;

        public int Get(Currency c) => c == Currency.Gold ? gold : prisms;

        public void Add(Currency c, int amount)
        {
            if (c == Currency.Gold) gold += amount; else prisms += amount;
            Changed?.Invoke();
        }

        public bool TrySpend(Currency c, int amount)
        {
            if (Get(c) < amount) return false;
            Add(c, -amount);
            return true;
        }
    }
}
