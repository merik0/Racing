using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// CI entry point. Unity imports and compiles scripts before this method runs.
/// It then generates a fresh base scene and verifies its required components.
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
        var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(MRKProjectBootstrap.ScenePath);
        var buildScenes = EditorBuildSettings.scenes;

        if (sceneAsset == null || buildScenes.Length != 1 ||
            buildScenes[0].path != MRKProjectBootstrap.ScenePath ||
            !buildScenes[0].enabled)
        {
            Debug.LogError("MRK Racing: Generated scene or enabled Build Settings entry is missing.");
            EditorApplication.Exit(1);
            return;
        }

        var loadedScene = EditorSceneManager.OpenScene(MRKProjectBootstrap.ScenePath, OpenSceneMode.Single);
        var cameraObject = GameObject.Find("Main Camera");
        var lightObject = GameObject.Find("Directional Light");
        var runtimeSettings = GameObject.Find("MRK Runtime Settings");

        bool cameraValid = loadedScene.IsValid() && loadedScene.isLoaded &&
                           cameraObject != null &&
                           cameraObject.GetComponent<Camera>() != null &&
                           cameraObject.GetComponent<AudioListener>() != null &&
                           cameraObject.GetComponent<FollowCamera>() != null;
        bool lightValid = lightObject != null && lightObject.GetComponent<Light>() != null;
        bool runtimeValid = runtimeSettings != null &&
                            runtimeSettings.GetComponent<LandscapeBootstrap>() != null &&
                            runtimeSettings.GetComponent<MobileQualitySettings>() != null;

        if (!cameraValid || !lightValid || !runtimeValid)
        {
            Debug.LogError("MRK Racing: Generated scene is missing a required camera, light, or mobile runtime component.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("MRK Racing: Fresh scene, camera, follow camera, audio listener, light, mobile settings and Build Settings verified.");
        EditorApplication.Exit(0);
    }
}
