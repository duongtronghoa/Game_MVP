using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AlcheBoom.Editor
{
    public static class FoundationBuild
    {
        public static void BuildWindows()
        {
            const string versionPrefix = "m_EditorVersion: ";
            string versionFile = Path.Combine(Application.dataPath, "../ProjectSettings/ProjectVersion.txt");
            string expectedVersion = File.ReadLines(versionFile).First(line => line.StartsWith(versionPrefix, StringComparison.Ordinal)).Substring(versionPrefix.Length).Trim();
            if (Application.unityVersion != expectedVersion)
                throw new BuildFailedException($"Use Unity {expectedVersion}; current Editor is {Application.unityVersion}.");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
                throw new BuildFailedException("Install Windows standalone build support for this exact Editor patch.");
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length != 2 || scenes[0] != "Assets/_Project/Scenes/Bootstrap.unity" || scenes[1] != "Assets/_Project/Scenes/FoundationSandbox.unity")
                throw new BuildFailedException("Build scenes must be Bootstrap then FoundationSandbox. Restore ProjectSettings/EditorBuildSettings.asset.");
            string output = Environment.GetEnvironmentVariable("ALCHE_BOOM_BUILD_PATH");
            if (string.IsNullOrEmpty(output)) throw new BuildFailedException("ALCHE_BOOM_BUILD_PATH is missing; use tools/unity.ps1 -Action BuildWindows.");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Standard);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Foundation build failed: {report.summary.result}; errors={report.summary.totalErrors}.");
            Debug.Log($"ALCHE_BOOM_BUILD_OK bytes={report.summary.totalSize}");
        }
    }
}
