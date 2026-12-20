using System;
using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// The Monastery training ground, used as the test area (lead designer, Dec 20). It lays out its starting
    /// props when the game starts, spawns test enemies, props and people on request through the same prefabs
    /// and code the game uses, remembers what it spawned so Clear only removes those, and can put the whole
    /// yard back to its starting layout. Nothing it does is saved (the game has no save yet).
    /// </summary>
    public class TrainingYard : MonoBehaviour
    {
        public static TrainingYard Instance { get; private set; }

        [Header("Area (world units)")]
        public Rect area;

        [Header("What it spawns")]
        public GameObject enemyPrefab;
        public GameObject npcPrefab;
        public GameObject cratePrefab;
        public GameObject cartPrefab;
        public EnemyDefinition enemy;
        public EnemyDefinition heavyEnemy;
        public FactionDefinition enemyFaction;
        public SpriteAnimationSet targetLook;
        [Tooltip("Optional art for a training dummy (Art/Props/training_dummy.png). Without it the target uses targetLook.")]
        public Sprite dummySprite;

        public enum Kind { LightCrate, HeavyCrate, SecuredCrate, Cart, Target, Enemy, EnemyGroup, Npc }

        [Serializable]
        public class Placement
        {
            public Kind kind;
            [Tooltip("Position inside the yard: 0,0 is the bottom-left corner and 1,1 the top-right.")]
            public Vector2 at;
        }

        [Tooltip("What the yard holds at the start and after Reset.")]
        public List<Placement> startingLayout = new List<Placement>();

        [Serializable]
        public class SpawnPoint { public string name; public Vector2 at; }
        public List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

        readonly List<GameObject> layoutObjects = new List<GameObject>();
        readonly List<GameObject> spawned = new List<GameObject>();
        int crateCount, enemyCount;

        public int SpawnedCount { get { spawned.RemoveAll(g => g == null); return spawned.Count; } }

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }
        void Start() { BuildLayout(); }

        public Vector2 Point(Vector2 uv) => new Vector2(area.xMin + uv.x * area.width, area.yMin + uv.y * area.height);

        public Vector2 SpawnPointNamed(string n)
        {
            foreach (var p in spawnPoints) if (p.name == n) return Point(p.at);
            return area.center;
        }

        void BuildLayout()
        {
            foreach (var p in startingLayout)
                foreach (var go in Make(p.kind, Point(p.at))) layoutObjects.Add(go);
        }

        /// <summary>Spawns something for testing and remembers it so Clear removes it.</summary>
        public void Spawn(Kind kind, string at)
        {
            Vector2 p = SpawnPointNamed(at);
            // Nudge repeats apart so a second spawn doesn't land on the first.
            p += new Vector2(((SpawnedCount % 3) - 1) * 0.9f, ((SpawnedCount / 3) % 2) * -0.8f);
            spawned.AddRange(Make(kind, p));
        }

        public void ClearSpawned()
        {
            foreach (var g in spawned) if (g != null) Destroy(g);
            spawned.Clear();
        }

        /// <summary>Clears what was spawned, puts the starting props back where they began, and refills the player.</summary>
        public void ResetYard()
        {
            ClearSpawned();
            var tk = PlayerController.Instance != null ? PlayerController.Instance.GetComponent<TelekinesisGrab>() : null;
            if (tk != null) tk.Release();
            foreach (var g in layoutObjects) if (g != null) Destroy(g);
            layoutObjects.Clear();
            BuildLayout();
            RefillPlayer();
        }

        public static void RefillPlayer()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            p.GetComponent<Health>()?.ResetFull();
            p.GetComponent<Stamina>()?.Refill();
        }

        public static void ResetCooldowns()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            p.GetComponent<AbilityLoadout>()?.ResetCooldowns();
            p.GetComponent<ConsumableUser>()?.ResetCooldowns();
        }

        IEnumerable<GameObject> Make(Kind kind, Vector2 at)
        {
            switch (kind)
            {
                case Kind.LightCrate: yield return Crate(at, "Crate", 1f, 1f, 1, false); break;
                case Kind.HeavyCrate: yield return Crate(at, "Heavy crate (Telekinesis 2)", 4f, 1.5f, 2, false); break;
                case Kind.SecuredCrate: yield return Crate(at, "Secured crate", 1f, 1f, 1, true); break;
                case Kind.Cart:
                    if (cartPrefab != null) yield return Instantiate(cartPrefab, at, Quaternion.identity, transform);
                    break;
                case Kind.Target: yield return Target(at); break;
                case Kind.Enemy: yield return Enemy(enemy, at); break;
                case Kind.EnemyGroup:
                    yield return Enemy(enemy, at + new Vector2(-0.9f, 0));
                    yield return Enemy(enemy, at + new Vector2(0.9f, 0));
                    yield return Enemy(heavyEnemy != null ? heavyEnemy : enemy, at + new Vector2(0, 0.9f));
                    break;
                case Kind.Npc: yield return Npc(at); break;
            }
        }

        GameObject Crate(Vector2 at, string label, float weight, float size, int minRank, bool secured)
        {
            if (cratePrefab == null) return null;
            var go = Instantiate(cratePrefab, at, Quaternion.identity, transform);
            go.name = $"{label} {++crateCount}";
            var l = go.GetComponent<Liftable>();
            if (l != null) { l.weight = weight; l.size = size; l.minRank = minRank; l.secured = secured; l.breaksOnImpact = false; l.durability = 3; }
            if (weight > 2f) go.transform.localScale = new Vector3(1.25f, 1.25f, 1);
            if (secured)
            {
                // Stand-in for brackets or straps until the art has a secured crate.
                foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>()) if (sr.gameObject.name != "Ground Shadow") sr.color = new Color(0.65f, 0.7f, 0.8f);
            }
            return go;
        }

        GameObject Enemy(EnemyDefinition def, Vector2 at)
        {
            if (enemyPrefab == null || def == null) return null;
            var go = Instantiate(enemyPrefab, at, Quaternion.identity, transform);
            go.GetComponent<EnemyController>().Init(def, 1, enemyFaction, PlaneManager.CurrentPlane);
            go.name = $"{go.name} #{++enemyCount}";
            return go;
        }

        GameObject Npc(Vector2 at)
        {
            if (npcPrefab == null) return null;
            var go = Instantiate(npcPrefab, at, Quaternion.identity, transform);
            go.name = "Training partner";
            var n = go.GetComponent<Npc>();
            if (n != null)
            {
                n.displayName = "Training partner";
                n.lines = new List<string> { "Ready when you are.", "Try lifting that crate. The heavy one needs a stronger mind.", "Good. Again, from the top." };
            }
            var m = go.GetComponent<MindReadable>();
            if (m != null)
            {
                m.displayName = "Training partner";
                m.thoughts = new List<Thought> { new Thought { requiredRank = 1, text = "(I hope they don't notice I skipped breakfast.)" } };
            }
            return go;
        }

        GameObject Target(Vector2 at)
        {
            var go = new GameObject("Training target") { layer = OverworldSetupLayers.Enemy };
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;
            var c = go.AddComponent<CapsuleCollider2D>();
            c.direction = CapsuleDirection2D.Horizontal;
            c.size = new Vector2(0.6f, 0.3f); c.offset = new Vector2(0, 0.15f);
            var h = go.AddComponent<Health>();
            h.faction = enemyFaction;
            h.SetMaxHealth(60f);
            go.AddComponent<TrainingTarget>();
            go.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingLayerName = "Objects";
            var child = new GameObject("Sprite");
            child.transform.SetParent(go.transform, false);
            var sr = child.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Objects";
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            if (dummySprite != null) sr.sprite = dummySprite;
            else if (targetLook != null)
            {
                child.AddComponent<DirectionalSpriteAnimator>().animationSet = targetLook;
                sr.color = new Color(0.95f, 0.85f, 0.6f); // straw-coloured stand-in until a dummy is drawn
            }
            go.AddComponent<GroundShadow>();
            return go;
        }
    }

    /// <summary>A stationary training target: takes hits like an enemy, never moves or fights back, and stands back up.</summary>
    public class TrainingTarget : MonoBehaviour
    {
        public float standUpAfter = 1.5f;
        Health health;

        void Awake()
        {
            health = GetComponent<Health>();
            health.Died += _ => Invoke(nameof(StandUp), standUpAfter);
            health.Damaged += (info, amount) => { if (amount > 0) DebugHud.Toast($"{amount:0}", (Vector2)transform.position + Vector2.up * 1.6f); };
        }

        void StandUp() { if (health != null) health.ResetFull(); }
    }
}
