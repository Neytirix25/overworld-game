using UnityEngine;
using UnityEngine.InputSystem;

namespace Overworld
{
    /// <summary>
    /// Test menu for the training yard (lead designer, Dec 20). Only available in the Editor, in a development
    /// build, or on the web page opened with ?test=1 in its address, so ordinary play never shows it.
    /// F2, or the Test button at the top left, opens it. It uses the same spawning and powers as the game.
    /// </summary>
    public class TestMenu : MonoBehaviour
    {
        bool open;
        Vector2 scroll;
        GUIStyle button, label, box;

        public static bool Allowed
        {
            get
            {
                if (Application.isEditor || Debug.isDebugBuild) return true;
                string url = Application.absoluteURL;
                return !string.IsNullOrEmpty(url) && (url.Contains("test=1") || url.Contains("test=true"));
            }
        }

        bool allowed;
        void Start() { allowed = Allowed; }

        void Update()
        {
            if (!allowed) return;
            var kb = Keyboard.current;
            if (kb != null && kb.f2Key.wasPressedThisFrame) open = !open;
        }

        void Styles()
        {
            if (button != null) return;
            button = new GUIStyle(GUI.skin.button) { fontSize = 12 };
            label = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold };
            label.normal.textColor = Color.white;
            box = new GUIStyle(GUI.skin.box);
        }

        void OnGUI()
        {
            if (!allowed) return;
            Styles();
            float scale = Screen.height / 540f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            if (GUI.Button(new Rect(220, 8, 56, 22), open ? "Close" : "Test", button)) open = !open;
            if (!open) return;

            var yard = TrainingYard.Instance;
            var player = PlayerController.Instance;
            var r = new Rect(220, 34, 270, 470);
            GUI.Box(r, "", box);
            GUILayout.BeginArea(new Rect(r.x + 6, r.y + 6, r.width - 12, r.height - 12));
            scroll = GUILayout.BeginScrollView(scroll);

            GUILayout.Label("Training yard", label);
            if (yard == null) GUILayout.Label("No training yard in this world.");
            else
            {
                if (GUILayout.Button("Go to the training yard", button) && WorldManager.Instance != null)
                    WorldManager.Instance.Teleport(yard.SpawnPointNamed("entry"));
                GUILayout.Label("Spawn", label);
                Row(yard, "Bandit", TrainingYard.Kind.Enemy, "enemies", "Group of 3", TrainingYard.Kind.EnemyGroup, "enemies");
                Row(yard, "Target dummy", TrainingYard.Kind.Target, "targets", "Person", TrainingYard.Kind.Npc, "people");
                Row(yard, "Light crate", TrainingYard.Kind.LightCrate, "props", "Heavy crate", TrainingYard.Kind.HeavyCrate, "props");
                Row(yard, "Secured crate", TrainingYard.Kind.SecuredCrate, "props", "Cart", TrainingYard.Kind.Cart, "cart");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button($"Clear spawned ({yard.SpawnedCount})", button)) yard.ClearSpawned();
                if (GUILayout.Button("Reset yard", button)) yard.ResetYard();
                GUILayout.EndHorizontal();
            }

            if (player != null)
            {
                GUILayout.Label("Player", label);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Refill HP and stamina", button)) TrainingYard.RefillPlayer();
                if (GUILayout.Button("Reset cooldowns", button)) TrainingYard.ResetCooldowns();
                GUILayout.EndHorizontal();

                var level = player.GetComponent<LevelProgression>();
                if (level != null && GUILayout.Button($"Level up (now {level.Level})", button)) level.AddXp(Mathf.Max(1f, level.XpToNext - level.Xp + 0.01f));

                var explorer = player.GetComponent<ExplorerPowers>();
                if (explorer != null)
                {
                    ExplorerPowerDefinition tkPower = null;
                    foreach (var k in explorer.known) if (k.power != null && k.power.kind == ExplorerKind.Telekinesis) tkPower = k.power;
                    if (tkPower != null)
                    {
                        int rank = explorer.RankOf(tkPower);
                        GUILayout.BeginHorizontal();
                        GUILayout.Label($"Telekinesis {rank}", label, GUILayout.Width(100));
                        if (GUILayout.Button("-", button) && rank > 1) explorer.SetRank(tkPower, rank - 1);
                        if (GUILayout.Button("+", button) && rank < tkPower.maxRank) explorer.SetRank(tkPower, rank + 1);
                        GUILayout.EndHorizontal();
                    }
                }
                GUILayout.Label("Abilities, equipment and relics: Tab opens the utility bar's test tools.");
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void Row(TrainingYard yard, string a, TrainingYard.Kind ka, string pa, string b, TrainingYard.Kind kb, string pb)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(a, button)) yard.Spawn(ka, pa);
            if (GUILayout.Button(b, button)) yard.Spawn(kb, pb);
            GUILayout.EndHorizontal();
        }
    }
}
