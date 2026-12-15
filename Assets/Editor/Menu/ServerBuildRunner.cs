using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace ALS.Editor
{
    public static class ServerBuildRunner
    {
        private const string OutputFolder = "Builds/LinuxServer";
        private const string ExecutableName = "XenoSwarmServer.x86_64";
        private static readonly string[] _serverScenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/CrashSite.unity",
        };

        [MenuItem("ALS/Build/Build Linux Dedicated Server")]
        public static void BuildLinuxServer()
        {
            Directory.CreateDirectory(OutputFolder);
            var options = new BuildPlayerOptions
            {
                scenes = _serverScenes,
                locationPathName = Path.Combine(OutputFolder, ExecutableName),
                target = BuildTarget.StandaloneLinux64,
                subtarget = (int)StandaloneBuildSubtarget.Server,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Linux server build failed: " + report.summary.result);
            }
        }
    }
}
