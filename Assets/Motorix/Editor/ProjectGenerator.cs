using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
#if MOTORIX_VUFORIA
using Vuforia;
#endif

namespace Motorix.Editor
{
    public static class ProjectGenerator
    {
        private const string Art = "Assets/Motorix/Art/";
        private const string Generated = "Assets/Motorix/Generated/";
        internal const string FadeTexture = Generated + "HeroFade.png";
        internal const string MainScene = "Assets/Scenes/Main_menu.unity";
        internal const string ArScene = "Assets/Scenes/AR_camera.unity";
        internal const string MarkerPath = Art + "MotorixMarker.png";
        internal const string TargetObject = "MOTORIX Image Target";
        internal const string CameraObject = "AR Camera";
        internal const float MarkerWidth = .16f;
        private const string LicenseFile = "UserSettings/MotorixVuforiaLicense.txt";
        private const string VuforiaConfigPath = "Assets/Resources/VuforiaConfiguration.asset";
        private const string AndroidId = "com.motorix.arshowroom";
        private const string ApkPath = "Builds/Android/MOTORIX-AR-Showroom.apk";

        [InitializeOnLoadMethod]
        private static void ScheduleFirstImport()
        {
            if (!Application.isBatchMode)
                EditorApplication.delayCall += GenerateOnFirstImport;
        }

        private static void GenerateOnFirstImport()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += GenerateOnFirstImport;
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (!File.Exists(MainScene) || !File.Exists(ArScene))
            {
                GenerateProject();
                return;
            }
#if MOTORIX_VUFORIA
            if (File.Exists(LicenseFile))
                ConfigureLicense();
#endif
        }

        [MenuItem("Tools/MOTORIX/Generate Project")]
        public static void GenerateProject()
        {
            Directory.CreateDirectory(Generated);
            AssetDatabase.Refresh();
            EnsureFadeTexture();
            Texture2D hero = PreparePicture(Art + "ShowroomHero.png", false);
            Texture2D marker = PreparePicture(MarkerPath, true);
            GameObject car = ConceptCar.GetOrCreate();

            CreateSceneIfMissing(MainScene, () =>
            {
                CreateCamera("Menu Camera");
                new ShowroomUi().MainMenu(hero, marker);
            });
            CreateSceneIfMissing(ArScene, () =>
            {
                CreateCamera(CameraObject);
                CreateLight("Key Light", new Vector3(42, -30, 0), 2.1f, new Color(1f, .95f, .90f));
                CreateLight("Fill Light", new Vector3(34, 134, 0), .65f, new Color(.69f, .90f, 1f));
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(.28f, .29f, .32f);

                var target = new GameObject(TargetObject);
                var model = (GameObject)PrefabUtility.InstantiatePrefab(car, target.transform);
                model.transform.localScale = Vector3.one * .033f;
                new ShowroomUi().ArCamera(target, model.transform);
            });

            ApplyBuildSettings();
#if MOTORIX_VUFORIA
            ConfigureArScene(marker);
            ConfigureLicense();
#else
            Debug.LogWarning("MOTORIX: install Vuforia Engine 11.4.4 and run Generate Project again.");
#endif
            AssetDatabase.SaveAssets();
            Debug.Log("MOTORIX: Main_menu and AR_camera are in the Build Profiles scene list.");
        }

        private static void CreateSceneIfMissing(string path, Action populate)
        {
            if (File.Exists(path))
                return;

            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                populate();
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new IOException($"Could not save scene {path}.");
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded)
                    SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static Camera CreateCamera(string name)
        {
            var root = new GameObject(name, typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            var camera = root.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(16, 17, 20, 255);
            camera.nearClipPlane = .01f;
            camera.farClipPlane = 20f;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            return camera;
        }

        private static void CreateLight(string name, Vector3 orientation, float intensity, Color color)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(orientation);
            light.intensity = intensity;
            light.color = color;
        }

