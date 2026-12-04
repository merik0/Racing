#!/usr/bin/env python3
"""License-free structural checks for the MRK Racing Unity repository."""
import json
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []

def require_file(relative_path):
    path = ROOT / relative_path
    if not path.is_file():
        errors.append(f"Missing required file: {relative_path}")
        return None
    return path

version_file = require_file("ProjectSettings/ProjectVersion.txt")
manifest_file = require_file("Packages/manifest.json")
vehicle_file = require_file("Assets/Scripts/VehicleController.cs")
camera_file = require_file("Assets/Scripts/FollowCamera.cs")
input_file = require_file("Assets/Scripts/DriveInputAggregator.cs")
hold_input_file = require_file("Assets/Scripts/HoldDriveInput.cs")
recovery_file = require_file("Assets/Scripts/VehicleRecovery.cs")
race_ui_file = require_file("Assets/Scripts/RaceUIBootstrap.cs")
vehicle_factory_file = require_file("Assets/Editor/MRKVehicleFactory.cs")
hud_file = require_file("Assets/Scripts/RaceHUD.cs")
landscape_file = require_file("Assets/Scripts/LandscapeBootstrap.cs")
quality_file = require_file("Assets/Scripts/MobileQualitySettings.cs")
spawner_file = require_file("Assets/Scripts/VehicleSpawner.cs")
track_file = require_file("Assets/Scripts/ProceduralTrack.cs")
race_progress_file = require_file("Assets/Scripts/RaceProgress.cs")
race_checkpoint_file = require_file("Assets/Scripts/RaceCheckpoint.cs")
engine_audio_file = require_file("Assets/Scripts/VehicleEngineAudio.cs")
brake_lights_file = require_file("Assets/Scripts/VehicleBrakeLights.cs")
bootstrap_file = require_file("Assets/Editor/MRKProjectBootstrap.cs")
validation_file = require_file("Assets/Editor/MRKProjectValidation.cs")
editor_tools_file = require_file("Assets/Editor/MRKProjectTools.cs")

if version_file:
    version_text = version_file.read_text(encoding="utf-8")
    if "m_EditorVersion: 6000.0.68f1" not in version_text:
        errors.append("ProjectVersion.txt does not match the pinned Unity editor version.")

if manifest_file:
    try:
        manifest = json.loads(manifest_file.read_text(encoding="utf-8"))
        dependencies = manifest.get("dependencies", {})
        for package in (
            "com.unity.render-pipelines.universal",
            "com.unity.inputsystem",
            "com.unity.ugui",
            "com.unity.textmeshpro",
        ):
            if package not in dependencies:
                errors.append(f"Required package missing from manifest: {package}")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"Packages/manifest.json is invalid: {exc}")

source_files = {
    "vehicle controller": vehicle_file,
    "follow camera": camera_file,
    "drive input aggregator": input_file,
    "hold input": hold_input_file,
    "vehicle recovery": recovery_file,
    "race UI bootstrap": race_ui_file,
    "vehicle prefab factory": vehicle_factory_file,
    "race HUD": hud_file,
    "landscape bootstrap": landscape_file,
    "mobile quality settings": quality_file,
    "vehicle spawner": spawner_file,
    "procedural track": track_file,
    "race progress": race_progress_file,
    "race checkpoint": race_checkpoint_file,
    "vehicle engine audio": engine_audio_file,
    "vehicle brake lights": brake_lights_file,
    "scene bootstrap": bootstrap_file,
    "Unity validation entry point": validation_file,
    "editor tools": editor_tools_file,
}

sources = {}
for label, path in source_files.items():
    if not path:
        continue
    source = path.read_text(encoding="utf-8")
    sources[label] = source
    if not re.search(r"\b(class|struct)\s+\w+", source):
        errors.append(f"No C# class or struct declaration found in {path.relative_to(ROOT)}")
    if source.count("{") != source.count("}"):
        errors.append(f"Unbalanced braces in {path.relative_to(ROOT)}")

def require_tokens(label, tokens, description):
    source = sources.get(label)
    if source is None:
        return
    for token in tokens:
        if token not in source:
            errors.append(f"{description} is missing expected code: {token}")

require_tokens("vehicle engine audio", ("Time.timeScale <= 0f", "engineSource.Pause()", "engineSource.UnPause()"), "Pause-aware engine audio");
require_tokens("vehicle controller",
    ("FixedUpdate", "WheelCollider", "Rigidbody", "SetInput", "motorTorque", "brakeTorque", "steerAngle", "ApplyAntiRoll", "GetTractionFactor", "HasAllWheelColliders"),
    "Vehicle controller")
