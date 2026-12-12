using System.IO;
using GameAI.Demo;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GameAI.EditorTools
{
    /// <summary>
    /// Creates the playground scene and its materials, and builds the WebGL player.
    /// Batch mode: Unity -batchmode -quit -projectPath . -buildTarget WebGL
    ///             -executeMethod GameAI.EditorTools.PlaygroundBuilder.BuildWebGL
    /// </summary>
    public static class PlaygroundBuilder
    {
        const string ScenePath = "Assets/Scenes/Playground.unity";
        const string MaterialsDir = "Assets/Materials";
        const string OutputDir = "Builds/WebGL";

        [MenuItem("Game AI/Create Playground Scene")]
        public static void CreateScene()
        {
            Directory.CreateDirectory(MaterialsDir);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

            Material lit = GetOrCreateMaterial($"{MaterialsDir}/Solid.mat", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", Color.white);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
            });
            Material line = GetOrCreateMaterial($"{MaterialsDir}/Lines.mat", "Sprites/Default", null);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.1f, 0.14f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 25f, -19f);
            camGo.transform.LookAt(Vector3.zero);

            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(55f, -35f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.52f);

            var app = new GameObject("Playground").AddComponent<DemoApp>();
            app.litMaterial = lit;
            app.lineMaterial = line;
            app.mainCamera = cam;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Playground scene created: " + ScenePath);
        }

        static Material GetOrCreateMaterial(string path, string shaderName, System.Action<Material> setup)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.Exception("Shader not found: " + shaderName);
            var m = new Material(shader);
            setup?.Invoke(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        [MenuItem("Game AI/Build WebGL")]
        public static void BuildWebGL()
        {
            try
            {
                if (!File.Exists(ScenePath)) CreateScene();

                PlayerSettings.productName = "Game AI Playground";
                PlayerSettings.companyName = "chillxrust1k";
                PlayerSettings.defaultWebScreenWidth = 1280;
                PlayerSettings.defaultWebScreenHeight = 720;
                PlayerSettings.runInBackground = true;
                // GitHub Pages does not send Content-Encoding headers, so ship uncompressed files.
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.decompressionFallback = false;
                PlayerSettings.WebGL.dataCaching = true;

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = OutputDir,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None,
                };
                var report = BuildPipeline.BuildPlayer(options);
                Debug.Log($"WebGL build: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, " +
                          $"{report.summary.totalErrors} errors");
                if (Application.isBatchMode)
                    EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                else throw;
            }
        }
    }
}
