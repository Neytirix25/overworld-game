using UnityEngine;

namespace Overworld
{
    /// <summary>Holds frames cut from an animation strip (for example Art/Fx/rift_anim.png).</summary>
    public class SpriteStrip : ScriptableObject
    {
        public Sprite[] frames;
    }
}
