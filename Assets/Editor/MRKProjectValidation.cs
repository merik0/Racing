using UnityEditor;
using UnityEngine;

/// <summary>
/// CI entry point. Unity imports and compiles scripts before this method runs.
/// It then generates a fresh base scene and verifies the saved scene and build list.
/// </summary>
public static class MRKProjectValidation
{
    public static void ValidateScripts()
    {
        Debug.Log("MRK Racing: Unity imported and compiled the project scripts.");

        if (!MRKProjectBootstrap.CreateBaseSceneForValidation())
        {
            Debug.LogError("MRK Racing: Base scene generation or verification failed.");
            EditorApplication.Exit(1);
            return;
        }

        AssetDatabase.Refresh();
        var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MRKProjectBootstrap.ScenePath);
        var buildScenes = EditorBuildSettings.scenes;

        if (scene == null || buildScenes.Length != 1 ||
            buildScenes[0].path != MRKProjectBootstrap.ScenePath ||
            !buildScenes[0].enabled)
        {
            Debug.LogError("MRK Racing: Generated scene or enabled Build Settings entry is missing.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("MRK Racing: Fresh base scene and enabled Build Settings entry verified.");
        EditorApplication.Exit(0);
    }
}
