using UnityEditor;
using UnityEngine;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Every texture under an Art folder imports as crisp pixel art: point filter, no compression,
    /// no mipmaps, 32 pixels per unit. Anything under Art/Characters or Art/Props gets a bottom-center
    /// pivot so Y sorting uses the feet. Sheets under Art/Sheets are cut into frames by ArtSheets.
    /// </summary>
    public class PixelArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            string p = assetPath.Replace('\\', '/');
            if (p.Contains("/Overworld/Maps/")) { ImportMap(p); return; }
            if (!p.Contains("/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spritePixelsPerUnit = 32;   // art is 32 px per tile (changed from 16 on Dec 19)
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            // Sprite sheets are cut into frames by ArtSheets, which reads pixels to skip empty cells.
            ti.isReadable = p.Contains("/Art/Sheets/");

            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMode = (int)SpriteImportMode.Single;
            s.spriteMeshType = SpriteMeshType.FullRect;
            if (p.Contains("/Art/Characters/") || p.Contains("/Art/Props/"))
            {
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                s.spritePivot = new Vector2(0.5f, 0f);
            }
            else
            {
                s.spriteAlignment = (int)SpriteAlignment.Center;
                s.spritePivot = new Vector2(0.5f, 0.5f);
            }
            ti.SetTextureSettings(s);
        }

        // Painted map sections (MAP_SPEC.md): pivot at the bottom-left corner so a section's picture
        // lines up with the tile grid, big textures allowed, collision and markers readable.
        void ImportMap(string p)
        {
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            string file = System.IO.Path.GetFileName(p).ToLowerInvariant();
            // Painted ground and overhead pictures (and their animation frames) are big, so they're
            // compressed at high quality to fit in phone memory. Collision and markers stay exact.
            bool data = file == "collision.png" || file == "markers.png";
            ti.textureCompression = data ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 8192;
            ti.isReadable = file == "collision.png" || file == "markers.png";
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMode = (int)SpriteImportMode.Single;
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.BottomLeft;
            s.spritePivot = Vector2.zero;
            if (p.Contains("/props/"))
            {
                // A prop cut out of the map on a full-size canvas: the pivot goes to the middle of its lowest
                // pixels (its base), so it Y-sorts against the player there. A tight mesh skips the empty canvas.
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                s.spritePivot = PropPivot(p);
                s.spriteMeshType = SpriteMeshType.Tight;
            }
            ti.SetTextureSettings(s);
        }

        /// <summary>The middle of a prop picture's lowest opaque row, as a fraction of the canvas (0,0 = bottom-left).</summary>
        static Vector2 PropPivot(string path)
        {
            var tex = new Texture2D(2, 2);
            try
            {
                if (!ImageConversion.LoadImage(tex, System.IO.File.ReadAllBytes(path))) return new Vector2(0.5f, 0f);
                var px = tex.GetPixels32();
                int w = tex.width, h = tex.height;
                for (int y = 0; y < h; y++)
                {
                    int minX = -1, maxX = -1;
                    for (int x = 0; x < w; x++)
                        if (px[y * w + x].a > 127) { if (minX < 0) minX = x; maxX = x; }
                    if (minX >= 0) return new Vector2((minX + maxX + 1) * 0.5f / w, (float)y / h);
                }
                return new Vector2(0.5f, 0f);
            }
            finally { Object.DestroyImmediate(tex); }
        }
    }
}
