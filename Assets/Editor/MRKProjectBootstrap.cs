using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MRKProjectBootstrap
{
    private const string SceneFolder = "Assets/Scenes";
    public const string ScenePath = SceneFolder + "/MRK_Main.unity";

    [MenuItem("MRK Racing/Create Base Scene")]
    public static void CreateBaseScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog(
                "MRK Racing",
                "MRK_Main sahnesi zaten var. Yeniden oluşturulsun mu?",
                "Yeniden oluştur",
                "Vazgeç"))
            return;

        if (!CreateBaseSceneInternal())
            Debug.LogError("MRK Racing: Base scene creation failed. See the earlier Console error.");
    }

    // Called by CI after deleting any previous output, so a stale scene cannot pass validation.
    public static bool CreateBaseSceneForValidation()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !AssetDatabase.DeleteAsset(ScenePath))
        {
            Debug.LogError("MRK Racing: Could not remove the previous generated scene.");
            return false;
        }

        return CreateBaseSceneInternal();
    }

    private static bool CreateBaseSceneInternal()
    {
        if (!AssetDatabase.IsValidFolder(SceneFolder) &&
            string.IsNullOrEmpty(AssetDatabase.CreateFolder("Assets", "Scenes")))
        {
            Debug.LogError("MRK Racing: Could not create Assets/Scenes.");
            return false;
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
        cameraObject.AddComponent<FollowCamera>();

        var lightObject = new GameObject("Directional Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var runtimeSettings = new GameObject("MRK Runtime Settings");
        runtimeSettings.AddComponent<LandscapeBootstrap>();
        runtimeSettings.AddComponent<MobileQualitySettings>();
        runtimeSettings.AddComponent<RaceUIBootstrap>();

        var trackObject = new GameObject("MRK Procedural Track");
        trackObject.AddComponent<ProceduralTrack>();
        trackObject.AddComponent<RaceProgress>();

        var vehicleSpawnPoint = new GameObject("Vehicle Spawn Point");
        // The first circuit segment is at +X and travels toward +Z.
        vehicleSpawnPoint.transform.position = new Vector3(78f, 0.02f, 0f);
        vehicleSpawnPoint.transform.rotation = Quaternion.identity;
        VehicleSpawner spawner = vehicleSpawnPoint.AddComponent<VehicleSpawner>();
        GameObject starterCarPrefab = MRKVehicleFactory.CreateOrLoadPrefab();
        if (!starterCarPrefab)
        {
            Debug.LogError("MRK Racing: Starter car prefab could not be generated.");
            return false;
        }

        SerializedObject spawnerSettings = new SerializedObject(spawner);
        spawnerSettings.FindProperty("vehiclePrefab").objectReferenceValue = starterCarPrefab;
        spawnerSettings.FindProperty("spawnPoint").objectReferenceValue = vehicleSpawnPoint.transform;
        spawnerSettings.FindProperty("followCamera").objectReferenceValue = cameraObject.GetComponent<FollowCamera>();
        spawnerSettings.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError("MRK Racing: Could not save the base scene.");
            return false;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        var savedScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        if (savedScene == null || EditorBuildSettings.scenes.Length != 1 ||
            EditorBuildSettings.scenes[0].path != ScenePath ||
            !EditorBuildSettings.scenes[0].enabled)
        {
            Debug.LogError("MRK Racing: Saved scene or Build Settings verification failed.");
            return false;
        }

        Debug.Log("MRK Racing: Base scene created and verified with camera, follow-camera component, light, mobile runtime settings, procedural circuit and generated starter vehicle prefab.");
        return true;
    }
}
