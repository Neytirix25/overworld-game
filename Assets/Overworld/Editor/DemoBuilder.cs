using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Builds prefabs and a three-section demo scene:
    ///   Monastery Courtyard (home base, no encounters) -> walk east -> Road to the Capital (encounters, a cart
    ///   that needs Telekinesis II, barricades for Project, a mind-readable warden) and, through a rift,
    ///   the Astral Monastery (own palette, frequent encounters, astral damage bonus).
    /// </summary>
    public static partial class DemoBuilder
    {
        public const string ScenePath = EditorUtil.Root + "/Scenes/Demo.unity";
        const string PrefabDir = EditorUtil.Root + "/Prefabs";
        const float OrthoSize = 5.625f; // 360 px tall / (2 * 32 px per unit)

        class Prefabs
        {
            public GameObject player, enemy, npc, lootBag, crate, cart, chest, upgrader, rift, checkpoint;
            public GameObject[] barricades = new GameObject[5];
        }

        static Tilemap ground, detail, walls, objects, overhead;
        static Prefabs pf;
        static DefaultData.Set data;

        public static void Build(DefaultData.Set d)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            data = d;
            pf = MakePrefabs(d);
            MakeDatabase(d);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var systems = new GameObject("Systems");
            systems.AddComponent<GameInput>();
            systems.AddComponent<StoryFlags>();
            systems.AddComponent<EncounterDirector>();
            var world = systems.AddComponent<WorldManager>();
            systems.AddComponent<RespawnManager>();
            var planes = systems.AddComponent<PlaneManager>();
            var hud = systems.AddComponent<DebugHud>();
            systems.AddComponent<TestMenu>();
            hud.testRelic = d.shard;
            hud.testFoci = new[] { d.greatswordFocus, d.rapierFocus, d.emberFocus };
            TouchUIBuilder.Build();

            // Camera: pixel perfect at 640x360, Cinemachine brain blending between section cameras.
            var camGO = new GameObject("Main Camera") { tag = "MainCamera" };
            camGO.transform.position = new Vector3(0, 0, -10);
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = OrthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.05f, 0.09f);
            camGO.AddComponent<AudioListener>();
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var ppc = camGO.AddComponent<UnityEngine.Rendering.Universal.PixelPerfectCamera>();
            ppc.assetsPPU = 32;
            ppc.refResolutionX = 640;
            ppc.refResolutionY = 360;
            ppc.gridSnapping = UnityEngine.Rendering.Universal.PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
            var brain = camGO.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.6f);
            world.brain = brain;

            // Lighting and the Astral look.
            var lightGO = new GameObject("Global Light 2D");
            var light = lightGO.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            ApplyLightToAllSortingLayers(light);
            planes.globalLight = light;
            planes.astralVolume = MakeAstralVolume();
            planes.astralParticles = MakeAstralMotes(camGO.transform);

            // Tilemaps: ground, detail, walls (collide, Y-sorted), objects (Y-sorted), overhead (always on top).
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.cellSize = Vector3.one;
            ground = MakeMap(grid, "Ground", "Ground", false, false);
            detail = MakeMap(grid, "GroundDetail", "GroundDetail", false, false);
            walls = MakeMap(grid, "Walls", "Objects", true, true);
            objects = MakeMap(grid, "Objects", "Objects", true, true);
            overhead = MakeMap(grid, "Overhead", "Overhead", false, false);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(pf.player);
            player.transform.position = new Vector3(5.5f, 4f, 0);

            // The designer's own maps (MAP_SPEC.md) replace the demo sections when any exist.
            var maps = MapFolders();
            if (maps.Count > 0) BuildFromMaps(maps, player.transform, world);
            else
            {
                var courtyard = BuildCourtyard(player.transform);
                var road = BuildRoad(player.transform);
                var astral = BuildAstral(player.transform);
                world.startingSection = courtyard;

                // Rifts between the courtyard and its astral counterpart.
                var riftA = Place(pf.rift, 20.5f, 9f, "Rift to the Astral Plane");
                var riftB = Place(pf.rift, 20.5f, -21f, "Rift to the Kingdom");
                var arriveAstral = new GameObject("Arrive (Astral)").transform; arriveAstral.position = new Vector3(18.5f, -22f);
                var arriveReal = new GameObject("Arrive (Kingdom)").transform; arriveReal.position = new Vector3(18.5f, 8f);
                riftA.GetComponent<AstralRift>().destination = arriveAstral;
                riftB.GetComponent<AstralRift>().destination = arriveReal;
                arriveAstral.SetParent(astral.transform, true);
                arriveReal.SetParent(courtyard.transform, true);
            }

            RecordPrefabOverrides();
            EditorUtil.EnsureFolder(EditorUtil.Root + "/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Debug.Log("[Overworld] Demo scene built at " + ScenePath);
        }

        // ================================================================== sections

        static MapSection BuildCourtyard(Transform player)
        {
            int x0 = 0, y0 = 0, w = 24, h = 14;
            FillGround(x0, y0, w, h, "Grass", "Grass2");
            for (int x = x0 + 2; x < x0 + w; x++) { Paint(ground, x, 6, "Path"); Paint(ground, x, 7, "Path"); }
            for (int y = y0 + 2; y < y0 + h - 2; y++) { Paint(ground, 11, y, "Path"); Paint(ground, 12, y, "Path"); }
            Border(x0, y0, w, h, "Wall", eastGap: new[] { 6, 7 });
            foreach (var (tx, ty) in new[] { (4, 10), (7, 11), (17, 3), (16, 11), (3, 2) }) Tree(tx, ty);
            ScatterFlowers(x0, y0, w, h, 14, 1);

            var s = Section("Monastery Courtyard", data.monastery, WorldPlane.Real, x0, y0, w, h, player, true);
            s.areaStart = Marker("Area start", 3.5f, 6.5f, s.transform);

            Place(pf.checkpoint, 6.5f, 8f, "Checkpoint", s.transform);

            var sister = Place(pf.npc, 9.5f, 9f, "Sister Maren", s.transform);
            SetNpcSprite(sister, "Maren");
            var n = sister.GetComponent<Npc>();
            n.displayName = "Sister Maren";
            n.lines = new List<string> { "Welcome home. The Monastery has seen better days, but it still stands.", "Try lifting the crates on the road east. Gently." };
            var mr = sister.GetComponent<MindReadable>();
            mr.displayName = "Sister Maren";
            mr.thoughts = new List<Thought>
            {
                new Thought { requiredRank = 1, text = "I hope the roof holds through the winter. We need gold for repairs." },
                new Thought { requiredRank = 2, text = "The old abbot hid something behind the purple crystal on the road. I never told anyone.", setsFlag = "Clue_CrystalCache" },
            };
            sister.GetComponent<CompelTarget>().compelAvailable = false;

            var smith = Place(pf.upgrader, 14.5f, 9.5f, "Monastery Smith", s.transform);
            SetNpcSprite(smith, "Smith");
            var anvil = new GameObject("Anvil");
            anvil.transform.SetParent(s.transform, false);
            anvil.transform.position = new Vector3(16f, 9.3f, 0);
            RootSprite(anvil, "Props/anvil.png");
            var anvilCol = anvil.AddComponent<BoxCollider2D>();
            anvilCol.size = new Vector2(0.9f, 0.4f); anvilCol.offset = new Vector2(0, 0.2f);
            smith.GetComponent<GearUpgrader>().displayName = "Monastery Smith";

            var chest = Place(pf.chest, 2.5f, 11f, "Courtyard Chest", s.transform);
            chest.GetComponent<Chest>().loot = data.chestLoot;

            // Ruin dressing from the art references.
            Decor("brazier", 10.2f, 11.6f, s.transform);
            Decor("brazier", 13.8f, 11.6f, s.transform);
            Decor("pillar", 21.5f, 12.2f, s.transform);
            Decor("pillar_broken", 21.5f, 2.2f, s.transform);
            return s;
        }

        static MapSection BuildRoad(Transform player)
        {
            int x0 = 24, y0 = 0, w = 24, h = 14;
            FillGround(x0, y0, w, h, "Grass", "Grass2");
            for (int x = x0; x < x0 + w; x++) { Paint(ground, x, 6, "Path"); Paint(ground, x, 7, "Path"); }
            Border(x0, y0, w, h, "Wall", westGap: new[] { 6, 7 });

            // Side area to the north, blocked by a cart that needs Telekinesis II.
            for (int x = x0 + 1; x < x0 + w - 1; x++) if (x != 35 && x != 36) Paint(walls, x, 10, "Wall");
            // Two alcoves to the south: wood and stone barricades for Project.
            Alcove(27, 1, 29);
            Alcove(39, 1, 41);
            Tree(45, 8);
            ScatterFlowers(x0, y0, w, h, 10, 2);

            var s = Section("Road to the Capital", data.capitalRoad, WorldPlane.Real, x0, y0, w, h, player, false);
            s.areaStart = Marker("Area start", 25.5f, 6.5f, s.transform);
            foreach (var (sx, sy) in new[] { (44f, 8.5f), (31f, 8.5f), (42f, 3f) })
                s.spawnPoints.Add(Marker("Spawn point", sx, sy, s.transform));

            var cart = Place(pf.cart, 36f, 10f, "Heavy Cart", s.transform);
            cart.GetComponent<Liftable>().weight = 5f; // over the rank 1 limit, under rank 2

            foreach (var (cx, cy) in new[] { (26.5f, 8.2f), (27.5f, 8.2f), (26.5f, 9f), (33.5f, 2f), (34.5f, 2f) })
                Place(pf.crate, cx, cy, "Crate", s.transform);

            Place(pf.barricades[(int)MaterialTier.Wood], 28.5f, 4f, "Wooden Barricade", s.transform);
            Place(pf.barricades[(int)MaterialTier.Stone], 40.5f, 4f, "Stone Barricade", s.transform);
            var woodChest = Place(pf.chest, 28.5f, 1.5f, "Alcove Chest", s.transform);
            woodChest.GetComponent<Chest>().loot = data.chestLoot;
            var stoneChest = Place(pf.chest, 40.5f, 1.5f, "Alcove Chest", s.transform);
            stoneChest.GetComponent<Chest>().loot = data.chestLoot;

            // Behind the cart: a sentinel (mindless) and a psycrystal barricade (Project rank 4).
            var crystal = Place(pf.barricades[(int)MaterialTier.Psycrystal], 30.5f, 11f, "Psycrystal Barricade", s.transform);
            var br = crystal.GetComponent<Breakable>();
            br.drops = data.barricadeLoot; br.dropLevel = 3; br.setsFlagOnBreak = "Found_CrystalCache";
            Place(pf.barricades[(int)MaterialTier.Metal], 44.5f, 11f, "Metal Barricade", s.transform);
            Inhabitant(data.sentinel, data.bandits, 40.5f, 11.5f, s.transform, 2);

            // The usual inhabitants.
            Inhabitant(data.banditCutthroat, data.bandits, 44f, 3f, s.transform, 1);
            Inhabitant(data.banditCutthroat, data.bandits, 45f, 4f, s.transform, 1);

            var warden = Place(pf.npc, 38.5f, 8.2f, "Road Warden", s.transform);
            SetNpcSprite(warden, "Warden");
            var n = warden.GetComponent<Npc>();
            n.displayName = "Road Warden";
            n.lines = new List<string> { "Road's closed past the cart. Bandits up ahead, too.", "Got business in the capital? Then you'll know the word." };
            var mr = warden.GetComponent<MindReadable>();
            mr.displayName = "Road Warden";
            mr.thoughts = new List<Thought>
            {
                new Thought { requiredRank = 1, text = "If the captain asks, the password is 'larkspur'. Don't forget it again.", setsFlag = "Password_Larkspur" },
                new Thought { requiredRank = 3, text = "Those robed ones on the astral side... they asked about a psion. Asked about YOU." },
            };
            var ct = warden.GetComponent<CompelTarget>();
            ct.displayName = "Road Warden";
            ct.detection = CompelDetection.NoticesFirstUse;
            ct.effectDuration = 6f;
            ct.outcomeFlag = "Warden_LetPass";
            ct.detectedFlag = "Warden_Distrusts";
            ct.compelledLine = "...Fine. Go on through. I never saw you.";
            ct.detectedLine = "Hey. You got in my head back there. I'm reporting you.";
            return s;
        }

        static MapSection BuildAstral(Transform player)
        {
            int x0 = 0, y0 = -30, w = 24, h = 14;
            FillGround(x0, y0, w, h, "AstralGround", "AstralGround2", 11);   // glowing runes stay rare
            // The astral path tile is a light seam running north-south, so the east-west road turns it.
            for (int x = x0 + 2; x < x0 + w - 1; x++) { PaintTurned(ground, x, y0 + 6, "AstralPath"); PaintTurned(ground, x, y0 + 7, "AstralPath"); }
            for (int y = y0 + 2; y < y0 + h - 2; y++) { Paint(ground, 11, y, "AstralPath"); Paint(ground, 12, y, "AstralPath"); }
            Border(x0, y0, w, h, "AstralWall");
            for (int x = 15; x <= 18; x++) for (int y = y0 + 2; y <= y0 + 3; y++) Paint(walls, x, y, "AstralVoid");
            for (int x = 3; x <= 5; x++) Paint(walls, x, y0 + 10, "AstralVoid");

            var s = Section("Astral Monastery", data.astralCourtyard, WorldPlane.Astral, x0, y0, w, h, player, false);
            s.areaStart = Marker("Area start", 4.5f, y0 + 6.5f, s.transform);
            foreach (var (sx, sy) in new[] { (5f, y0 + 9f), (12f, y0 + 3f), (19f, y0 + 11f) })
                s.spawnPoints.Add(Marker("Spawn point", sx, sy, s.transform));
            Place(pf.checkpoint, 6.5f, y0 + 8f, "Astral Checkpoint", s.transform);

            Decor("crystal", 8.5f, y0 + 11.3f, s.transform);
            Decor("crystal", 15.5f, y0 + 10.3f, s.transform);
            Decor("crystal", 21.2f, y0 + 4.3f, s.transform);
            Decor("pillar_broken", 3.5f, y0 + 3.3f, s.transform);
            return s;
        }

        static MapSection Section(string name, ZoneDefinition zone, WorldPlane plane, int x0, int y0, int w, int h, Transform player, bool suppress)
        {
            var go = new GameObject("Section: " + name) { layer = OverworldSetup.SectionLayer };
            var poly = go.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            poly.points = new[] { new Vector2(x0, y0), new Vector2(x0 + w, y0), new Vector2(x0 + w, y0 + h), new Vector2(x0, y0 + h) };
            var s = go.AddComponent<MapSection>();
            s.displayName = name; s.zone = zone; s.plane = plane; s.suppressEncounters = suppress;

            var camGO = new GameObject("Section Camera");
            camGO.transform.SetParent(go.transform, false);
            camGO.transform.position = new Vector3(x0 + w / 2f, y0 + h / 2f, -10);
            var vcam = camGO.AddComponent<CinemachineCamera>();
            var lens = LensSettings.Default;
            lens.OrthographicSize = OrthoSize;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            vcam.Lens = lens;
            vcam.Follow = player;
            var composer = camGO.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.Damping = new Vector3(0.3f, 0.3f, 0f);
            var confiner = camGO.AddComponent<CinemachineConfiner2D>();
            confiner.BoundingShape2D = poly;
            camGO.AddComponent<CinemachinePixelPerfect>();
            s.sectionCamera = vcam;
            return s;
        }

        // ================================================================== painting helpers

        static Tilemap MakeMap(Grid grid, string name, string sortingLayer, bool individual, bool collide)
        {
            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            var tm = go.AddComponent<Tilemap>();
            var tr = go.AddComponent<TilemapRenderer>();
            tr.sortingLayerName = sortingLayer;
            tr.mode = individual ? TilemapRenderer.Mode.Individual : TilemapRenderer.Mode.Chunk;
            if (collide)
            {
                go.layer = OverworldSetup.ObstacleLayer;
                var rb = go.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Static;
                var tc = go.AddComponent<TilemapCollider2D>();
                tc.compositeOperation = Collider2D.CompositeOperation.Merge;
                go.AddComponent<CompositeCollider2D>();
            }
            return tm;
        }

        static void Paint(Tilemap map, int x, int y, string tile) => map.SetTile(new Vector3Int(x, y, 0), PlaceholderArt.Tile(tile));

        /// <summary>Paints a tile turned a quarter turn, for an east-west stretch of a tile drawn running north-south.</summary>
        static void PaintTurned(Tilemap map, int x, int y, string tile)
        {
            var p = new Vector3Int(x, y, 0);
            map.SetTile(p, PlaceholderArt.Tile(tile));
            map.SetTileFlags(p, TileFlags.None);
            map.SetTransformMatrix(p, Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, 90), Vector3.one));
        }

        /// <summary>Main ground tile with the variation tile mixed in, about one tile in <paramref name="every"/>.</summary>
        static void FillGround(int x0, int y0, int w, int h, string a, string b, int every = 5)
        {
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                    Paint(ground, x, y, ((x * 7 + y * 13) % every == 0) ? b : a);
        }

        static void Border(int x0, int y0, int w, int h, string tile, int[] eastGap = null, int[] westGap = null)
        {
            for (int x = x0; x < x0 + w; x++) { Paint(walls, x, y0, tile); Paint(walls, x, y0 + h - 1, tile); }
            for (int y = y0; y < y0 + h; y++)
            {
                if (westGap == null || System.Array.IndexOf(westGap, y - y0) < 0) Paint(walls, x0, y, tile);
                if (eastGap == null || System.Array.IndexOf(eastGap, y - y0) < 0) Paint(walls, x0 + w - 1, y, tile);
            }
        }

        static void Alcove(int left, int bottom, int gapX)
        {
            for (int y = bottom; y <= bottom + 2; y++) { Paint(walls, left, y, "Wall"); Paint(walls, left + 4, y, "Wall"); }
            for (int x = left; x <= left + 4; x++) if (x != gapX) Paint(walls, x, bottom + 3, "Wall");
        }

        static void Tree(int x, int y)
        {
            Paint(objects, x, y, "Trunk");
            Paint(overhead, x - 1, y + 1, "Canopy"); Paint(overhead, x, y + 1, "Canopy"); Paint(overhead, x + 1, y + 1, "Canopy");
            Paint(overhead, x, y + 2, "Canopy");
        }

        static void ScatterFlowers(int x0, int y0, int w, int h, int count, int seed)
        {
            var rng = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                int x = rng.Next(x0 + 1, x0 + w - 1), y = rng.Next(y0 + 1, y0 + h - 1);
                if (ground.GetTile(new Vector3Int(x, y, 0)) == PlaceholderArt.Tile("Path")) continue;
                Paint(detail, x, y, "Flowers");
            }
        }

        static Transform Marker(string name, float x, float y, Transform parent)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = new Vector3(x, y, 0);
            return t;
        }

        static GameObject Place(GameObject prefab, float x, float y, string name, Transform parent = null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0);
            return go;
        }

        /// <summary>Gives a townsperson their own sheets (Art/Sheets/{name}), playing their idle animation.</summary>
        static void SetNpcSprite(GameObject npc, string name)
        {
            var sr = npc.GetComponentInChildren<SpriteRenderer>();
            if (sr == null || !ArtSheets.HasAny(name)) return;
            var set = DefaultData.AnimSet(name);
            var sprite = ArtSheets.FirstFrame(set);
            if (sprite == null) return;
            sr.sprite = sprite; sr.color = Color.white;
            var anim = sr.GetComponent<DirectionalSpriteAnimator>();
            if (anim == null) anim = sr.gameObject.AddComponent<DirectionalSpriteAnimator>();
            anim.animationSet = set;
        }

        static void Inhabitant(EnemyDefinition def, FactionDefinition faction, float x, float y, Transform parent, int level)
        {
            var go = Place(pf.enemy, x, y, def.displayName, parent);
            var ec = go.GetComponent<EnemyController>();
            ec.definition = def; ec.startingFaction = faction; ec.level = level;
        }

        // ================================================================== rendering helpers

        static void ApplyLightToAllSortingLayers(Light2D light)
        {
            var so = new SerializedObject(light);
            var p = so.FindProperty("m_ApplyToSortingLayers");
            if (p == null) return;
            var layers = SortingLayer.layers;
            p.arraySize = layers.Length;
            for (int i = 0; i < layers.Length; i++) p.GetArrayElementAtIndex(i).intValue = layers[i].id;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Volume MakeAstralVolume()
        {
            string path = EditorUtil.Root + "/Data/Rendering/AstralVolumeProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                EditorUtil.EnsureFolder(EditorUtil.Root + "/Data/Rendering");
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
                var ca = profile.Add<ColorAdjustments>(true);
                // Light touch: the designer's astral art carries its own violet palette (Dec 19).
                ca.hueShift.Override(-6f);
                ca.saturation.Override(10f);
                ca.contrast.Override(8f);
                ca.colorFilter.Override(new Color(0.95f, 0.92f, 1f));
                var vg = profile.Add<Vignette>(true);
                vg.intensity.Override(0.3f);
                vg.color.Override(new Color(0.15f, 0.05f, 0.3f));
                var bl = profile.Add<Bloom>(true);
                bl.intensity.Override(0.6f);
                bl.threshold.Override(0.8f);
                foreach (var c in profile.components)
                {
                    c.name = c.GetType().Name;
                    c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                    AssetDatabase.AddObjectToAsset(c, profile);
                }
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            var go = new GameObject("Astral Volume");
            var v = go.AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = profile;
            v.weight = 0f;
            return v;
        }

        static GameObject MakeAstralMotes(Transform cam)
        {
            var go = new GameObject("Astral Motes");
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0, 0, 10);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 4f;
            main.startSpeed = 0.15f;
            main.startSize = 0.125f;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.5f, 1f, 1f, 0.8f), new Color(0.7f, 0.55f, 1f, 0.8f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 150;
            var emission = ps.emission;
            emission.rateOverTime = 10f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(22f, 13f, 0.1f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                      new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.3f), new GradientAlphaKey(0, 1) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = MoteMaterial();
            r.sortingLayerName = "Overhead";
            go.SetActive(false);
            return go;
        }

        static Material MoteMaterial()
        {
            string path = EditorUtil.Root + "/Data/Rendering/AstralMote.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            m = new Material(shader);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PlaceholderArt.Art + "/Fx/mote.png");
            if (tex != null) m.mainTexture = tex;
            EditorUtil.EnsureFolder(EditorUtil.Root + "/Data/Rendering");
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>Script edits to prefab instances must be recorded or Unity drops them when the scene saves.</summary>
        static void RecordPrefabOverrides()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!PrefabUtility.IsPartOfPrefabInstance(go)) continue;
                foreach (var c in go.GetComponents<Component>())
                    if (c != null) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            }
        }

        static Material FxMaterial()
        {
            string path = EditorUtil.Root + "/Data/Rendering/FxLine.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            m = new Material(shader);
            EditorUtil.EnsureFolder(EditorUtil.Root + "/Data/Rendering");
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static void AddToBuildSettings(string path)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (list.Exists(s => s.path == path)) return;
            list.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        // ================================================================== prefabs

        static SpriteRenderer ChildSprite(GameObject root, Sprite sprite, SpriteAnimationSet anim)
        {
            var child = new GameObject("Sprite");
            child.transform.SetParent(root.transform, false);
            var sr = child.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Objects";
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            if (anim != null) child.AddComponent<DirectionalSpriteAnimator>().animationSet = anim;
            return sr;
        }

        /// <summary>A prop from Art/Props that only blocks at its base. Skipped when its file is missing.</summary>
        static void Decor(string file, float x, float y, Transform parent)
        {
            if (PlaceholderArt.Sprite($"Props/{file}.png") == null) return;
            var go = new GameObject(file) { layer = OverworldSetup.PropsLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0);
            RootSprite(go, $"Props/{file}.png");
            AnimateProp(go, file);
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(0.8f, 0.35f); c.offset = new Vector2(0, 0.18f);
        }

        /// <summary>
        /// Loops Art/Fx/{prop}_anim.png on a prop when that strip exists: frames side by side,
        /// each the size of Art/Props/{prop}.png, standing on the same bottom-centre point.
        /// </summary>
        static void AnimateProp(GameObject go, string prop)
        {
            string stripPath = $"{PlaceholderArt.Art}/Fx/{prop}_anim.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(stripPath);
            if (tex == null) return;
            var still = PlaceholderArt.Sprite($"Props/{prop}.png");
            int fw = still != null ? Mathf.RoundToInt(still.rect.width) : tex.height;
            if (fw <= 0 || tex.width % fw != 0)
            {
                Debug.LogWarning($"[Overworld] {stripPath}: expected frames {fw} px wide side by side; skipped.");
                return;
            }
            var strip = EditorUtil.Asset<SpriteStrip>($"{EditorUtil.Root}/Data/Animation/{prop}_anim.asset", null);
            if (!ArtSheets.FirstTimeThisBuild("prop:" + prop) && strip.frames != null && strip.frames.Length > 0)
            {
                // Already cut earlier in this build: reuse, so other props keep their frames.
                var again = go.GetComponent<MapAnimation>();
                if (again == null) again = go.AddComponent<MapAnimation>();
                again.frames = strip.frames; again.framesPerSecond = 8f;
                return;
            }
            ArtSheets.ClearSprites(strip);
            var frames = new List<Sprite>();
            for (int c = 0; c < tex.width / fw; c++)
            {
                var s = Sprite.Create(tex, new Rect(c * fw, 0, fw, tex.height), new Vector2(0.5f, 0f), ArtSheets.PixelsPerUnit, 0, SpriteMeshType.FullRect);
                s.name = $"{prop}_anim_{c}";
                AssetDatabase.AddObjectToAsset(s, strip);
                frames.Add(s);
            }
            strip.frames = frames.ToArray();
            EditorUtility.SetDirty(strip);
            AssetDatabase.SaveAssets();
            var anim = go.GetComponent<MapAnimation>();
            if (anim == null) anim = go.AddComponent<MapAnimation>();
            anim.frames = strip.frames;
            anim.framesPerSecond = 8f;
        }

        static SpriteRenderer RootSprite(GameObject go, string sprite, string layer = "Objects")
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderArt.Sprite(sprite);
            sr.sortingLayerName = layer;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            return sr;
        }

        static void FeetCollider(GameObject go)
        {
            // Walking uses a small capsule around the feet (the spot between them is where the character
            // stands); combat has its own hit checks. Keeps feet from climbing a wall face or a trunk.
            var c = go.AddComponent<CapsuleCollider2D>();
            c.direction = CapsuleDirection2D.Horizontal;
            c.size = new Vector2(0.5f, 0.24f);
            c.offset = new Vector2(0, 0.1f);
        }

        static GameObject Save(GameObject go, string name)
        {
            EditorUtil.EnsureFolder(PrefabDir);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        /// <summary>Contact shadow and light/shade tint for a character (lead designer notes, Dec 20).</summary>
        static void Grounded(GameObject go, bool tint = true)
        {
            go.AddComponent<GroundShadow>();
            if (tint) go.AddComponent<CharacterTint>();
        }

        /// <summary>A prop whose sprite is a child, so Telekinesis can raise the sprite while its shadow stays on the ground.</summary>
        static SpriteRenderer ChildPropSprite(GameObject go, string sprite)
        {
            var child = new GameObject("Sprite");
            child.transform.SetParent(go.transform, false);
            return RootSprite(child, sprite);
        }

        static void AddSortingGroup(GameObject go)
        {
            var sg = go.AddComponent<SortingGroup>();
            sg.sortingLayerName = "Objects";
        }

        static Prefabs MakePrefabs(DefaultData.Set d)
        {
            var p = new Prefabs();

            // Player
            {
                var go = new GameObject("Player") { tag = "Player", layer = OverworldSetup.PlayerLayer };
                var rb = go.AddComponent<Rigidbody2D>();
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                FeetCollider(go);
                go.AddComponent<CharacterBody>();
                go.AddComponent<CharacterStats>();
                var health = go.AddComponent<Health>();
                EditorUtil.Set(health, "isPlayer", true);
                go.AddComponent<Stamina>();
                go.AddComponent<LevelProgression>();
                var melee = go.AddComponent<MeleeCombat>();
                melee.fallbackForm = d.fists;
                melee.hitMask = EditorUtil.LayerMaskOf("Enemy");
                var talents = go.AddComponent<MartialTalents>();
                talents.defaultForm = d.fists;
                talents.unlockedDefaults = new List<WeaponFormDefinition> { d.fists, d.rapier };
                var loadout = go.AddComponent<AbilityLoadout>();
                loadout.equipped = new[] { d.push, d.mindSpike, d.crush, d.teleport };
                loadout.ultimate = d.massHavoc;
                foreach (var pw in new[] { d.pull, d.sleep, d.stagger, d.charm, d.aegis })
                    loadout.known.Add(new AbilityLoadout.KnownPower { power = pw, rank = 1 });
                var explorer = go.AddComponent<ExplorerPowers>();
                foreach (var e in new[] { d.telekinesis, d.mindReading, d.project, d.compel })
                    explorer.known.Add(new ExplorerPowers.Known { power = e, rank = 1 });
                explorer.quickA = d.telekinesis;
                explorer.quickB = d.mindReading;
                go.AddComponent<TelekinesisGrab>();
                go.AddComponent<Equipment>();
                var inv = go.AddComponent<Inventory>();
                inv.stacks.Add(new ItemStack { item = d.consumables[0], count = 3 });
                inv.stacks.Add(new ItemStack { item = d.consumables[1], count = 2 });
                inv.stacks.Add(new ItemStack { item = d.consumables[2], count = 2 });
                go.AddComponent<Wallet>();
                go.AddComponent<ConsumableUser>();
                go.AddComponent<PlayerController>(); // reads the controls; without it the player can't move and the HUD stays hidden
                AddSortingGroup(go);
                Grounded(go);
                ChildSprite(go, ArtSheets.FirstFrame(d.playerAnim) ?? PlaceholderArt.Sprite("Characters/Player/Player_Down_walk0.png"), d.playerAnim);
                p.player = Save(go, "Player");
            }

            // Generic enemy (configured at spawn by an EnemyDefinition)
            {
                var go = new GameObject("Enemy") { layer = OverworldSetup.EnemyLayer };
                go.AddComponent<Rigidbody2D>();
                FeetCollider(go);
                go.AddComponent<CharacterBody>();
                go.AddComponent<Health>();
                go.AddComponent<StatusEffectReceiver>();
                go.AddComponent<Liftable>();
                go.AddComponent<EnemyController>();
                AddSortingGroup(go);
                Grounded(go);
                ChildSprite(go, ArtSheets.FirstFrame(d.enemyAnim) ?? PlaceholderArt.Sprite("Characters/Enemy/Enemy_Down_walk0.png"), d.enemyAnim);
                p.enemy = Save(go, "Enemy");
            }

            // NPC
            {
                var go = new GameObject("Npc") { layer = OverworldSetup.PropsLayer };
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(0.7f, 0.5f); c.offset = new Vector2(0, 0.25f);
                go.AddComponent<Npc>();
                go.AddComponent<MindReadable>();
                go.AddComponent<CompelTarget>();
                AddSortingGroup(go);
                Grounded(go);
                var npcSet = ArtSheets.HasAny("Npc") ? DefaultData.AnimSet("Npc") : null;
                ChildSprite(go, ArtSheets.FirstFrame(npcSet) ?? PlaceholderArt.Sprite("Characters/Npc/Npc_Down_walk0.png"), npcSet);
                p.npc = Save(go, "Npc");
            }

            // Gear upgrader (a character you bring gear to)
            {
                var go = new GameObject("GearUpgrader") { layer = OverworldSetup.PropsLayer };
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(0.7f, 0.5f); c.offset = new Vector2(0, 0.25f);
                go.AddComponent<GearUpgrader>();
                AddSortingGroup(go);
                var smithSet = ArtSheets.HasAny("Smith") ? DefaultData.AnimSet("Smith") : null;
                var smithSprite = ArtSheets.FirstFrame(smithSet) ?? PlaceholderArt.Sprite("Characters/Smith/Smith_Down_walk0.png");
                var sr = ChildSprite(go, smithSprite != null ? smithSprite : PlaceholderArt.Sprite("Characters/Npc/Npc_Down_walk0.png"), smithSet);
                if (smithSprite == null) sr.color = new Color(1f, 0.7f, 0.5f);
                p.upgrader = Save(go, "GearUpgrader");
            }

            // Loot bag
            {
                var go = new GameObject("LootBag");
                RootSprite(go, "Props/lootbag.png");
                var c = go.AddComponent<CircleCollider2D>();
                c.isTrigger = true; c.radius = 0.45f; c.offset = new Vector2(0, 0.3f);
                go.AddComponent<LootBag>();
                p.lootBag = Save(go, "LootBag");
            }

            // Crate (liftable, breaks when thrown)
            {
                var go = new GameObject("Crate") { layer = OverworldSetup.PropsLayer };
                AddSortingGroup(go);
                ChildPropSprite(go, "Props/crate.png");
                go.AddComponent<GroundShadow>().size = new Vector2(0.95f, 0.3f);
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(0.9f, 0.8f); c.offset = new Vector2(0, 0.4f);
                go.AddComponent<Rigidbody2D>();
                var l = go.AddComponent<Liftable>();
                l.weight = 1f; l.size = 1f; l.breaksOnImpact = true;
                p.crate = Save(go, "Crate");
            }

            // Cart (heavy liftable)
            {
                var go = new GameObject("Cart") { layer = OverworldSetup.PropsLayer };
                AddSortingGroup(go);
                ChildPropSprite(go, "Props/cart.png");
                go.AddComponent<GroundShadow>().size = new Vector2(1.9f, 0.4f);
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(1.9f, 1f); c.offset = new Vector2(0, 0.5f);
                var rb = go.AddComponent<Rigidbody2D>();
                rb.mass = 5f;
                var l = go.AddComponent<Liftable>();
                l.weight = 5f; l.size = 3f; // needs Telekinesis 2 (rank 1 lifts up to 2)
                p.cart = Save(go, "Cart");
            }

            // Chest
            {
                var go = new GameObject("Chest") { layer = OverworldSetup.PropsLayer };
                bool drawn = PlaceholderArt.Sprite("Props/chest.png") != null;
                var sr = RootSprite(go, drawn ? "Props/chest.png" : "Props/crate.png");
                if (!drawn) sr.color = new Color(1f, 0.85f, 0.45f);
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(0.9f, 0.7f); c.offset = new Vector2(0, 0.35f);
                var chest = go.AddComponent<Chest>();
                chest.openedSprite = PlaceholderArt.Sprite("Props/chest_open.png");
                p.chest = Save(go, "Chest");
            }

            // Barricades for Project
            foreach (MaterialTier tier in System.Enum.GetValues(typeof(MaterialTier)))
            {
                string n = tier.ToString().ToLowerInvariant();
                var go = new GameObject("Barricade_" + tier) { layer = OverworldSetup.ObstacleLayer };
                RootSprite(go, $"Props/barricade_{n}.png");
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(1f, 0.9f); c.offset = new Vector2(0, 0.45f);
                go.AddComponent<Breakable>().tier = tier;
                p.barricades[(int)tier] = Save(go, "Barricade_" + tier);
            }

            // Rift and checkpoint
            {
                var go = new GameObject("AstralRift");
                RootSprite(go, "Props/rift.png");
                AnimateProp(go, "rift");
                var c = go.AddComponent<CircleCollider2D>();
                c.isTrigger = true; c.radius = 0.45f; c.offset = new Vector2(0, 0.6f);
                go.AddComponent<AstralRift>();
                p.rift = Save(go, "AstralRift");
            }
            {
                var go = new GameObject("Checkpoint");
                RootSprite(go, "Props/checkpoint.png");
                AnimateProp(go, "checkpoint");
                var c = go.AddComponent<BoxCollider2D>();
                c.isTrigger = true; c.size = new Vector2(1.4f, 1.2f); c.offset = new Vector2(0, 0.4f);
                go.AddComponent<Checkpoint>();
                p.checkpoint = Save(go, "Checkpoint");
            }
            return p;
        }

        static void MakeDatabase(DefaultData.Set d)
        {
            var db = EditorUtil.Asset<GameDatabase>(EditorUtil.Root + "/Resources/GameDatabase.asset", null);
            db.enemyPrefab = pf.enemy;
            db.npcPrefab = pf.npc;
            db.lootBagPrefab = pf.lootBag.GetComponent<LootBag>();
            var items = new List<ItemDefinition>();
            foreach (var guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { EditorUtil.Root + "/Data/Items" }))
                items.Add(AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid)));
            db.allItems = items.ToArray();
            db.fxMaterial = FxMaterial();
            // Effect strips (ART_SPEC.md section 7). Missing files leave the effect off.
            ArtSheets.ClearSprites(db);
            string fx = PlaceholderArt.Art + "/Fx/";
            db.swordArc = ArtSheets.Strip(fx + "sword_arc.png", db, "sword_arc");
            db.psionicCast = ArtSheets.Strip(fx + "psionic_cast.png", db, "psionic_cast");
            db.hitSpark = ArtSheets.Strip(fx + "hit_spark.png", db, "hit_spark");
            db.planeShift = ArtSheets.Strip(fx + "plane_shift.png", db, "plane_shift");
            EditorUtility.SetDirty(db);
            d.database = db;
            AssetDatabase.SaveAssets();
        }
    }
}
