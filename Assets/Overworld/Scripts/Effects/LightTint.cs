using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// A patch of warm light (by a lantern or a stall) or cool shade (under trees) that tints the characters
    /// standing in it. The painted map already has its light, so only characters and props are tinted.
    /// Placed from markers.png (MAP_SPEC.md) or by the training yard.
    /// </summary>
    public class TintZone : MonoBehaviour
    {
        public static readonly List<TintZone> All = new List<TintZone>();

        public Color tint = new Color(1f, 0.86f, 0.66f);
        [Tooltip("Radius in tiles. Full strength in the middle, fading to nothing at the edge.")]
        public float radius = 3f;
        [Range(0, 1)] public float strength = 0.6f;

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public static TintZone Warm(Vector2 at, Transform parent) => Make("Warm light", at, parent, new Color(1f, 0.82f, 0.6f), 3f, 0.6f);
        public static TintZone Shade(Vector2 at, Transform parent) => Make("Shade", at, parent, new Color(0.62f, 0.68f, 0.86f), 2.5f, 0.55f);

        static TintZone Make(string name, Vector2 at, Transform parent, Color c, float r, float s)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = at;
            var z = go.AddComponent<TintZone>();
            z.tint = c; z.radius = r; z.strength = s;
            return z;
        }

        /// <summary>The tint at a point: each zone pulls white toward its colour by its strength and closeness.</summary>
        public static Color TintAt(Vector2 p)
        {
            Color result = Color.white;
            foreach (var z in All)
            {
                float d = Vector2.Distance(p, z.transform.position);
                if (d >= z.radius) continue;
                float w = (1f - d / z.radius) * z.strength;
                result *= Color.Lerp(Color.white, z.tint, w);
            }
            result.a = 1f;
            return result;
        }
    }

    /// <summary>
    /// Blends a character's sprites toward the light or shade they stand in, and back to their own colour
    /// when they leave. Other code can still set the sprite's colour (an enemy's tint): that becomes the base.
    /// </summary>
    public class CharacterTint : MonoBehaviour
    {
        [Tooltip("How fast the tint follows the character (higher is quicker).")]
        public float blendSpeed = 6f;

        SpriteRenderer[] renderers;
        Color[] baseColors;
        Color[] applied;
        Color current = Color.white;

        void Start()
        {
            var all = GetComponentsInChildren<SpriteRenderer>();
            var list = new List<SpriteRenderer>();
            foreach (var r in all) if (r.gameObject.name != "Ground Shadow") list.Add(r);
            renderers = list.ToArray();
            baseColors = new Color[renderers.Length];
            applied = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) { baseColors[i] = renderers[i].color; applied[i] = renderers[i].color; }
        }

        void LateUpdate()
        {
            if (renderers == null) return;
            Color target = TintZone.All.Count > 0 ? TintZone.TintAt(transform.position) : Color.white;
            current = Color.Lerp(current, target, 1f - Mathf.Exp(-blendSpeed * Time.deltaTime));
            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null) continue;
                if (r.color != applied[i]) baseColors[i] = r.color; // someone else changed it: that's the new base
                var c = baseColors[i] * current;
                c.a = baseColors[i].a;
                r.color = c;
                applied[i] = c;
            }
        }

        void OnDisable()
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++) if (renderers[i] != null) renderers[i].color = baseColors[i];
        }
    }
}
