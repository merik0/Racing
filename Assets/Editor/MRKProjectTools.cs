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
        Debug.Log("MRK Racing: Android landscape and ARM64 configured.");
    }
}
