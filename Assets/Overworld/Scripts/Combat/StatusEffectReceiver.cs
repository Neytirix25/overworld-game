using UnityEngine;

namespace Overworld
{
    public enum StatusKind { Sleep, Stagger, Charm, ArmorShred, Stun }

    /// <summary>
    /// Mental effects (Sleep, Stagger, Charm) don't work on mindless creatures such as constructs
    /// and some elementals. Sleep breaks when the creature is hurt.
    /// </summary>
    public class StatusEffectReceiver : MonoBehaviour
    {
        public bool mindless;
        public bool isBoss;

        float sleepUntil, staggerUntil, charmUntil, shredUntil, stunUntil;
        float shredPercent;

        public bool IsAsleep => Time.time < sleepUntil;
        public bool IsStaggered => Time.time < staggerUntil;
        public bool IsCharmed => Time.time < charmUntil;
        public bool IsStunned => Time.time < stunUntil;
        public bool IsIncapacitated => IsAsleep || IsStaggered || IsStunned;
        public float ArmorShredPercent => Time.time < shredUntil ? shredPercent : 0f;

        public static bool IsMental(StatusKind k) => k == StatusKind.Sleep || k == StatusKind.Stagger || k == StatusKind.Charm;

        /// <summary>Returns false if the creature is immune.</summary>
        public bool Apply(StatusKind kind, float duration, float magnitude = 0f)
        {
            if (IsMental(kind) && mindless) return false;
            float until = Time.time + duration;
            switch (kind)
            {
                case StatusKind.Sleep: sleepUntil = Mathf.Max(sleepUntil, until); break;
                case StatusKind.Stagger: staggerUntil = Mathf.Max(staggerUntil, until); break;
                case StatusKind.Charm: charmUntil = Mathf.Max(charmUntil, until); break;
                case StatusKind.Stun:
                    if (isBoss) return false;
                    stunUntil = Mathf.Max(stunUntil, until); break;
                case StatusKind.ArmorShred:
                    shredPercent = Mathf.Max(ArmorShredPercent, magnitude);
                    shredUntil = Mathf.Max(shredUntil, until);
                    break;
            }
            return true;
        }

        public void OnDamaged() { sleepUntil = 0; }
    }
}