        private static void EnsureFadeTexture()
        {
            if (File.Exists(FadeTexture))
                return;

            var texture = new Texture2D(2, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < texture.height; y++)
            for (int x = 0; x < texture.width; x++)
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0, 1, y / 127f)));
            texture.Apply();
            File.WriteAllBytes(FadeTexture, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(FadeTexture, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(FadeTexture);
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static Texture2D PreparePicture(string path, bool forTracking)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                throw new FileNotFoundException("MOTORIX image is missing.", path);

            var compression = forTracking ? TextureImporterCompression.Uncompressed :
                TextureImporterCompression.CompressedHQ;
            if (importer.isReadable != forTracking || importer.textureCompression != compression ||
                importer.npotScale != TextureImporterNPOTScale.None || importer.mipmapEnabled ||
                importer.wrapMode != TextureWrapMode.Clamp || importer.maxTextureSize != 2048)
            {
                importer.isReadable = forTracking;
                importer.textureCompression = compression;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void ApplyBuildSettings()
        {
            EditorBuildSettings.globalScenes = new[]
            {
                new EditorBuildSettingsScene(MainScene, true),
                new EditorBuildSettingsScene(ArScene, true)
            };
            PlayerSettings.productName = "MOTORIX AR Showroom";
            PlayerSettings.companyName = "MOTORIX";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidId);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        }

#if MOTORIX_VUFORIA
        private static void ConfigureArScene(Texture2D marker)
        {
            Scene scene = SceneManager.GetSceneByPath(ArScene);
            bool openedHere = !scene.isLoaded;
            if (openedHere)
                scene = EditorSceneManager.OpenScene(ArScene, OpenSceneMode.Additive);
            try
            {
                GameObject camera = FindRoot(scene, CameraObject);
                GameObject target = FindRoot(scene, TargetObject);
                if (camera.GetComponent<VuforiaBehaviour>() == null)
                    camera.AddComponent<VuforiaBehaviour>();
                var observer = target.GetComponent<ImageTargetBehaviour>();
                if (observer == null)
                    observer = target.AddComponent<ImageTargetBehaviour>();

                var serialized = new SerializedObject(observer);
                serialized.FindProperty("mImageTargetType").intValue = (int)ImageTargetType.INSTANT;
                serialized.FindProperty("mInitializedInEditor").boolValue = true;
                serialized.FindProperty("mRuntimeTexture").objectReferenceValue = marker;
                serialized.FindProperty("mTrackableName").stringValue = "MOTORIX_R01";
                serialized.FindProperty("mWidth").floatValue = MarkerWidth;
                serialized.FindProperty("mHeight").floatValue = MarkerWidth * marker.height / marker.width;
                serialized.FindProperty("mAspectRatio").floatValue = (float)marker.height / marker.width;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                if (scene.isDirty && !EditorSceneManager.SaveScene(scene))
                    throw new IOException($"Could not save scene {ArScene}.");
            }
            finally
            {
                if (openedHere)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static void ConfigureLicense()
        {
            var configuration = VuforiaConfiguration.Instance;
            bool changed = false;
            if (File.Exists(LicenseFile) && string.IsNullOrWhiteSpace(configuration.Vuforia.LicenseKey))
            {
                configuration.Vuforia.LicenseKey = File.ReadAllText(LicenseFile).Trim();
                changed = true;
            }
            if (configuration.Vuforia.DelayedInitialization)
            {
                configuration.Vuforia.DelayedInitialization = false;
                changed = true;
            }
            if (!configuration.VideoBackground.VideoBackgroundEnabled)
            {
                configuration.VideoBackground.VideoBackgroundEnabled = true;
                changed = true;
            }
            if (!EditorUtility.IsPersistent(configuration))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(VuforiaConfigPath));
                AssetDatabase.CreateAsset(configuration, VuforiaConfigPath);
            }
            else if (changed)
            {
                EditorUtility.SetDirty(configuration);
                AssetDatabase.SaveAssetIfDirty(configuration);
            }
        }
#endif

        internal static GameObject FindRoot(Scene scene, string name) =>
            scene.GetRootGameObjects().Single(root => root.name == name);

        [MenuItem("Tools/MOTORIX/Build Android APK")]
        public static void BuildAndroid()
        {
            GenerateProject();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Install Android Build Support, SDK & NDK Tools and OpenJDK for this Unity Editor.");

#if MOTORIX_VUFORIA
            if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
                throw new BuildFailedException("Set the App License Key in Vuforia Configuration.");
#else
            throw new BuildFailedException("Install Vuforia Engine 11.4.4 before building.");
#endif
            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { MainScene, ArScene },
                locationPathName = ApkPath,
                target = BuildTarget.Android
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"MOTORIX Android build result: {report.summary.result}.");
            Debug.Log($"MOTORIX APK: {ApkPath}");
        }
    }
}
