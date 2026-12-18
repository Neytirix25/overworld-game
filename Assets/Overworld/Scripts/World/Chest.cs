using UnityEngine;

namespace Overworld
{
    /// <summary>A chest that drops its loot table once (gold, prisms, predetermined items). Interact with F.</summary>
    public class Chest : MonoBehaviour
    {
        public LootTable loot;
        public int level = 1;
        public string setsFlagOnOpen;
        public Sprite openedSprite;
        bool opened;

        public bool Opened => opened;

        public void Open()
        {
            if (opened) return;
            opened = true;
            StoryFlags.Set(setsFlagOnOpen);
            if (loot != null) LootDropper.Drop(loot, level, (Vector2)transform.position + Vector2.down * 0.6f);
            var sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) { if (openedSprite != null) sr.sprite = openedSprite; else sr.color = new Color(0.7f, 0.7f, 0.7f); }
        }
    }
}
