using UnityEngine;

namespace Overworld
{
    /// <summary>Throwaway visual feedback (rings, floating text) until real effects exist.</summary>
    public static class PowerFx
    {
        static Material lineMat;

        public static void Ring(Vector2 center, float radius, Color color, float life = 0.25f)
        {
            var go = new GameObject("FxRing");
            go.transform.position = center;
            var lr = go.AddComponent<LineRenderer>();
            if (lineMat == null)
            {
                var db = GameDatabase.Get;
                if (db != null && db.fxMaterial != null) lineMat = db.fxMaterial;
                else
                {
                    var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                    if (sh == null) sh = Shader.Find("Sprites/Default");
                    if (sh != null) lineMat = new Material(sh);
                }
            }
            if (lineMat != null) lr.sharedMaterial = lineMat;
            lr.useWorldSpace = false;
            lr.loop = true;
            lr.widthMultiplier = 1f / 16f;
            lr.startColor = lr.endColor = color;
            lr.sortingLayerName = "Overhead";
            const int segments = 32;
            lr.positionCount = segments;
            for (int i = 0; i < segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
            Object.Destroy(go, life);
        }

        public static void Text(Vector2 at, string text) { DebugHud.Toast(text, at); }
    }
}
