using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Motorix.Editor
{
    internal static class RequestedApkBuild
    {
        private static readonly string Root = Directory.GetParent(Application.dataPath).FullName;
        private static readonly string Request = Path.Combine(Root, "Logs", "MotorixApkBuild.request");
        private static readonly string Status = Path.Combine(Root, "Logs", "MotorixApkBuild.status");
        private static readonly string Restart = Path.Combine(Root, "Logs", "MotorixApkBuild.restarted");
        private static readonly string Apk = Path.Combine(Root, "Builds", "Android", "MOTORIX-AR-Showroom.apk");
        private static double nextCheck;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            if (Application.isBatchMode || !File.Exists(Request))
                return;

            WriteStatus("QUEUED");
            EditorApplication.update += CheckBuild;
        }

        private static void CheckBuild()
        {
            if (EditorApplication.timeSinceStartup < nextCheck)
                return;
            nextCheck = EditorApplication.timeSinceStartup + 3d;

            if (EditorApplication.isPlaying)
            {
                WriteStatus("EXITING_PLAY_MODE");
                EditorApplication.isPlaying = false;
                return;
            }

            if (EditorApplication.isUpdating || EditorApplication.isCompiling ||
                EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            {
                WriteStatus($"WAITING_FOR_EDITOR: updating={EditorApplication.isUpdating}, compiling={EditorApplication.isCompiling}, changingPlayMode={EditorApplication.isPlayingOrWillChangePlaymode}, building={BuildPipeline.isBuildingPlayer}");
                return;
            }

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                RestartToLoadAndroid();
                return;
            }

            EditorApplication.update -= CheckBuild;
            if (!File.Exists(Request))
                return;

            try
            {
                File.Delete(Request);
                WriteStatus("BUILDING");
                ProjectGenerator.BuildAndroid();
                var apk = new FileInfo(Apk);
                if (!apk.Exists || apk.Length == 0)
                    throw new IOException("Unity did not write an APK.");
                WriteStatus($"SUCCEEDED\n{apk.FullName}\n{apk.Length}");
            }
            catch (Exception error)
            {
                WriteStatus($"FAILED\n{error}");
                Debug.LogException(error);
            }
        }

        private static void RestartToLoadAndroid()
        {
            if (File.Exists(Restart))
            {
                WriteStatus("WAITING_FOR_ANDROID_SUPPORT");
                return;
            }

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isDirty)
                {
                    WriteStatus("WAITING_FOR_UNSAVED_SCENES");
                    return;
                }
            }

            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                WriteStatus("WAITING_FOR_PREFAB_STAGE");
                return;
            }

            string android = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines", "AndroidPlayer");
            if (!File.Exists(Path.Combine(android, "UnityEditor.Android.Extensions.dll")))
                return;

            File.WriteAllText(Restart, DateTime.UtcNow.ToString("O"));
            WriteStatus("RESTARTING_EDITOR_TO_LOAD_ANDROID");
            EditorApplication.update -= CheckBuild;
            EditorApplication.OpenProject(Root);
        }

        private static void WriteStatus(string message)
        {
            if (!File.Exists(Status) || File.ReadAllText(Status) != message)
                File.WriteAllText(Status, message);
        }
    }
}
