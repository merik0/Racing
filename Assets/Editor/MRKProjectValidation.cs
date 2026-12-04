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
                            runtimeSettings.GetComponent<MobileQualitySettings>() != null &&
                            runtimeSettings.GetComponent<RaceUIBootstrap>() != null;

        var trackObject = GameObject.Find("MRK Procedural Track");
        bool trackValid = trackObject != null &&
                          trackObject.GetComponent<ProceduralTrack>() != null &&
                          trackObject.GetComponent<RaceProgress>() != null;

        var spawnObject = GameObject.Find("Vehicle Spawn Point");
        var spawner = spawnObject ? spawnObject.GetComponent<VehicleSpawner>() : null;
        bool vehicleValid = false;
        if (spawner != null)
        {
            var spawnerSettings = new SerializedObject(spawner);
            var prefabProperty = spawnerSettings.FindProperty("vehiclePrefab");
            var spawnProperty = spawnerSettings.FindProperty("spawnPoint");
            var cameraProperty = spawnerSettings.FindProperty("followCamera");
            GameObject vehiclePrefab = prefabProperty != null
                ? prefabProperty.objectReferenceValue as GameObject
                : null;

            if (vehiclePrefab != null)
            {
                var controller = vehiclePrefab.GetComponent<VehicleController>();
                var input = vehiclePrefab.GetComponent<DriveInputAggregator>();
                vehicleValid = controller != null && input != null &&
                    vehiclePrefab.GetComponent<Rigidbody>() != null &&
                    vehiclePrefab.GetComponent<VehicleRecovery>() != null &&
                    vehiclePrefab.GetComponent<VehicleEngineAudio>() != null &&
                    vehiclePrefab.GetComponent<VehicleBrakeLights>() != null &&
                    controller.frontLeft != null && controller.frontRight != null &&
                    controller.rearLeft != null && controller.rearRight != null &&
                    controller.frontLeftMesh != null && controller.frontRightMesh != null &&
                    controller.rearLeftMesh != null && controller.rearRightMesh != null &&
                    input.vehicle == controller &&
                    spawnProperty != null && spawnProperty.objectReferenceValue == spawnObject.transform &&
                    cameraProperty != null && cameraProperty.objectReferenceValue == cameraObject.GetComponent<FollowCamera>();
            }
        }

        if (!cameraValid || !lightValid || !runtimeValid || !trackValid || !vehicleValid)
        {
            Debug.LogError("MRK Racing: Generated scene verification failed. Check camera, light, HUD, track, race progression, vehicle prefab, recovery/audio/brake-light components, wheel colliders and visual meshes, input link and spawn references.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("MRK Racing: Fresh scene verified: camera, audio, light, landscape, mobile quality, HUD, track, race progression, vehicle prefab, four WheelColliders and visual meshes, recovery/audio/brake lights, input link and spawn/camera references.");
        EditorApplication.Exit(0);
    }
}
