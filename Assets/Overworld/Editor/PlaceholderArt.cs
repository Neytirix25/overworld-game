using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Draws simple placeholder pixel art so the demo is playable before real art exists:
    /// 16x24 characters in four directions (2 walk frames + 1 attack frame), 16x16 tiles for the
    /// (written at 2x, so 32x48 and 32x32, to match the 32 px art)
    /// kingdom (bright palette) and the Astral Plane (its own violet/cyan palette), and props.
    /// Existing PNGs are never overwritten, so replacing a file with real art and re-running is safe.
    /// </summary>
    public static class PlaceholderArt
    {
        public const string Art = EditorUtil.Root + "/Art";
        public const string TileAssets = EditorUtil.Root + "/Data/Tiles";

        static Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

        // Kingdom palette: bright and readable.
        static readonly Color Grass = C("6abe30"), GrassDark = C("4f9a24"), GrassLight = C("8fd44e");
        static readonly Color Path = C("d9a066"), PathDark = C("b9824c");
        static readonly Color WallTop = C("c8ccd4"), WallTopEdge = C("e6e9ee"), WallFront = C("7d7f8a"), Mortar = C("5c5e68");
        static readonly Color Water = C("4fb6e0"), WaterLight = C("9ce3f7");
        static readonly Color Trunk = C("8f563b"), TrunkDark = C("663931");
        static readonly Color Leaf = C("37946e"), LeafLight = C("5fc08a"), LeafDark = C("26704f");

        // Astral palette: deep violet ground, cyan light, crystal walls.
        static readonly Color AGround = C("2a1f4f"), AGround2 = C("33275f"), AStar = C("7ef9ff"), AStarDim = C("6a5acd");
        static readonly Color APath = C("4b3a8c"), APathGlow = C("8f7cf0");
        static readonly Color AWallTop = C("9f8cff"), AWallEdge = C("d6ccff"), AWallFront = C("5a3fb0"), AWallLine = C("3c2780");
        static readonly Color AVoid = C("0e0a1f");

        public static void Generate()
        {
            var written = new List<string>();

            // Characters
            var player = new CharPalette { body = C("3f7fd1"), shade = C("2b5a99"), skin = C("f2c79b"), hair = C("4a2f27"), accent = C("9ee7ff"), eye = C("1b1b2a") };
            var enemy = new CharPalette { body = C("d8d8d8"), shade = C("a8a8a8"), skin = C("e8e8e8"), hair = C("8a8a8a"), accent = C("ffffff"), eye = C("202020") };
            var npc = new CharPalette { body = C("d9b84a"), shade = C("a9872e"), skin = C("e8b98a"), hair = C("6b4a2a"), accent = C("fff1a8"), eye = C("1b1b2a") };
            foreach (var (name, pal) in new[] { ("Player", player), ("Enemy", enemy), ("Npc", npc) })
                if (!ArtSheets.HasAny(name))   // hand-made sheets replace these stand-ins
                foreach (Facing f in Enum.GetValues(typeof(Facing)))
                    for (int frame = 0; frame < 3; frame++)
                        Write(written, $"{Art}/Characters/{name}/{name}_{f}_{FrameName(frame)}.png", 16, 24, px => DrawCharacter(px, pal, f, frame));

            // Kingdom tiles
            Write(written, $"{Art}/Tiles/Kingdom/grass.png", 16, 16, px => Noise(px, Grass, GrassDark, GrassLight, 1));
            Write(written, $"{Art}/Tiles/Kingdom/grass2.png", 16, 16, px => Noise(px, Grass, GrassDark, GrassLight, 2));
            Write(written, $"{Art}/Tiles/Kingdom/path.png", 16, 16, px => Noise(px, Path, PathDark, C("e8b884"), 3));
            Write(written, $"{Art}/Tiles/Kingdom/wall.png", 16, 16, px => Wall(px, WallTop, WallTopEdge, WallFront, Mortar));
            Write(written, $"{Art}/Tiles/Kingdom/water.png", 16, 16, px => Waves(px, Water, WaterLight));
            Write(written, $"{Art}/Tiles/Kingdom/trunk.png", 16, 16, Trunks);
            Write(written, $"{Art}/Tiles/Kingdom/canopy.png", 16, 16, Canopy);
            Write(written, $"{Art}/Tiles/Kingdom/flowers.png", 16, 16, Flowers);

            // Astral tiles
            Write(written, $"{Art}/Tiles/Astral/ground.png", 16, 16, px => Stars(px, AGround, AStarDim, AStar, 4));
            Write(written, $"{Art}/Tiles/Astral/ground2.png", 16, 16, px => Stars(px, AGround2, AStarDim, AStar, 5));
            Write(written, $"{Art}/Tiles/Astral/path.png", 16, 16, px => Noise(px, APath, C("3d2f75"), APathGlow, 6));
            Write(written, $"{Art}/Tiles/Astral/wall.png", 16, 16, px => Wall(px, AWallTop, AWallEdge, AWallFront, AWallLine));
            Write(written, $"{Art}/Tiles/Astral/void.png", 16, 16, px => Stars(px, AVoid, C("2c2060"), AStar, 7));

            // Props (bottom-center pivot)
            Write(written, $"{Art}/Props/crate.png", 16, 16, Crate);
            Write(written, $"{Art}/Props/cart.png", 32, 24, Cart);
            Write(written, $"{Art}/Props/barricade_wood.png", 16, 16, px => Barricade(px, C("a0703c"), C("6e4a24")));
            Write(written, $"{Art}/Props/barricade_stone.png", 16, 16, px => Barricade(px, C("9a9aa8"), C("5e5e6c")));
            Write(written, $"{Art}/Props/barricade_metal.png", 16, 16, px => Barricade(px, C("7a8898"), C("3e4a58")));
            Write(written, $"{Art}/Props/barricade_psycrystal.png", 16, 16, px => Barricade(px, C("c5a8ff"), C("7a52d6")));
            Write(written, $"{Art}/Props/rift.png", 16, 24, Rift);
            Write(written, $"{Art}/Props/checkpoint.png", 16, 24, Shrine);
            Write(written, $"{Art}/Props/lootbag.png", 12, 10, Bag);

            // Fx (centered)
            Write(written, $"{Art}/Fx/projectile.png", 8, 8, px => Dot(px, 8, C("d9b3ff"), C("ffffff")));
            Write(written, $"{Art}/Fx/mote.png", 2, 2, px => { for (int i = 0; i < px.Length; i++) px[i] = Color.white; });

            // UI (touch buttons)
            Write(written, $"{Art}/UI/circle.png", 64, 64, px => Dot(px, 64, Color.white, Color.white));
            Write(written, $"{Art}/UI/ring.png", 64, 64, Ring);

            AssetDatabase.Refresh();
            foreach (var p in written) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);

            MakeTiles();
            AssetDatabase.SaveAssets();
            Debug.Log($"[Overworld] Placeholder art ready ({written.Count} new images).");
        }

        public static string FrameName(int frame) => frame == 0 ? "walk0" : frame == 1 ? "walk1" : "attack";

        public static Sprite Sprite(string relative) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/{relative}");
        public static TileBase Tile(string name) => AssetDatabase.LoadAssetAtPath<TileBase>($"{TileAssets}/{name}.asset");

        static void MakeTiles()
        {
            EditorUtil.EnsureFolder(TileAssets);
            void T(string name, string sprite, Tile.ColliderType collider)
            {
                string path = $"{TileAssets}/{name}.asset";
                if (AssetDatabase.LoadAssetAtPath<Tile>(path) != null) return;
                var t = ScriptableObject.CreateInstance<Tile>();
                t.sprite = Sprite(sprite);
                t.colliderType = collider;
                AssetDatabase.CreateAsset(t, path);
            }
            T("Grass", "Tiles/Kingdom/grass.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("Grass2", "Tiles/Kingdom/grass2.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("Path", "Tiles/Kingdom/path.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("Wall", "Tiles/Kingdom/wall.png", UnityEngine.Tilemaps.Tile.ColliderType.Grid);
            T("Water", "Tiles/Kingdom/water.png", UnityEngine.Tilemaps.Tile.ColliderType.Grid);
            T("Trunk", "Tiles/Kingdom/trunk.png", UnityEngine.Tilemaps.Tile.ColliderType.Grid);
            T("Canopy", "Tiles/Kingdom/canopy.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("Flowers", "Tiles/Kingdom/flowers.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("AstralGround", "Tiles/Astral/ground.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("AstralGround2", "Tiles/Astral/ground2.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("AstralPath", "Tiles/Astral/path.png", UnityEngine.Tilemaps.Tile.ColliderType.None);
            T("AstralWall", "Tiles/Astral/wall.png", UnityEngine.Tilemaps.Tile.ColliderType.Grid);
            T("AstralVoid", "Tiles/Astral/void.png", UnityEngine.Tilemaps.Tile.ColliderType.Grid);
        }

        // ---------------------------------------------------------------- drawing

        const int Scale = 2;

        static void Write(List<string> written, string path, int w, int h, Action<Color[]> draw)
        {
            if (File.Exists(path)) return;
            EditorUtil.EnsureFolder(System.IO.Path.GetDirectoryName(path));
            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;
            width = w; height = h;
            draw(px);
            // Placeholders are drawn on a 16 px grid and written at 2x, so they match the 32 px art.
            var big = new Color[w * h * Scale * Scale];
            for (int y = 0; y < h * Scale; y++)
                for (int x = 0; x < w * Scale; x++)
                    big[y * w * Scale + x] = px[(y / Scale) * w + x / Scale];
            var tex = new Texture2D(w * Scale, h * Scale, TextureFormat.RGBA32, false);
            tex.SetPixels(big);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            written.Add(path);
        }

        static int width, height;

        static void Set(Color[] px, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return;
            px[y * width + x] = c;
        }

        static Color Get(Color[] px, int x, int y) => x < 0 || y < 0 || x >= width || y >= height ? Color.clear : px[y * width + x];

        static void Rect(Color[] px, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(px, x, y, c);
        }

        static void Outline(Color[] px, Color outline)
        {
            var copy = (Color[])px.Clone();
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    if (copy[y * width + x].a > 0.05f) continue;
                    bool near = false;
                    foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                        if (copy[ny * width + nx].a > 0.9f) near = true;
                    }
                    if (near) px[y * width + x] = outline;
                }
        }

        class CharPalette { public Color body, shade, skin, hair, accent, eye; }

        static void DrawCharacter(Color[] px, CharPalette p, Facing f, int frame)
        {
            // Legs (frame 0 and 1 alternate which foot is lifted)
            int leftLow = frame == 1 ? 2 : 1, rightLow = frame == 0 ? 2 : 1;
            Rect(px, 5, leftLow, 6, 4, p.shade);
            Rect(px, 9, rightLow, 10, 4, p.shade);
            // Torso and belt
            Rect(px, 4, 5, 11, 13, p.body);
            Rect(px, 4, 5, 4, 13, p.shade);
            Rect(px, 11, 5, 11, 13, p.shade);
            Rect(px, 4, 7, 11, 7, p.accent * 0.8f + Color.black * 0.2f);
            // Arms
            if (f == Facing.Down || f == Facing.Up)
            {
                Rect(px, 3, 8, 3, 12, p.shade); Set(px, 3, 7, p.skin);
                Rect(px, 12, 8, 12, 12, p.shade); Set(px, 12, 7, p.skin);
            }
            else
            {
                Rect(px, 7, 8, 8, 12, p.shade); Set(px, 7, 7, p.skin); Set(px, 8, 7, p.skin);
            }
            // Head and hair
            Rect(px, 4, 14, 11, 21, p.skin);
            if (f == Facing.Up) Rect(px, 4, 15, 11, 22, p.hair);
            else
            {
                Rect(px, 4, 20, 11, 22, p.hair);
                if (f != Facing.Right) Rect(px, 4, 16, 4, 21, p.hair);
                if (f != Facing.Left) Rect(px, 11, 16, 11, 21, p.hair);
            }
            // Eyes show which way they face
            if (f == Facing.Down) { Set(px, 6, 17, p.eye); Set(px, 9, 17, p.eye); }
            if (f == Facing.Left) Set(px, 5, 17, p.eye);
            if (f == Facing.Right) Set(px, 10, 17, p.eye);
            // Attack frame: a burst of force in the facing direction
            if (frame == 2)
            {
                switch (f)
                {
                    case Facing.Down: Rect(px, 7, 0, 8, 3, p.accent); break;
                    case Facing.Up: Rect(px, 7, 22, 8, 23, p.accent); break;
                    case Facing.Left: Rect(px, 0, 9, 3, 10, p.accent); break;
                    case Facing.Right: Rect(px, 12, 9, 15, 10, p.accent); break;
                }
            }
            Outline(px, new Color(0.08f, 0.07f, 0.12f));
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 2147483647;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h & 0xffff) / 65535f;
            }
        }

        static void Noise(Color[] px, Color baseC, Color dark, Color light, int seed)
        {
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    float h = Hash(x, y, seed);
                    Set(px, x, y, h < 0.08f ? dark : h > 0.93f ? light : baseC);
                }
        }

        static void Stars(Color[] px, Color baseC, Color dim, Color bright, int seed)
        {
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    float h = Hash(x, y, seed);
                    Set(px, x, y, h > 0.985f ? bright : h > 0.95f ? dim : baseC);
                }
        }

        static void Wall(Color[] px, Color top, Color edge, Color front, Color line)
        {
            Rect(px, 0, 8, 15, 15, top);          // top face (seen from above)
            Rect(px, 0, 15, 15, 15, edge);
            Rect(px, 0, 8, 15, 8, line);
            Rect(px, 0, 0, 15, 7, front);         // front face
            Rect(px, 0, 3, 15, 3, line);
            Rect(px, 0, 0, 15, 0, line);
            Rect(px, 4, 4, 4, 7, line); Rect(px, 12, 4, 12, 7, line);
            Rect(px, 8, 0, 8, 3, line);
        }

        static void Waves(Color[] px, Color baseC, Color light)
        {
            Rect(px, 0, 0, 15, 15, baseC);
            for (int x = 0; x < 16; x++)
            {
                Set(px, x, 4 + (x % 6 < 3 ? 0 : 1), light);
                Set(px, x, 11 + ((x + 3) % 6 < 3 ? 0 : 1), light);
            }
        }

        static void Trunks(Color[] px)
        {
            Rect(px, 6, 0, 9, 12, Trunk);
            Rect(px, 6, 0, 6, 12, TrunkDark);
            Rect(px, 4, 0, 11, 1, TrunkDark);
        }

        static void Canopy(Color[] px)
        {
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    float dx = x - 7.5f, dy = y - 7.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 8.2f) continue;
                    Color c = d > 6.8f ? LeafDark : (dx < -1 && dy > 1 ? LeafLight : Leaf);
                    if (Hash(x, y, 9) > 0.9f) c = LeafDark;
                    Set(px, x, y, c);
                }
        }

        static void Flowers(Color[] px)
        {
            Color[] petals = { C("f6757a"), C("ffffff"), C("fee761"), C("c48aff") };
            for (int i = 0; i < 4; i++)
            {
                int x = 2 + (int)(Hash(i, 1, 11) * 11), y = 2 + (int)(Hash(i, 2, 11) * 11);
                Set(px, x, y, petals[i]); Set(px, x + 1, y, petals[i]); Set(px, x, y + 1, petals[i]);
                Set(px, x + 1, y + 1, C("fee761"));
            }
        }

        static void Crate(Color[] px)
        {
            Color wood = C("b77a41"), dark = C("7a4b25"), light = C("d79a5a");
            Rect(px, 1, 0, 14, 13, wood);
            Rect(px, 1, 13, 14, 13, light);
            Rect(px, 1, 0, 14, 0, dark); Rect(px, 1, 0, 1, 13, dark); Rect(px, 14, 0, 14, 13, dark);
            for (int i = 0; i < 12; i++) { Set(px, 2 + i, 1 + i, dark); Set(px, 13 - i, 1 + i, dark); }
            Outline(px, new Color(0.1f, 0.07f, 0.05f));
        }

        static void Cart(Color[] px)
        {
            Color wood = C("8a5a2b"), dark = C("5a3a1a"), wheel = C("3a3a44");
            Rect(px, 2, 6, 29, 17, wood);
            Rect(px, 2, 17, 29, 18, dark);
            for (int x = 4; x < 29; x += 5) Rect(px, x, 7, x, 16, dark);
            Rect(px, 4, 0, 9, 5, wheel); Rect(px, 22, 0, 27, 5, wheel);
            Set(px, 6, 3, C("9a9aa8")); Set(px, 24, 3, C("9a9aa8"));
            Outline(px, new Color(0.08f, 0.06f, 0.05f));
        }

        static void Barricade(Color[] px, Color main, Color dark)
        {
            Rect(px, 0, 0, 15, 13, main);
            Rect(px, 0, 4, 15, 4, dark); Rect(px, 0, 9, 15, 9, dark);
            Rect(px, 3, 0, 3, 13, dark); Rect(px, 12, 0, 12, 13, dark);
            Rect(px, 0, 13, 15, 13, Color.Lerp(main, Color.white, 0.4f));
        }

        static void Rift(Color[] px)
        {
            for (int y = 0; y < 24; y++)
                for (int x = 0; x < 16; x++)
                {
                    float dx = (x - 7.5f) / 6f, dy = (y - 11.5f) / 11f;
                    float d = dx * dx + dy * dy;
                    if (d > 1f) continue;
                    float swirl = Mathf.Sin(Mathf.Atan2(dy, dx) * 3f + d * 9f);
                    Set(px, x, y, d > 0.8f ? C("7ef9ff") : swirl > 0.3f ? C("9f7cff") : C("3b1f7a"));
                }
        }

        static void Shrine(Color[] px)
        {
            Rect(px, 3, 0, 12, 3, C("9a9aa8"));
            Rect(px, 5, 4, 10, 6, C("7a7a88"));
            for (int y = 7; y < 22; y++)
            {
                int half = Mathf.Max(0, 3 - Mathf.Abs(y - 14) / 3);
                Rect(px, 7 - half, y, 8 + half, y, y % 3 == 0 ? C("dff6ff") : C("8fd4ff"));
            }
            Outline(px, new Color(0.1f, 0.1f, 0.15f));
        }

        static void Bag(Color[] px)
        {
            Rect(px, 2, 0, 9, 6, C("8a6a3a"));
            Rect(px, 4, 7, 7, 8, C("6a4a2a"));
            Set(px, 5, 3, C("fee761")); Set(px, 6, 3, C("fee761"));
            Outline(px, new Color(0.1f, 0.07f, 0.05f));
        }

        static void Ring(Color[] px)
        {
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float dx = x - 31.5f, dy = y - 31.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= 32f && d >= 28f) Set(px, x, y, Color.white);
                    else if (d < 28f) Set(px, x, y, new Color(1, 1, 1, 0.25f));
                }
        }

        static void Dot(Color[] px, int size, Color outer, Color inner)
        {
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x - (size - 1) / 2f, dy = y - (size - 1) / 2f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= size / 2f) Set(px, x, y, d < size / 4f ? inner : outer);
                }
        }
    }
}
