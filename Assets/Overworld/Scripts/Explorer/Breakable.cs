using UnityEngine;

namespace Overworld
{
    /// <summary>A barrier the Project power can break: Wood, then Stone, Metal and finally Psycrystal.</summary>
    public class Breakable : MonoBehaviour
    {
        public MaterialTier tier = MaterialTier.Wood;
        [Tooltip("Optional story flag set when broken (opens a route, finishes a puzzle...).")]
        public string setsFlagOnBreak;
        public LootTable drops;
        public int dropLevel = 1;

        public bool TryBreak(MaterialTier strongestBreakable)
        {
            if ((int)tier > (int)strongestBreakable) return false;
            StoryFlags.Set(setsFlagOnBreak);
            if (drops != null) LootDropper.Drop(drops, dropLevel, transform.position);
            PowerFx.Ring(transform.position, 0.7f, new Color(0.9f, 0.8f, 0.6f));
            Destroy(gameObject);
            return true;
        }
    }
}
