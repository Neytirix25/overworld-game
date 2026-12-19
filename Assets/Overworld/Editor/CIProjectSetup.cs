using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Overworld.EditorTools
{
    /// <summary>
    /// The cloud build starts from the repo's minimal ProjectSettings, not from Unity's Universal 2D template.
    /// This makes sure the project has what the template would have given it: a URP asset with a 2D renderer,
    /// and the Input System as the active input. It changes nothing in a project that already has them.
    /// </summary>
    public static class CIProjectSetup
    {
        const string Folder = "Assets/Settings";
        const string RendererPath = Folder + "/Overworld_Renderer2D.asset";
        const string PipelinePath = Folder + "/Overworld_URP2D.asset";

        public static void EnsureTemplateSettings()
        {
            EnsureRenderPipeline();
            EnsureInputSystem();
            AssetDatabase.SaveAssets();
        }

        static void EnsureRenderPipeline()
        {
            if (GraphicsSettings.defaultRenderPipeline != null)
            {
                Debug.Log("[Overworld] Render pipeline already set: " + GraphicsSettings.defaultRenderPipeline.name);
                return;
            }
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Settings");

            var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            Debug.Log("[Overworld] Created and assigned a URP 2D render pipeline.");
        }

        static void EnsureInputSystem()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0) { Debug.LogWarning("[Overworld] PlayerSettings asset not found."); return; }
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop == null) { Debug.LogWarning("[Overworld] activeInputHandler setting not found."); return; }
            if (prop.intValue == 0)
            {
                prop.intValue = 2; // Both: the game uses the Input System; old input stays available.
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[Overworld] Active input handling set to Both.");
            }
        }
    }
}
