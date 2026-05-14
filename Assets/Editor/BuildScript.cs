using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

namespace HappyIsland.Editor
{
    public static class BuildScript
    {
        private static string[] GetScenes()
        {
            return new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Game.unity"
            };
        }

        [MenuItem("Happy Island/Build/Android")]
        public static void BuildAndroid()
        {
            string buildPath = GetArg("-buildPath") ?? "Builds/Android";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = Path.Combine(buildPath, "HappyIsland.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            // Android settings
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.Android.bundleVersionCode = PlayerSettings.Android.bundleVersionCode + 1;

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Android build succeeded: {summary.totalSize / 1024 / 1024} MB");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError("Android build failed!");
            }
        }

        [MenuItem("Happy Island/Build/iOS")]
        public static void BuildiOS()
        {
            string buildPath = GetArg("-buildPath") ?? "Builds/iOS";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = buildPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            // iOS settings
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.targetOSVersionString = "12.0";

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"iOS build succeeded: {summary.totalSize / 1024 / 1024} MB");
                Debug.Log("Open the Xcode project to sign and build for TestFlight");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError("iOS build failed!");
            }
        }

        [MenuItem("Happy Island/Build/Linux Server")]
        public static void BuildLinuxServer()
        {
            string buildPath = GetArg("-buildPath") ?? "Builds/Linux/Server";
            
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetScenes(),
                locationPathName = Path.Combine(buildPath, "HappyIslandServer.x86_64"),
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.EnableHeadlessMode | BuildOptions.DetachBuildPlayer
            };

            // Server settings
            EditorUserBuildSettings.standaloneBuildSubtarget = StandaloneBuildSubtarget.Server;

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Linux server build succeeded: {summary.totalSize / 1024 / 1024} MB");
                
                // Copy to Docker build context
                string dockerPath = Path.Combine(Directory.GetCurrentDirectory(), "Builds/Linux/Server");
                Debug.Log($"Server files ready for Docker at: {dockerPath}");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError("Linux server build failed!");
            }
        }

        [MenuItem("Happy Island/Build/All")]
        public static void BuildAll()
        {
            BuildAndroid();
            BuildiOS();
            BuildLinuxServer();
        }

        private static string GetArg(string name)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == name && args.Length > i + 1)
                {
                    return args[i + 1];
                }
            }
            return null;
        }

        [MenuItem("Happy Island/Setup/Create Folders")]
        public static void CreateFolderStructure()
        {
            string[] folders = new[]
            {
                "Assets/Scenes",
                "Assets/Prefabs/Players",
                "Assets/Prefabs/Enemies",
                "Assets/Prefabs/Resources",
                "Assets/Prefabs/Structures",
                "Assets/Prefabs/UI",
                "Assets/ScriptableObjects/Items",
                "Assets/ScriptableObjects/Recipes",
                "Assets/ScriptableObjects/Achievements",
                "Assets/Resources/Materials",
                "Assets/Resources/Audio",
                "Assets/Resources/Fonts"
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
                    string newFolder = Path.GetFileName(folder);
                    AssetDatabase.CreateFolder(parent, newFolder);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("Folder structure created!");
        }
    }
}
