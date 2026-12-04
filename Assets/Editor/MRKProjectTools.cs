using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
#if UNITY_6000_0_OR_NEWER
using UnityEditor.Build.Profile;
#endif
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

        if (!ConfigureBothInputSystems())
        {
            Debug.LogError("MRK Racing: Android settings were applied, but Both input handling could not be configured.");
            return;
        }

        Debug.Log("MRK Racing: Android landscape, IL2CPP, ARM64 and Both input backends configured.");
    }

    private static bool ConfigureBothInputSystems()
    {
        const string propertyName = "activeInputHandler";
        PlayerSettings playerSettings = null;

#if UNITY_6000_0_OR_NEWER
        // Unity 6 stores global Player Settings behind BuildProfile.
        var buildProfileType = typeof(BuildProfile);
        var globalField = buildProfileType.GetField("s_GlobalPlayerSettings", BindingFlags.Static | BindingFlags.NonPublic);
        if (globalField == null)
        {
            Debug.LogError("MRK Racing: Unity 6 global Player Settings field was not found.");
            return false;
        }

        playerSettings = globalField.GetValue(null) as PlayerSettings;
        var activeProfile = BuildProfile.GetActiveBuildProfile();
        if (activeProfile != null)
        {
            var overrideField = buildProfileType.GetField("m_PlayerSettings", BindingFlags.Instance | BindingFlags.NonPublic);
            if (overrideField == null)
            {
                Debug.LogError("MRK Racing: Active Build Profile Player Settings field was not found.");
                return false;
            }

            var profileSettings = overrideField.GetValue(activeProfile) as PlayerSettings;
            if (profileSettings != null)
                playerSettings = profileSettings;
        }
#else
        playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
#endif

        if (playerSettings == null)
        {
            Debug.LogError("MRK Racing: Player Settings asset could not be found.");
            return false;
        }

        var serializedSettings = new SerializedObject(playerSettings);
        var activeInputHandler = serializedSettings.FindProperty(propertyName);
        if (activeInputHandler == null)
        {
            Debug.LogError("MRK Racing: Active Input Handling setting was not found.");
            return false;
        }

        activeInputHandler.intValue = 2; // Both: legacy Input Manager + Input System package
        serializedSettings.ApplyModifiedProperties();
        return true;
    }
}
