using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Overworld.EditorTools
{
    /// <summary>
    /// One-click setup. Overworld > Build Everything runs every step below in order.
    /// Steps only create what's missing, except the demo scene, which is rebuilt each time.
    /// </summary>
    public static class OverworldSetup
    {
        public static readonly string[] SortingLayers = { "Ground", "GroundDetail", "Objects", "Overhead", "UI" };

        public const int PlayerLayer = 6, EnemyLayer = 7, ObstacleLayer = 8, SectionLayer = 9, PropsLayer = 10, ProjectileLayer = 11;
        static readonly (int index, string name)[] PhysicsLayers =
        {
            (PlayerLayer, "Player"), (EnemyLayer, "Enemy"), (ObstacleLayer, "Obstacle"),
            (SectionLayer, "Section"), (PropsLayer, "Props"), (ProjectileLayer, "Projectile")
        };

        [MenuItem("Overworld/Build Everything", priority = 0)]
        public static void BuildEverything()
        {
            if (!EditorUtility.DisplayDialog("Overworld setup",
                "This sets up layers and sorting, makes placeholder art and data (keeping any you already tuned), " +
                "and rebuilds Assets/Overworld/Scenes/Demo.unity. Continue?", "Build", "Cancel")) return;
            SetUpProjectSettings();
            WebBuild.ApplyPhoneAndWebSettings();
            PlaceholderArt.Generate();
            var data = DefaultData.Generate();
            DemoBuilder.Build(data);
            EditorUtility.DisplayDialog("Overworld setup", "Done. The Demo scene is open: press Play.", "OK");
        }

        [MenuItem("Overworld/Steps/1. Layers, sorting and Y-sort", priority = 20)]
        public static void SetUpProjectSettings()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);

            // Sorting layers, in draw order after Default.
            var sorting = tagManager.FindProperty("m_SortingLayers");
            foreach (var name in SortingLayers)
            {
                bool exists = false;
                for (int i = 0; i < sorting.arraySize; i++)
                    if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name) exists = true;
                if (exists) continue;
                sorting.InsertArrayElementAtIndex(sorting.arraySize);
                var el = sorting.GetArrayElementAtIndex(sorting.arraySize - 1);
                el.FindPropertyRelative("name").stringValue = name;
                el.FindPropertyRelative("uniqueID").intValue = Mathf.Abs((name + "overworld").GetHashCode()) | 1;
            }

            // Physics layers.
            var layers = tagManager.FindProperty("layers");
            foreach (var (index, name) in PhysicsLayers)
            {
                var p = layers.GetArrayElementAtIndex(index);
                if (string.IsNullOrEmpty(p.stringValue)) p.stringValue = name;
                else if (p.stringValue != name) Debug.LogWarning($"[Overworld] Layer {index} is '{p.stringValue}', expected '{name}'. Leaving it.");
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();

            // Section triggers only talk to the player; projectiles use manual queries.
            for (int i = 0; i < 32; i++)
            {
                Physics2D.IgnoreLayerCollision(SectionLayer, i, i != PlayerLayer);
                Physics2D.IgnoreLayerCollision(ProjectileLayer, i, true);
            }
            var physics = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset");
            if (physics.Length > 0) EditorUtility.SetDirty(physics[0]);

            // Y sorting: lower on screen draws in front.
            GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
            GraphicsSettings.transparencySortAxis = new Vector3(0, 1, 0);
            foreach (var guid in AssetDatabase.FindAssets("t:Renderer2DData"))
            {
                var asset = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                var so = new SerializedObject(asset);
                var mode = so.FindProperty("m_TransparencySortMode");
                var axis = so.FindProperty("m_TransparencySortAxis");
                if (mode != null) mode.intValue = (int)TransparencySortMode.CustomAxis;
                if (axis != null) axis.vector3Value = new Vector3(0, 1, 0);
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log($"[Overworld] Y-sort axis set on {asset.name}");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Overworld] Layers, sorting layers and Y-sort axis set.");
        }

        [MenuItem("Overworld/Open Demo Scene", priority = 40)]
        public static void OpenDemo()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(DemoBuilder.ScenePath);
        }
    }
}
