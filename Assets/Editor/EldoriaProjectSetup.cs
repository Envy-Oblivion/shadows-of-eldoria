#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class EldoriaProjectSetup
{
    private const string DemoScenePath = "Assets/Scenes/EldoriaDemo.unity";

    static EldoriaProjectSetup()
    {
        EditorApplication.delayCall += EnsureDemoScene;
    }

    [MenuItem("Eldoria/Setup Demo Scene")]
    public static void EnsureDemoScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        if (!File.Exists(DemoScenePath))
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, DemoScenePath);
            Debug.Log("Created Eldoria demo scene.");
        }

        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        if (!scenes.Any(s => s.path == DemoScenePath))
        {
            EditorBuildSettings.scenes = scenes
                .Concat(new[] { new EditorBuildSettingsScene(DemoScenePath, true) })
                .ToArray();
        }

        PlayerSettings.productName = "SHADOWS OF ELDORIA";
        PlayerSettings.companyName = "Envy Oblivion";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.envyoblivion.shadowsofeldoria");
    }

    [MenuItem("Eldoria/Build Android APK")]
    public static void BuildAndroidApk()
    {
        EnsureDemoScene();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        string outputDirectory = "Builds/Android";
        Directory.CreateDirectory(outputDirectory);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Path.Combine(outputDirectory, "SHADOWS_OF_ELDORIA.apk"),
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("Android APK created: " + options.locationPathName);
        else
            Debug.LogError("Android build failed. Check the Unity Console and Android Build Support installation.");
    }
}
#endif