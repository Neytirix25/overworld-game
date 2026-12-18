using UnityEngine;

namespace Overworld
{
    public static class FacingUtil
    {
        /// <summary>Snaps any direction to one of the four facings (dominant axis wins).</summary>
        public static Facing FromVector(Vector2 v, Facing fallback)
        {
            if (v.sqrMagnitude < 0.0001f) return fallback;
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) return v.x > 0 ? Facing.Right : Facing.Left;
            return v.y > 0 ? Facing.Up : Facing.Down;
        }

        public static Vector2 ToVector(Facing f)
        {
            switch (f)
            {
                case Facing.Up: return Vector2.up;
                case Facing.Left: return Vector2.left;
                case Facing.Right: return Vector2.right;
                default: return Vector2.down;
            }
        }
    }
}
