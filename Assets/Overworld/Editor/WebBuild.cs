using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Phone and web settings, and a one-click web build for testing on a phone.
    /// GitHub Pages can't send compression headers, so builds use Gzip with Decompression Fallback.
    /// </summary>
    public static class WebBuild
    {
        /// <summary>GitHub Pages serves the repo's docs folder, so the build goes straight there.</summary>
        public const string OutputFolder = "docs";

        [MenuItem("Overworld/Steps/2. Phone and web settings", priority = 21)]
        public static void ApplyPhoneAndWebSettings()
        {
            // Native phone builds: landscape only.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Web builds: the Landscape page template, and compression GitHub Pages can serve.
            PlayerSettings.WebGL.template = "PROJECT:Landscape";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.runInBackground = false;
            Debug.Log("[Overworld] Phone (landscape only) and web settings applied.");
        }

        /// <summary>
        /// Used by the GitHub Actions web build (game-ci/unity-builder, buildMethod). Runs the whole setup
        /// without dialogs, then builds to build/WebGL. Exits with code 1 if anything fails.
        /// </summary>
        public static void BuildForCI()
        {
            try
            {
                CIProjectSetup.EnsureTemplateSettings();
                string sha = System.Environment.GetEnvironmentVariable("GITHUB_SHA");
                if (!string.IsNullOrEmpty(sha)) PlayerSettings.bundleVersion = sha.Substring(0, Mathf.Min(7, sha.Length));
                OverworldSetup.SetUpProjectSettings();
                ApplyPhoneAndWebSettings();
                PlaceholderArt.Generate();
                var data = DefaultData.Generate();
                DemoBuilder.Build(data);

                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string output = Path.Combine(projectRoot, "build", "WebGL");
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { DemoBuilder.ScenePath },
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError("[Overworld] Web build failed: " + report.summary.result);
                    EditorApplication.Exit(1);
                    return;
                }
                File.WriteAllText(Path.Combine(output, ".nojekyll"), "");
                Debug.Log("[Overworld] Web build succeeded: " + output);
                EditorApplication.Exit(0);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("Overworld/Build Web Test (for phones)", priority = 2)]
        public static void BuildWeb()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                EditorUtility.DisplayDialog("Web build",
                    "Web Build Support isn't installed. In Unity Hub: Installs > this Unity version > Add modules > Web Build Support, then try again.", "OK");
                return;
            }
            ApplyPhoneAndWebSettings();

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string output = Path.Combine(projectRoot, OutputFolder);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { DemoBuilder.ScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorUtility.DisplayDialog("Web build", "The build failed. The Console has the errors.", "OK");
                return;
            }
            File.WriteAllText(Path.Combine(output, ".nojekyll"), ""); // GitHub Pages: serve files as they are
            EditorUtility.RevealInFinder(Path.Combine(output, "index.html"));
            EditorUtility.DisplayDialog("Web build", $"Built to {output}. Commit and push the docs folder, and the test page updates in a minute or two.", "OK");
        }
    }
}
