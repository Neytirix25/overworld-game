using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Builds map sections from the designer's painted maps (see MAP_SPEC.md).
    /// Each folder under Maps/Real or Maps/Astral holds ground.png, optional overhead.png,
    /// collision.png, optional markers.png and section.txt. A Real and an Astral folder with the
    /// same name are a pair that lines up tile for tile; the Astral Plane sits AstralOffsetY tiles away.
    /// </summary>
    public static partial class DemoBuilder
    {
        public const string MapsRoot = EditorUtil.Root + "/Maps";
        /// <summary>The Astral Plane's maps are placed this many tiles below the kingdom's.</summary>
        public const int AstralOffsetY = -1000;
        const int TilePx = 32;
        /// <summary>A full-size collision picture is read in cells this many to a tile (8 pixels each).</summary>
        const int FineCells = 4;
        static Tilemap fineWalls;

        enum Mark { None, PlayerStart, AreaStart, Checkpoint, Spawn, Chest, Rift, Person, Crate, Wood, Stone, Metal, Psycrystal, WarmLight, Shade }

        static readonly (Color32 color, Mark mark)[] MarkColors =
        {
            (new Color32(0xFF, 0x80, 0x00, 0xFF), Mark.PlayerStart),
            (new Color32(0x00, 0x00, 0xFF, 0xFF), Mark.AreaStart),
            (new Color32(0x00, 0xFF, 0x00, 0xFF), Mark.Checkpoint),
            (new Color32(0xFF, 0x00, 0x00, 0xFF), Mark.Spawn),
            (new Color32(0xFF, 0xFF, 0x00, 0xFF), Mark.Chest),
            (new Color32(0x00, 0xFF, 0xFF, 0xFF), Mark.Rift),
            (new Color32(0xFF, 0x00, 0xFF, 0xFF), Mark.Person),
            (new Color32(0x80, 0x00, 0xFF, 0xFF), Mark.Crate),
            (new Color32(0xA0, 0x52, 0x2D, 0xFF), Mark.Wood),
            (new Color32(0x80, 0x80, 0x80, 0xFF), Mark.Stone),
            (new Color32(0x40, 0x40, 0x40, 0xFF), Mark.Metal),
            (new Color32(0x00, 0xFF, 0x80, 0xFF), Mark.Psycrystal),
            (new Color32(0xFF, 0xC0, 0x80, 0xFF), Mark.WarmLight),
            (new Color32(0x30, 0x40, 0x60, 0xFF), Mark.Shade),
        };

        class MapFolder
        {
            public string path, folderName;
            public WorldPlane plane;
            public Dictionary<string, string> settings;
            public int x0, y0, w, h;
            public MapSection section;
            public bool[,] blocked;
        }

        static List<MapFolder> MapFolders()
        {
            var list = new List<MapFolder>();
            foreach (var (sub, plane) in new[] { ("Real", WorldPlane.Real), ("Astral", WorldPlane.Astral) })
            {
                string dir = $"{MapsRoot}/{sub}";
                if (!Directory.Exists(dir)) continue;
                var dirs = Directory.GetDirectories(dir);
                System.Array.Sort(dirs, System.StringComparer.Ordinal);
                foreach (var d in dirs)
                {
                    string p = d.Replace('\\', '/');
                    if (LayerFiles(p, "ground").Count == 0) { Debug.LogWarning($"[Overworld] {p} has no ground.png or ground_01.png, so it was skipped."); continue; }
                    list.Add(new MapFolder { path = p, folderName = Path.GetFileName(p), plane = plane, settings = ReadSettings(p + "/section.txt") });
                }
            }
            return list;
        }

        static Dictionary<string, string> ReadSettings(string path)
        {
            var d = new Dictionary<string, string>();
            if (!File.Exists(path)) return d;
            foreach (var raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int i = line.IndexOf(':');
                if (i <= 0) continue;
                d[line.Substring(0, i).Trim().ToLowerInvariant()] = line.Substring(i + 1).Trim();
            }
            return d;
        }

        static string Setting(MapFolder m, string key, string fallback) =>
            m.settings.TryGetValue(key, out var v) && v.Length > 0 ? v : fallback;

        static int IntSetting(MapFolder m, string key) =>
            int.TryParse(Setting(m, key, "0"), out int v) ? v : 0;

        static void BuildFromMaps(List<MapFolder> maps, Transform player, WorldManager world)
        {
            fineWalls = null;
            var blocker = BlockerTile();
            var blockedWorld = new HashSet<Vector2Int>();
            var rifts = new List<(MapFolder map, GameObject rift, Vector2Int tile)>();
            Vector3? playerStart = null;
            MapSection startSection = null;
            int people = 0;

            foreach (var m in maps)
            {
                var groundFiles = LayerFiles(m.path, "ground");
                var groundTex = AssetDatabase.LoadAssetAtPath<Texture2D>(groundFiles[0]);
                if (groundTex == null) continue;
                if (groundTex.width % TilePx != 0 || groundTex.height % TilePx != 0)
                    Debug.LogWarning($"[Overworld] {groundFiles[0]} is {groundTex.width}x{groundTex.height}; maps should be whole tiles (multiples of 32 px).");
                m.w = Mathf.Max(1, groundTex.width / TilePx);
                m.h = Mathf.Max(1, groundTex.height / TilePx);
                m.x0 = IntSetting(m, "x");
                m.y0 = IntSetting(m, "y") + (m.plane == WorldPlane.Astral ? AstralOffsetY : 0);
                string name = Setting(m, "name", m.folderName);
                bool encounters = Setting(m, "encounters", "on").ToLowerInvariant() != "off";
                var zone = FindZone(Setting(m, "zone", ""), m.plane);

                var s = Section(name, zone, m.plane, m.x0, m.y0, m.w, m.h, player, !encounters);
                m.section = s;
                float fps = float.TryParse(Setting(m, "fps", "8"), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : 8f;
                MapPicture(s.transform, "ground", groundFiles, m.x0, m.y0, "Ground", fps);
                MapPicture(s.transform, "overhead", LayerFiles(m.path, "overhead"), m.x0, m.y0, "Overhead", fps);

                // Props cut out of the map (trees, lampposts, fountains): Y-sorted against the player.
                Props(m, s.transform, fps);

                // Collision: painted tiles are blocked. A full-size collision picture is read at a quarter tile
                // (8 pixels), so a trunk or a wall face can be blocked exactly; a one-pixel-per-tile picture blocks whole tiles.
                m.blocked = ReadBlocked(m.path + "/collision.png", m.w, m.h);
                var fine = ReadBlockedFine(m.path + "/collision.png", m.w, m.h);
                for (int tx = 0; tx < m.w; tx++)
                    for (int ty = 0; ty < m.h; ty++)
                        if (m.blocked[tx, ty])
                        {
                            if (fine == null) walls.SetTile(new Vector3Int(m.x0 + tx, m.y0 + ty, 0), blocker);
                            blockedWorld.Add(new Vector2Int(m.x0 + tx, m.y0 + ty));
                        }
                if (fine != null)
                {
                    if (fineWalls == null)
                    {
                        var fineGrid = new GameObject("Fine Collision Grid").AddComponent<Grid>();
                        fineGrid.cellSize = new Vector3(1f / FineCells, 1f / FineCells, 0);
                        fineWalls = MakeMap(fineGrid, "Walls (quarter tiles)", "Objects", false, true);
                    }
                    for (int fx = 0; fx < fine.GetLength(0); fx++)
                        for (int fy = 0; fy < fine.GetLength(1); fy++)
                            if (fine[fx, fy]) fineWalls.SetTile(new Vector3Int(m.x0 * FineCells + fx, m.y0 * FineCells + fy, 0), blocker);
                }

                // Training yard (section.txt "training: left, top, right, bottom" in tiles, counted from the
                // picture's top-left corner like the other map files).
                var training = Setting(m, "training", "");
                if (training.Length > 0) TrainingYardFor(m, training, s.transform);

                // Markers.
                foreach (var (mark, tx, ty) in ReadMarks(m.path + "/markers.png", m.w, m.h))
                {
                    float x = m.x0 + tx + 0.5f, y = m.y0 + ty + 0.15f;
                    switch (mark)
                    {
                        case Mark.PlayerStart: playerStart = new Vector3(x, y, 0); startSection = s; break;
                        case Mark.AreaStart: s.areaStart = Marker("Area start", x, y, s.transform); break;
                        case Mark.Checkpoint: Place(pf.checkpoint, x, y, "Checkpoint", s.transform); break;
                        case Mark.Spawn: s.spawnPoints.Add(Marker("Spawn point", x, y, s.transform)); break;
                        case Mark.Chest: Place(pf.chest, x, y, "Chest", s.transform).GetComponent<Chest>().loot = data.chestLoot; break;
                        case Mark.Crate: Place(pf.crate, x, y, "Crate", s.transform); break;
                        case Mark.Wood: Place(pf.barricades[(int)MaterialTier.Wood], x, y, "Wooden Barricade", s.transform); break;
                        case Mark.Stone: Place(pf.barricades[(int)MaterialTier.Stone], x, y, "Stone Barricade", s.transform); break;
                        case Mark.Metal: Place(pf.barricades[(int)MaterialTier.Metal], x, y, "Metal Barricade", s.transform); break;
                        case Mark.Psycrystal: Place(pf.barricades[(int)MaterialTier.Psycrystal], x, y, "Psycrystal Barricade", s.transform); break;
                        case Mark.WarmLight: TintZone.Warm(new Vector2(x, y + 0.35f), s.transform); break;
                        case Mark.Shade: TintZone.Shade(new Vector2(x, y + 0.35f), s.transform); break;
                        case Mark.Person:
                        {
                            people++;
                            var npc = Place(pf.npc, x, y, $"Person {people} ({name})", s.transform);
                            npc.GetComponent<Npc>().displayName = "Townsperson";
                            break;
                        }
                        case Mark.Rift:
                            rifts.Add((m, Place(pf.rift, x, m.y0 + ty, m.plane == WorldPlane.Real ? "Rift to the Astral Plane" : "Rift to the Kingdom", s.transform),
                                new Vector2Int(m.x0 + tx, m.y0 + ty)));
                            break;
                    }
                }
                if (s.areaStart == null) s.areaStart = Marker("Area start", m.x0 + m.w / 2f, m.y0 + m.h / 2f, s.transform);
            }

            // Rifts lead to the same tile on the other plane, one tile south (or the nearest open tile).
            foreach (var (m, rift, tile) in rifts)
            {
                int dy = m.plane == WorldPlane.Real ? AstralOffsetY : -AstralOffsetY;
                var want = new Vector2Int(tile.x, tile.y + dy - 1);
                var other = MapAt(maps, want);
                if (other == null)
                {
                    Debug.LogWarning($"[Overworld] The rift in {m.path} has no map on the other plane at the same spot, so it leads nowhere yet.");
                    continue;
                }
                var spot = NearestOpen(want, other, blockedWorld);
                var arrive = Marker($"Arrive from {rift.name}", spot.x + 0.5f, spot.y + 0.15f, other.section.transform);
                rift.GetComponent<AstralRift>().destination = arrive;
            }

            if (maps.Count > 0 && maps[0].section != null)
            {
                if (startSection == null)
                {
                    startSection = maps.Find(mm => mm.plane == WorldPlane.Real && mm.section != null)?.section ?? maps[0].section;
                    playerStart = startSection.areaStart.position;
                }
                world.startingSection = startSection;
                player.position = playerStart.Value;
            }
            Debug.Log($"[Overworld] Built {maps.Count} map section(s) from {MapsRoot}.");
        }

        /// <summary>Blocked quarter-tile cells, counted from the bottom-left, or null when the picture is one pixel per tile.</summary>
        static bool[,] ReadBlockedFine(string path, int w, int h)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null || !tex.isReadable || tex.width != w * TilePx || tex.height != h * TilePx) return null;
            int cell = TilePx / FineCells;
            var px = tex.GetPixels32();
            var result = new bool[w * FineCells, h * FineCells];
            for (int fx = 0; fx < w * FineCells; fx++)
                for (int fy = 0; fy < h * FineCells; fy++)
                {
                    int painted = 0;
                    for (int x = fx * cell; x < (fx + 1) * cell; x++)
                        for (int y = fy * cell; y < (fy + 1) * cell; y++) if (px[y * tex.width + x].a > 127) painted++;
                    result[fx, fy] = painted * 2 >= cell * cell;
                }
            return result;
        }

        /// <summary>
        /// Pictures in the section's props folder: each one is a full-size canvas (like overhead.png) holding one
        /// object, such as a tree or a lamppost. It draws on the Objects layer and sorts at its lowest pixels, so the
        /// player walks in front of it below that line and behind it above. Numbered frames (tree_01.png,
        /// tree_02.png, ...) loop at the section's fps. Its footprint still comes from collision.png.
        /// </summary>
        static void Props(MapFolder m, Transform parent, float fps)
        {
            string dir = m.path + "/props";
            if (!Directory.Exists(dir)) return;
            var groups = new SortedDictionary<string, List<string>>(System.StringComparer.Ordinal);
            foreach (var f in Directory.GetFiles(dir, "*.png"))
            {
                string stem = Path.GetFileNameWithoutExtension(f);
                int us = stem.LastIndexOf('_');
                string key = us > 0 && int.TryParse(stem.Substring(us + 1), out _) ? stem.Substring(0, us) : stem;
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<string>();
                list.Add(f.Replace('\\', '/'));
            }
            foreach (var kv in groups)
            {
                kv.Value.Sort(System.StringComparer.Ordinal);
                var sprites = new List<Sprite>();
                foreach (var f in kv.Value) { var sp = AssetDatabase.LoadAssetAtPath<Sprite>(f); if (sp != null) sprites.Add(sp); }
                if (sprites.Count == 0) continue;
                var first = sprites[0];
                var go = new GameObject("Prop: " + kv.Key) { layer = OverworldSetup.PropsLayer };
                go.transform.SetParent(parent, false);
                // The sprite's pivot is its base, so the object stands where that base is on the map.
                go.transform.position = new Vector3(m.x0 + first.pivot.x / first.pixelsPerUnit, m.y0 + first.pivot.y / first.pixelsPerUnit, 0);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = first;
                sr.sortingLayerName = "Objects";
                sr.spriteSortPoint = SpriteSortPoint.Pivot;
                if (sprites.Count > 1)
                {
                    var anim = go.AddComponent<MapAnimation>();
                    anim.frames = sprites.ToArray();
                    anim.framesPerSecond = fps;
                }
            }
        }

        static void TrainingYardFor(MapFolder m, string rect, Transform parent)
        {
            var parts = rect.Split(',');
            if (parts.Length != 4) { Debug.LogWarning($"[Overworld] {m.path}/section.txt: training needs left, top, right, bottom in tiles."); return; }
            var v = new int[4];
            for (int i = 0; i < 4; i++) if (!int.TryParse(parts[i].Trim(), out v[i])) { Debug.LogWarning($"[Overworld] {m.path}/section.txt: training has a value that isn't a whole number."); return; }
            float xMin = m.x0 + v[0], xMax = m.x0 + v[2] + 1;
            float yMin = m.y0 + (m.h - 1 - v[3]), yMax = m.y0 + (m.h - v[1]);
            var go = new GameObject("Training Yard");
            go.transform.SetParent(parent, false);
            var yard = go.AddComponent<TrainingYard>();
            yard.area = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            yard.enemyPrefab = pf.enemy; yard.npcPrefab = pf.npc; yard.cratePrefab = pf.crate; yard.cartPrefab = pf.cart;
            yard.enemy = data.banditCutthroat; yard.heavyEnemy = data.banditBrute; yard.enemyFaction = data.bandits;
            yard.targetLook = data.banditBrute != null && data.banditBrute.animationSet != null ? data.banditBrute.animationSet : data.enemyAnim;
            yard.dummySprite = PlaceholderArt.Sprite("Props/training_dummy.png");
            // Laid out after the lead designer's mockup: crates by the tree, a lone crate, two targets at the back
            // right, the cart at the front right as the rank test, and room in the middle.
            yard.startingLayout = new List<TrainingYard.Placement>
            {
                new TrainingYard.Placement { kind = TrainingYard.Kind.LightCrate, at = new Vector2(0.08f, 0.72f) },
                new TrainingYard.Placement { kind = TrainingYard.Kind.HeavyCrate, at = new Vector2(0.16f, 0.62f) },
                new TrainingYard.Placement { kind = TrainingYard.Kind.LightCrate, at = new Vector2(0.3f, 0.5f) },
                new TrainingYard.Placement { kind = TrainingYard.Kind.Target, at = new Vector2(0.8f, 0.78f) },
                new TrainingYard.Placement { kind = TrainingYard.Kind.Target, at = new Vector2(0.9f, 0.62f) },
                new TrainingYard.Placement { kind = TrainingYard.Kind.Cart, at = new Vector2(0.8f, 0.18f) },
            };
            yard.spawnPoints = new List<TrainingYard.SpawnPoint>
            {
                new TrainingYard.SpawnPoint { name = "entry", at = new Vector2(0.5f, 0.15f) },
                new TrainingYard.SpawnPoint { name = "enemies", at = new Vector2(0.65f, 0.55f) },
                new TrainingYard.SpawnPoint { name = "targets", at = new Vector2(0.55f, 0.8f) },
                new TrainingYard.SpawnPoint { name = "people", at = new Vector2(0.3f, 0.25f) },
                new TrainingYard.SpawnPoint { name = "props", at = new Vector2(0.4f, 0.65f) },
                new TrainingYard.SpawnPoint { name = "cart", at = new Vector2(0.6f, 0.2f) },
            };
            // A lantern's warm light and the tree's shade, so tint can be checked side by side.
            TintZone.Warm(yard.Point(new Vector2(0.95f, 0.35f)), go.transform);
            TintZone.Shade(yard.Point(new Vector2(0.03f, 0.45f)), go.transform);
            Debug.Log($"[Overworld] Training yard in {m.path} at {yard.area}.");
        }

        static MapFolder MapAt(List<MapFolder> maps, Vector2Int t)
        {
            foreach (var m in maps)
                if (m.section != null && t.x >= m.x0 && t.x < m.x0 + m.w && t.y >= m.y0 && t.y < m.y0 + m.h) return m;
            return null;
        }

        static Vector2Int NearestOpen(Vector2Int want, MapFolder m, HashSet<Vector2Int> blocked)
        {
            for (int r = 0; r <= 6; r++)
                for (int dx = -r; dx <= r; dx++)
                    for (int dy = -r; dy <= r; dy++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != r) continue;
                        var t = new Vector2Int(want.x + dx, want.y + dy);
                        bool inside = t.x >= m.x0 && t.x < m.x0 + m.w && t.y >= m.y0 && t.y < m.y0 + m.h;
                        if (inside && !blocked.Contains(t)) return t;
                    }
            return want;
        }

        /// <summary>
        /// A layer's pictures: numbered frames (ground_01.png, ground_02.png, ...) in number order,
        /// or else the single picture (ground.png). Empty when the layer has neither.
        /// </summary>
        static List<string> LayerFiles(string folder, string layer)
        {
            var frames = new List<(int n, string path)>();
            foreach (var f in Directory.GetFiles(folder, layer + "_*.png"))
            {
                string stem = Path.GetFileNameWithoutExtension(f).Substring(layer.Length + 1);
                if (int.TryParse(stem, out int n)) frames.Add((n, f.Replace('\\', '/')));
            }
            frames.Sort((a, b) => a.n.CompareTo(b.n));
            var list = new List<string>();
            foreach (var fr in frames) list.Add(fr.path);
            if (list.Count == 0 && File.Exists($"{folder}/{layer}.png")) list.Add($"{folder}/{layer}.png");
            return list;
        }

        static void MapPicture(Transform parent, string name, List<string> files, int x0, int y0, string layer, float fps)
        {
            var sprites = new List<Sprite>();
            foreach (var f in files) { var sp = AssetDatabase.LoadAssetAtPath<Sprite>(f); if (sp != null) sprites.Add(sp); }
            if (sprites.Count == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x0, y0, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprites[0];
            sr.sortingLayerName = layer;
            if (sprites.Count > 1)
            {
                var anim = go.AddComponent<MapAnimation>();
                anim.frames = sprites.ToArray();
                anim.framesPerSecond = fps;
            }
        }

        /// <summary>One cell per tile, counted from the bottom-left. Works with a full-size picture or one pixel per tile.</summary>
        static bool[,] ReadBlocked(string path, int w, int h)
        {
            var result = new bool[w, h];
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) { Debug.LogWarning($"[Overworld] {path} is missing, so the whole section is walkable."); return result; }
            if (!tex.isReadable) { Debug.LogWarning($"[Overworld] {path} isn't readable; reimport it."); return result; }
            var px = tex.GetPixels32();
            for (int tx = 0; tx < w; tx++)
                for (int ty = 0; ty < h; ty++)
                {
                    TileRect(tex, w, h, tx, ty, out int x0, out int y0, out int x1, out int y1);
                    int painted = 0, total = 0;
                    for (int x = x0; x < x1; x++)
                        for (int y = y0; y < y1; y++) { total++; if (px[y * tex.width + x].a > 127) painted++; }
                    result[tx, ty] = total > 0 && painted * 2 >= total;
                }
            return result;
        }

        static List<(Mark mark, int tx, int ty)> ReadMarks(string path, int w, int h)
        {
            var list = new List<(Mark, int, int)>();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) return list;
            if (!tex.isReadable) { Debug.LogWarning($"[Overworld] {path} isn't readable; reimport it."); return list; }
            var px = tex.GetPixels32();
            // Top to bottom, then left to right within a row, so people are numbered in reading order.
            for (int ty = h - 1; ty >= 0; ty--)
                for (int tx = 0; tx < w; tx++)
                {
                    TileRect(tex, w, h, tx, ty, out int x0, out int y0, out int x1, out int y1);
                    var found = Mark.None;
                    for (int x = x0; x < x1 && found == Mark.None; x++)
                        for (int y = y0; y < y1 && found == Mark.None; y++)
                            found = MarkOf(px[y * tex.width + x]);
                    if (found != Mark.None) list.Add((found, tx, ty));
                }
            return list;
        }

        static void TileRect(Texture2D tex, int w, int h, int tx, int ty, out int x0, out int y0, out int x1, out int y1)
        {
            x0 = tx * tex.width / w; x1 = Mathf.Max(x0 + 1, (tx + 1) * tex.width / w);
            y0 = ty * tex.height / h; y1 = Mathf.Max(y0 + 1, (ty + 1) * tex.height / h);
            x1 = Mathf.Min(x1, tex.width); y1 = Mathf.Min(y1, tex.height);
        }

        static Mark MarkOf(Color32 c)
        {
            if (c.a < 250) return Mark.None;
            foreach (var (color, mark) in MarkColors)
                if (Mathf.Abs(c.r - color.r) <= 8 && Mathf.Abs(c.g - color.g) <= 8 && Mathf.Abs(c.b - color.b) <= 8) return mark;
            return Mark.None;
        }

        static TileBase BlockerTile()
        {
            return EditorUtil.Asset<Tile>(EditorUtil.Root + "/Data/Tiles/MapBlocker.asset", t =>
            {
                t.sprite = null;
                t.colliderType = Tile.ColliderType.Grid;
            });
        }

        static ZoneDefinition FindZone(string zoneName, WorldPlane plane)
        {
            if (string.IsNullOrEmpty(zoneName)) return null;
            string key = zoneName.Replace(" ", "").ToLowerInvariant();
            foreach (var guid in AssetDatabase.FindAssets("t:ZoneDefinition", new[] { EditorUtil.Root + "/Data/Zones" }))
            {
                var z = AssetDatabase.LoadAssetAtPath<ZoneDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (z == null) continue;
                if (z.name.ToLowerInvariant() == key || z.displayName.Replace(" ", "").ToLowerInvariant() == key) return z;
            }
            // A new zone starts with no encounter parties; its rates and parties are set later.
            string safe = zoneName.Replace(" ", "");
            foreach (char c in Path.GetInvalidFileNameChars()) safe = safe.Replace(c.ToString(), "");
            return EditorUtil.Asset<ZoneDefinition>($"{EditorUtil.Root}/Data/Zones/{safe}.asset", z =>
            {
                z.displayName = zoneName;
                z.plane = plane;
            });
        }
    }
}
