using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds the browser version (Q25). Menu: Pixel Game > Build WebGL, or from
/// a command line once the WebGL module is installed:
///   Unity.exe -batchmode -quit -projectPath <project> -executeMethod BuildWebGL.Build
/// The output lands in webgl-build/ next to the project (gitignored); host
/// that folder on Cloudflare Pages to share the game.
/// </summary>
public static class BuildWebGL
{
    public const string OutputFolder = "webgl-build";
    private const string BootScenePath = "Assets/Scenes/Boot.unity";

    [MenuItem("Pixel Game/Build WebGL")]
    public static void BuildFromMenu()
    {
        Build();
    }

    public static void Build()
    {
        EnsureBootScene();

        string projectRoot = Path.GetDirectoryName(Application.dataPath);
        string output = Path.Combine(projectRoot, OutputFolder);
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { BootScenePath },
            locationPathName = output,
            target = BuildTarget.WebGL
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("WebGL build ready: " + output);
        }
        else
        {
            Debug.LogError("WebGL build failed: " + report.summary.result);
        }
    }

    /// <summary>The game builds itself at runtime, so the build only needs one
    /// empty boot scene with a camera for GameBootstrap to take over.</summary>
    private static void EnsureBootScene()
    {
        if (File.Exists(Path.Combine(Application.dataPath, "Scenes/Boot.unity")))
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScenePath, true) };
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        EditorSceneManager.SaveScene(scene, BootScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScenePath, true) };
    }
}
