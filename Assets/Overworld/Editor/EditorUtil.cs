using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Overworld.EditorTools
{
    public static class EditorUtil
    {
        public const string Root = "Assets/Overworld";

        public static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Loads an asset if it exists (keeping any tuning), otherwise creates and initializes it.</summary>
        public static T Asset<T>(string path, Action<T> init) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            EnsureFolder(Path.GetDirectoryName(path));
            var a = ScriptableObject.CreateInstance<T>();
            init?.Invoke(a);
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        /// <summary>Sets a private [SerializeField] on a component or asset.</summary>
        public static void Set(UnityEngine.Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogWarning($"[Overworld] {target.GetType().Name} has no field '{field}'"); return; }
            switch (value)
            {
                case bool b: p.boolValue = b; break;
                case int i: p.intValue = i; break;
                case float f: p.floatValue = f; break;
                case string s: p.stringValue = s; break;
                case UnityEngine.Object o: p.objectReferenceValue = o; break;
                default: Debug.LogWarning($"[Overworld] Unsupported value for {field}"); break;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static int LayerMaskOf(params string[] layers) => LayerMask.GetMask(layers);
    }
}
