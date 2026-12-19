using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Loads hand-made character sprite sheets (see ART_SPEC.md).
    /// One PNG per character per animation: Art/Sheets/&lt;Name&gt;/&lt;Name&gt;_&lt;anim&gt;.png.
    /// Cells are square and touch (no spacing). Four rows, top to bottom: Down, Left, Up, Right.
    /// Cell size = sheet height / 4; frames = sheet width / cell size. Empty cells are skipped,
    /// and an empty Left row means "mirror the Right row". Feet sit 8 px above each cell's bottom edge.
    /// The sprites are cut when Overworld > Build Everything runs and saved inside the animation set.
    /// </summary>
    public static class ArtSheets
    {
        public const string Root = "Assets/Overworld/Art/Sheets";
        public const int FeetFromBottom = 8;
        public const float PixelsPerUnit = 32f;

        public struct AnimSpec
        {
            public string file; public AnimState state; public float fps; public bool loop;
            public AnimSpec(string file, AnimState state, float fps, bool loop) { this.file = file; this.state = state; this.fps = fps; this.loop = loop; }
        }

        public static readonly AnimSpec[] Anims =
        {
            new AnimSpec("idle", AnimState.Idle, 6, true),
            new AnimSpec("walk", AnimState.Walk, 10, true),
            new AnimSpec("run", AnimState.Run, 14, true),   // played at full speed when the sheet exists (ART_SPEC.md run guide)
            new AnimSpec("attack", AnimState.Attack, 14, false),
            new AnimSpec("cast", AnimState.Cast, 10, false),
            new AnimSpec("hurt", AnimState.Hurt, 8, false),
            new AnimSpec("dodge", AnimState.Dodge, 12, false),
        };

        /// <summary>Row order in every sheet, top to bottom.</summary>
        public static readonly Facing[] Rows = { Facing.Down, Facing.Left, Facing.Up, Facing.Right };

        public static string SheetPath(string who, string anim) => $"{Root}/{who}/{who}_{anim}.png";

        public static bool HasAny(string who)
        {
            foreach (var a in Anims) if (File.Exists(SheetPath(who, a.file))) return true;
            return false;
        }

        // Characters already cut in this build. Cutting again would delete the sprites that
        // prefabs and the scene made earlier in the same build point to.
        static readonly HashSet<string> filledThisBuild = new HashSet<string>();

        /// <summary>Call once at the start of a build so changed sheets are cut again.</summary>
        public static void BeginBuild() { filledThisBuild.Clear(); }

        /// <summary>True the first time a key is seen in this build, so shared frames are cut only once.</summary>
        public static bool FirstTimeThisBuild(string key) => filledThisBuild.Add(key);

        /// <summary>Refills an animation set from the character's sheets. Returns false when there are none.</summary>
        public static bool Fill(SpriteAnimationSet set, string who)
        {
            if (set == null || !HasAny(who)) return false;
            if (!filledThisBuild.Add(who)) return true;
            string setPath = AssetDatabase.GetAssetPath(set);
            foreach (var old in AssetDatabase.LoadAllAssetRepresentationsAtPath(setPath))
                if (old is Sprite) Object.DestroyImmediate(old, true);
            set.clips.Clear();
            set.mirrorRightForLeft = true;

            foreach (var a in Anims)
            {
                string path = SheetPath(who, a.file);
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (tex == null) continue;
                int cell = tex.height / 4;
                if (cell <= 0 || tex.width < cell || tex.height % 4 != 0 || tex.width % cell != 0)
                    Debug.LogWarning($"{path}: expected 4 rows of square cells (height divisible by 4, width a multiple of the cell). Using {cell}px cells.");
                if (cell <= 0) continue;
                int cols = tex.width / cell;
                for (int r = 0; r < 4; r++)
                {
                    var frames = new List<Sprite>();
                    for (int c = 0; c < cols; c++)
                    {
                        // Texture rows start at the bottom; sheet rows start at the top.
                        var rect = new Rect(c * cell, tex.height - (r + 1) * cell, cell, cell);
                        if (IsEmpty(tex, rect)) continue;
                        var sprite = Sprite.Create(tex, rect, new Vector2(0.5f, (float)FeetFromBottom / cell), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                        sprite.name = $"{who}_{a.file}_{Rows[r]}_{c}";
                        AssetDatabase.AddObjectToAsset(sprite, set);
                        frames.Add(sprite);
                    }
                    if (frames.Count == 0) continue;
                    set.clips.Add(new DirectionalClip { state = a.state, facing = Rows[r], frames = frames.ToArray(), framesPerSecond = a.fps, loop = a.loop });
                }
            }
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return true;
        }

        /// <summary>
        /// Cuts a horizontal effect strip (square frames, frame size = strip height) into sprites saved
        /// inside <paramref name="owner"/>. Returns an empty array when the file isn't there.
        /// </summary>
        public static Sprite[] Strip(string path, Object owner, string name)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null || owner == null) return new Sprite[0];
            int cell = tex.height;
            if (tex.width % cell != 0) Debug.LogWarning($"{path}: expected a row of square frames (width a multiple of the height).");
            int n = Mathf.Max(1, tex.width / cell);
            var list = new List<Sprite>();
            for (int c = 0; c < n; c++)
            {
                var s = Sprite.Create(tex, new Rect(c * cell, 0, cell, cell), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                s.name = $"{name}_{c}";
                AssetDatabase.AddObjectToAsset(s, owner);
                list.Add(s);
            }
            return list.ToArray();
        }

        /// <summary>Removes sprites an earlier build saved inside <paramref name="owner"/>.</summary>
        public static void ClearSprites(Object owner)
        {
            foreach (var old in AssetDatabase.LoadAllAssetRepresentationsAtPath(AssetDatabase.GetAssetPath(owner)))
                if (old is Sprite) Object.DestroyImmediate(old, true);
        }

        /// <summary>The first idle (or walk) frame facing down, for things that show one still pose.</summary>
        public static Sprite FirstFrame(SpriteAnimationSet set)
        {
            if (set == null) return null;
            foreach (var want in new[] { AnimState.Idle, AnimState.Walk })
                foreach (var c in set.clips)
                    if (c.state == want && c.facing == Facing.Down && c.frames != null && c.frames.Length > 0) return c.frames[0];
            foreach (var c in set.clips) if (c.frames != null && c.frames.Length > 0) return c.frames[0];
            return null;
        }

        static bool IsEmpty(Texture2D tex, Rect r)
        {
            if (!tex.isReadable) return false;
            var px = tex.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height);
            for (int i = 0; i < px.Length; i++) if (px[i].a > 0.02f) return false;
            return true;
        }
    }
}
