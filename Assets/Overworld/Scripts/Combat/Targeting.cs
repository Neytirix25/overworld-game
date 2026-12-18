using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    public static class Targeting
    {
        public static List<Health> HostilesInRadius(Health self, Vector2 center, float radius)
        {
            var result = new List<Health>();
            var cols = Physics2D.OverlapCircleAll(center, radius);
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i].isTrigger) continue;
                var h = cols[i].GetComponentInParent<Health>();
                if (h != null && !result.Contains(h) && Health.AreHostile(self, h)) result.Add(h);
            }
            return result;
        }

        public static Health NearestHostile(Health self, Vector2 point, float radius)
        {
            Health best = null;
            float bestD = float.MaxValue;
            foreach (var h in HostilesInRadius(self, point, radius))
            {
                float d = ((Vector2)h.transform.position - point).sqrMagnitude;
                if (d < bestD) { bestD = d; best = h; }
            }
            return best;
        }

        /// <summary>Center of a character's body, a little above the feet pivot.</summary>
        public static Vector2 BodyCenter(Transform t) => (Vector2)t.position + Vector2.up * 0.5f;
    }
}
