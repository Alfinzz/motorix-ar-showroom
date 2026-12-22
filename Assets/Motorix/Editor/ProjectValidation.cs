using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if MOTORIX_VUFORIA
using Vuforia;
#endif

namespace Motorix.Editor
{
    public static class ProjectValidation
    {
        [MenuItem("Tools/MOTORIX/Validate Project")]
        public static void ValidateProject()
        {
            string[] scenes = EditorBuildSettings.globalScenes
                .Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            Require(scenes.SequenceEqual(new[] { ProjectGenerator.MainScene, ProjectGenerator.ArScene }),
                "Build Profiles must start with Main_menu and include AR_camera as the second scene.");
            Require(PlayerSettings.Android.minSdkVersion == AndroidSdkVersions.AndroidApiLevel29 &&
                PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64 &&
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP &&
                PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).SequenceEqual(new[] { GraphicsDeviceType.OpenGLES3 }),
                "Android player settings do not match the project generator.");

            InspectScene(ProjectGenerator.MainScene, scene =>
            {
                CheckButtons(scene, "LoadMultiSceneB", "ShowHowToUse", "ShowAbout", "Exit", "ClosePanels", "ClosePanels");
            });
            InspectScene(ProjectGenerator.ArScene, scene =>
            {
                CheckButtons(scene, "LoadMultiSceneA", "RotateCar", "ZoomIn", "ZoomOut");
                var target = ProjectGenerator.FindRoot(scene, ProjectGenerator.TargetObject);
                Require(target.transform.childCount == 1 &&
                    target.GetComponentInChildren<MeshRenderer>(true) != null, "AR_camera must contain one car model.");
#if MOTORIX_VUFORIA
                var camera = ProjectGenerator.FindRoot(scene, ProjectGenerator.CameraObject);
                var package = PackageInfo.FindForAssetPath("Packages/com.ptc.vuforia.engine/package.json");
                Require(package != null && package.version == "11.4.4", "Vuforia 11.4.4 was not resolved.");
                Require(camera.GetComponent<VuforiaBehaviour>() != null, "AR Camera has no Vuforia behaviour.");
                var observer = target.GetComponent<ImageTargetBehaviour>();
                Require(observer != null && observer.ImageTargetType == ImageTargetType.INSTANT &&
                    Mathf.Approximately(observer.GetSize().x, ProjectGenerator.MarkerWidth) &&
                    new SerializedObject(observer).FindProperty("mInitializedInEditor").boolValue,
                    "Image Target must use From Image and a width of 0.16 m.");
                var texture = observer.GetRuntimeTargetTexture();
                Require(texture != null && AssetDatabase.GetAssetPath(texture) == ProjectGenerator.MarkerPath &&
                    texture.isReadable && texture.width <= 2048 && texture.height <= 2048,
                    "The imported AR marker does not satisfy the From Image settings.");
#else
                throw new InvalidOperationException("Vuforia Engine 11.4.4 is required to validate AR_camera.");
#endif
            });
            Debug.Log("MOTORIX validation passed: scene list, UI bindings, Android settings, Vuforia camera and From Image target.");
        }

        private static void InspectScene(string path, Action<Scene> validate)
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            bool openedHere = !scene.isLoaded;
            if (openedHere)
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                Require(scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                    .All(item => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject) == 0),
                    $"Missing script in {path}.");
                var canvas = ProjectGenerator.FindRoot(scene, "Showroom Canvas");
                Require(canvas.GetComponent<CanvasScaler>().uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
                    canvas.GetComponentInChildren<MotorixSafeArea>() != null &&
                    ProjectGenerator.FindRoot(scene, "Event System").GetComponent<InputSystemUIInputModule>() != null,
                    $"Responsive Canvas or Event System missing in {path}.");
                validate(scene);
            }
            finally
            {
                if (openedHere)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static void CheckButtons(Scene scene, params string[] methods)
        {
            var buttons = ProjectGenerator.FindRoot(scene, "Showroom Canvas").GetComponentsInChildren<Button>(true);
            Require(buttons.All(button => button.onClick.GetPersistentEventCount() == 1 &&
                    button.onClick.GetPersistentTarget(0) != null) &&
                buttons.Select(button => button.onClick.GetPersistentMethodName(0)).OrderBy(name => name)
                    .SequenceEqual(methods.OrderBy(name => name)), $"Missing button binding in {scene.name}.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
