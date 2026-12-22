using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    public enum AnimState { Idle, Walk, Attack, Dodge, Hurt, Cast, Run }   // keep the order: saved assets store these as numbers

    [Serializable]
    public class DirectionalClip
    {
        public AnimState state;
        public Facing facing;
        public Sprite[] frames;
        public float framesPerSecond = 8f;
        public bool loop = true;
    }

    /// <summary>
    /// Frames for one character in all four directions. Swap in real art by replacing the sprites;
    /// leave Left empty and tick mirror to reuse the Right frames flipped.
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Sprite Animation Set", fileName = "AnimSet")]
    public class SpriteAnimationSet : ScriptableObject
    {
        public bool mirrorRightForLeft;
        [Tooltip("The sheets paint their own ground shadow (Lilith's winged shadow), so the game's oval shadow stays off.")]
        public bool ownShadow;
        public List<DirectionalClip> clips = new List<DirectionalClip>();

        public DirectionalClip Find(AnimState state, Facing facing, out bool flipX)
        {
            flipX = false;
            var c = Exact(state, facing);
            if (c != null) return c;
            if (facing == Facing.Left && mirrorRightForLeft)
            {
                c = Exact(state, Facing.Right);
                if (c != null) { flipX = true; return c; }
            }
            // Run, attack, cast, dodge and hurt fall back to walking when a sheet doesn't have them.
            if (state != AnimState.Walk && state != AnimState.Idle) return Find(AnimState.Walk, facing, out flipX);
            if (state == AnimState.Idle) return Find(AnimState.Walk, facing, out flipX);
            return null;
        }

        /// <summary>True when the set has its own frames for this state (no fallback).</summary>
        public bool Has(AnimState s)
        {
            for (int i = 0; i < clips.Count; i++) if (clips[i].state == s && clips[i].frames != null && clips[i].frames.Length > 0) return true;
            return false;
        }

        DirectionalClip Exact(AnimState s, Facing f)
        {
            for (int i = 0; i < clips.Count; i++)
                if (clips[i].state == s && clips[i].facing == f && clips[i].frames != null && clips[i].frames.Length > 0) return clips[i];
            return null;
        }
    }
}