require_tokens("follow camera",
    ("HandleTouchInput", "SphereCast", "TryFindTarget", "FindFirstObjectByType", "TouchPhase.Moved", "Input.touchCount == 2", "minDistance", "maxDistance", "ResetCamera"),
    "Follow camera")
require_tokens("drive input aggregator",
    ("SetButton", "ApplyInput", "SetInput", "OnApplicationFocus", "OnApplicationPause", "ClearInput"),
    "Mobile input safety")
require_tokens("vehicle recovery", ("fallThreshold", "SetRecoveryPose", "Recover", "angularVelocity", "SetInput"), "Automatic vehicle recovery")
require_tokens("hold input",
    ("IPointerDownHandler", "IPointerUpHandler", "IPointerExitHandler", "FindFirstObjectByType", "SetHeld"),
    "Mobile hold controls")
require_tokens("race UI bootstrap", ("CanvasScaler", "GraphicRaycaster", "CreateHoldButton", "HoldDriveInput", "SpeedKph", "CurrentLap", "RaceTime", "progress.StatusMessage", "StandaloneInputModule", "CreatePauseMenu", "TogglePause", "RestartRace", "SceneManager.LoadScene", "Time.timeScale = 1f;"), "Runtime race HUD and mobile controls")
require_tokens("vehicle prefab factory", ("CreateOrLoadPrefab", "WheelCollider", "VehicleController", "DriveInputAggregator", "VehicleEngineAudio", "VehicleBrakeLights", "SaveAsPrefabAsset", "BoxCollider", "CreateSportDetails", "CreateWheelRims"), "Starter vehicle prefab")
require_tokens("race HUD", ("TMP_Text", "SpeedKph", "FindFirstObjectByType", "WAITING FOR VEHICLE", "READY"), "Race HUD")
require_tokens("landscape bootstrap",
    ("LandscapeLeft", "autorotateToLandscapeRight", "autorotateToPortrait = false"),
    "Landscape settings")
require_tokens("mobile quality settings",
    ("targetFrameRate", "antiAliasing", "NeverSleep"),
    "Mobile quality settings")
require_tokens("race progress",
    ("RegisterCheckpoint", "completedLaps", "totalLaps", "raceFinished", "FormatTime", "CurrentLap", "NextCheckpointIndex", "StatusMessage", "statusMessage"),
    "Race lap progression")
require_tokens("race checkpoint",
    ("OnTriggerEnter", "GetComponentInParent<VehicleController>", "RegisterCheckpoint", "isTrigger"),
    "Race checkpoint trigger")
require_tokens("procedural track",
    ("GenerateTrack", "MeshCollider", "CreateRoad", "CreateBarriers", "CreateGround", "radiusX", "radiusZ"),
    "Procedural circuit")
require_tokens("vehicle spawner",
    ("SpawnVehicle", "ValidateVehicle", "vehiclePrefab", "VehicleController", "DriveInputAggregator",
     "Rigidbody", "frontLeft", "frontRight", "rearLeft", "rearRight",
     "followCamera.target", "Duplicate spawn was prevented"),
    "Vehicle spawn system")
require_tokens("scene bootstrap",
    ("MRK_Main.unity", "LandscapeBootstrap", "MobileQualitySettings", "FollowCamera", "Vehicle Spawn Point", "VehicleSpawner", "ProceduralTrack", "RaceProgress", "RaceUIBootstrap", "MRK Procedural Track", "EditorBuildSettings.scenes"),
    "Base scene bootstrap")
require_tokens("Unity validation entry point",
    ("CreateBaseSceneForValidation", "EditorBuildSettings.scenes", "EditorApplication.Exit(1)"),
    "Unity validation entry point")
require_tokens("editor tools",
    ("ConfigureAndroid", "LandscapeLeft", "ScriptingImplementation.IL2CPP",
     "AndroidArchitecture.ARM64", "activeInputHandler.intValue = 2",
     "ApplyModifiedProperties"),
    "Android build and input configuration")

if errors:
    print("MRK Racing structural validation FAILED:")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print("MRK Racing structural validation PASSED.")
print("Unity version, packages, gameplay, mobile controls, camera and scene setup references are present.")
print("Note: this check does not compile C# or replace a Unity Editor build.")
