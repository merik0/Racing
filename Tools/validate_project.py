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
bootstrap_file = require_file("Assets/Editor/MRKProjectBootstrap.cs")
validation_file = require_file("Assets/Editor/MRKProjectValidation.cs")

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
        ):
            if package not in dependencies:
                errors.append(f"Required package missing from manifest: {package}")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"Packages/manifest.json is invalid: {exc}")

editor_tools_file = require_file("Assets/Editor/MRKProjectTools.cs")
\nfor path in (vehicle_file, camera_file, input_file, bootstrap_file, validation_file, editor_tools_file):
    if path:
        source = path.read_text(encoding="utf-8")
        if not re.search(r"\b(class|struct)\s+\w+", source):
            errors.append(f"No C# class or struct declaration found in {path.relative_to(ROOT)}")
        if source.count("{") != source.count("}"):
            errors.append(f"Unbalanced braces in {path.relative_to(ROOT)}")

if bootstrap_file:
    source = bootstrap_file.read_text(encoding="utf-8")
    for required in ("MRK_Main.unity", "LandscapeBootstrap", "MobileQualitySettings", "EditorBuildSettings.scenes"):
        if required not in source:
            errors.append(f"Base scene bootstrap is missing expected setup: {required}")

if validation_file:
    source = validation_file.read_text(encoding="utf-8")
    for required in ("CreateBaseSceneForValidation", "EditorBuildSettings.scenes", "EditorApplication.Exit(1)"):
        if required not in source:
            errors.append(f"Unity validation entry point is missing expected check: {required}")

if errors:
    print("MRK Racing structural validation FAILED:")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print("MRK Racing structural validation PASSED.")
print("Unity version, package manifest, gameplay scripts, editor tools and base-scene verification references are present.")
print("Note: this check does not compile C# or replace a Unity Editor build.")
