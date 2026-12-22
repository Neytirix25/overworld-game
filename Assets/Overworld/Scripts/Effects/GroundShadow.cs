using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// A soft oval contact shadow under a character or prop, drawn in code so no art is needed. It sits under the
    /// feet (the root's pivot) and stays on the ground while a lifted object's sprite rises above it.
    /// It draws below everything else on the Objects layer, so it never covers another character.
    /// </summary>
    public class GroundShadow : MonoBehaviour
    {
        [Tooltip("Width and height of the shadow, in tiles.")]
        public Vector2 size = new Vector2(0.75f, 0.28f);
        [Range(0, 1)] public float opacity = 0.35f;
        public Vector2 offset = new Vector2(0, 0.04f);

        static Sprite sprite;
        SpriteRenderer sr;
        DirectionalSpriteAnimator anim;

        void Start()
        {
            var go = new GameObject("Ground Shadow");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = offset;
            go.transform.localScale = new Vector3(size.x, size.y, 1);
            sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Blob();
            sr.color = new Color(0.03f, 0.02f, 0.06f, opacity);
            sr.sortingLayerName = "Objects";
            sr.sortingOrder = -100;
            anim = GetComponentInChildren<DirectionalSpriteAnimator>(true);
            LateUpdate();
        }

        // Characters whose sheets paint their own shadow (Lilith's winged one) get no oval. Checked every frame
        // because a character's look can be set or swapped after it spawns.
        void LateUpdate()
        {
            if (sr == null) return;
            bool own = anim != null && anim.animationSet != null && anim.animationSet.ownShadow;
            if (sr.enabled == own) sr.enabled = !own;
        }

        /// <summary>A 32x32 white oval with a soft edge; scaled by the shadow's size.</summary>
        static Sprite Blob()
        {
            if (sprite != null) return sprite;
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    // Two steps of alpha, in keeping with pixel art: a solid core and a lighter rim.
                    byte a = d < 0.7f ? (byte)255 : d < 1f ? (byte)140 : (byte)0;
                    px[y * n + x] = new Color32(255, 255, 255, a);
                }
            tex.SetPixels32(px);
            tex.Apply();
            sprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            return sprite;
        }
    }
}
