using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MRKProjectBootstrap
{
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = SceneFolder + "/MRK_Main.unity";

    [MenuItem("MRK Racing/Create Base Scene")]
    public static void CreateBaseScene()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MRK_Main";

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1000f;
        cameraObject.transform.position = new Vector3(0f, 5f, -10f);
        cameraObject.transform.rotation = Quaternion.Euler(20f, 0f, 0f);
        cameraObject.AddComponent<AudioListener>();

        var lightObject = new GameObject("Directional Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var runtimeSettings = new GameObject("MRK Runtime Settings");
        runtimeSettings.AddComponent<LandscapeBootstrap>();
        runtimeSettings.AddComponent<MobileQualitySettings>();

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError("MRK Racing: Could not save the base scene.");
            return;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("MRK Racing: Base scene created with camera, light and mobile runtime settings; added to Build Settings. No track or vehicle assets were added.");
    }
}
