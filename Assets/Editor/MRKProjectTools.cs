using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class MRKProjectTools
{
    [MenuItem("MRK Racing/Configure Android Landscape")]
    public static void ConfigureAndroid()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        ConfigureBothInputSystems();

        Debug.Log("MRK Racing: Android landscape, ARM64 and Both input backends configured.");
    }

    private static void ConfigureBothInputSystems()
    {
        var playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
        if (playerSettings == null)
        {
            Debug.LogError("MRK Racing: Could not find PlayerSettings; Active Input Handling was not changed.");
            return;
        }

        var serializedSettings = new SerializedObject(playerSettings);
        var activeInputHandler = serializedSettings.FindProperty("activeInputHandler");
        if (activeInputHandler == null)
        {
            Debug.LogError("MRK Racing: Active Input Handling setting was not found; setting was not changed.");
            return;
        }

        activeInputHandler.intValue = 2; // Both: legacy Input Manager + Input System package
        serializedSettings.ApplyModifiedProperties();
    }
}
