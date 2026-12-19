using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Loops a painted map layer's frames (ground_01.png, ground_02.png, ... in MAP_SPEC.md).
    /// Frames are timed from the game clock, so a section's ground and overhead stay in step.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class MapAnimation : MonoBehaviour
    {
        public Sprite[] frames;
        public float framesPerSecond = 8f;

        SpriteRenderer sr;
        int shown = -1;

        void Awake() { sr = GetComponent<SpriteRenderer>(); }

        void Update()
        {
            if (frames == null || frames.Length == 0 || framesPerSecond <= 0) return;
            int i = Mathf.FloorToInt(Time.time * framesPerSecond) % frames.Length;
            if (i == shown) return;
            shown = i;
            sr.sprite = frames[i];
        }
    }
}
