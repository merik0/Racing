using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MRKAndroidBuild
{
    public static void BuildAndroid()
    {
        Debug.Log("MRK Racing: Preparing Android APK build.");

        if (!MRKProjectBootstrap.CreateBaseSceneForValidation())
        {
            Debug.LogError("MRK Racing: Could not generate the game scene.");
            EditorApplication.Exit(1);
            return;
        }

        MRKProjectTools.ConfigureAndroid();
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mrk.racing");
        PlayerSettings.productName = "MRK Racing";
        PlayerSettings.companyName = "MRK";

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("MRK Racing: No enabled scenes were found.");
            EditorApplication.Exit(1);
            return;
        }

        const string outputPath = "Builds/MRK-Racing.apk";
        Directory.CreateDirectory("Builds");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("MRK Racing: Android build failed. Result: " + report.summary.result);
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("MRK Racing: APK created at " + outputPath +
                  " (" + report.summary.totalSize + " bytes).");
        EditorApplication.Exit(0);
    }
}
