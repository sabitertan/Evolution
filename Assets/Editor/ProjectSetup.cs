using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Evo.EditorTools
{
    /// <summary>
    /// Creates everything the game needs that is not code: URP settings, base materials, the scene and
    /// player settings. Safe to run again.
    /// </summary>
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string Settings = "Assets/Settings";

        [MenuItem("Evolution/Set Up Project")]
        public static void SetUp()
        {
            SetUpPipeline();
            SetUpMaterials();
            SetUpScene();
            SetUpPlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[Evolution] Project set up.");
        }

        static T LoadOrCreate<T>(string path, System.Func<T> create) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            a = create();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        static void SetUpPipeline()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            var renderer = LoadOrCreate(Settings + "/Evo_Renderer.asset", () => ScriptableObject.CreateInstance<UniversalRendererData>());
            renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            EditorUtility.SetDirty(renderer);

            var urp = LoadOrCreate(Settings + "/Evo_URP.asset", () => UniversalRenderPipelineAsset.Create(renderer));
            urp.supportsHDR = true;
            urp.msaaSampleCount = 4;
            urp.shadowDistance = 90f;
            urp.shadowCascadeCount = 1;
            urp.mainLightShadowmapResolution = 4096;
            urp.supportsCameraDepthTexture = false;
            urp.supportsCameraOpaqueTexture = false;
            var so = new SerializedObject(urp);
            so.FindProperty("m_SoftShadowsSupported").boolValue = true;     // the public property is read-only
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);

            GraphicsSettings.defaultRenderPipeline = urp;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urp;
            }
            QualitySettings.SetQualityLevel(current, false);
        }

        static void SetUpMaterials()
        {
            // Materials in Resources keep their shaders in player builds.
            void Make(string name, string shader) =>
                LoadOrCreate("Assets/Resources/" + name + ".mat", () => new Material(Shader.Find(shader)));
            Make("Evo_Creature", "Evolution/Creature");
            Make("Evo_Membrane", "Evolution/Membrane");
            Make("Evo_Flat", "Evolution/Flat");
            Make("Evo_Ground", "Evolution/Ground");
            Make("Evo_Particle", "Universal Render Pipeline/Particles/Unlit");
        }

        static void SetUpScene()
        {
            var profile = LoadOrCreate(Settings + "/Evo_Post.asset", () => ScriptableObject.CreateInstance<VolumeProfile>());
            if (profile.components.Count == 0)
            {
                var tone = profile.Add<Tonemapping>(true);
                tone.mode.Override(TonemappingMode.Neutral);
                var bloom = profile.Add<Bloom>(true);
                bloom.intensity.Override(0.7f);
                bloom.threshold.Override(0.95f);
                bloom.scatter.Override(0.65f);
                var color = profile.Add<ColorAdjustments>(true);
                color.saturation.Override(12f);
                color.contrast.Override(8f);
                var vig = profile.Add<Vignette>(true);
                vig.intensity.Override(0.26f);
                foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
                EditorUtility.SetDirty(profile);
            }

            if (File.Exists(ScenePath)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var vol = new GameObject("Post Processing").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
            new GameObject("GameManager").AddComponent<GameManager>();
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void SetUpPlayer()
        {
            PlayerSettings.productName = "Evolution";
            PlayerSettings.companyName = "Evolution";
            PlayerSettings.runInBackground = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;      // works on hosts that do not send "Content-Encoding: br"
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = true;          // browsers never mix files of two versions
            PlayerSettings.WebGL.template = "PROJECT:Evo";
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        }

        [MenuItem("Evolution/Build Windows")]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/Evolution.exe");

        [MenuItem("Evolution/Build WebGL")]
        public static void BuildWebGL() => Build(BuildTarget.WebGL, BuildTargetGroup.WebGL, "Builds/WebGL");

        static void Build(BuildTarget target, BuildTargetGroup group, string path)
        {
            SetUp();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = target,
                targetGroup = group
            });
            Debug.Log("[Evolution] Build " + report.summary.result + " -> " + path);
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
