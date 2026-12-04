using UnityEditor;
using UnityEngine;

/// <summary>
/// A lightweight CI entry point. Unity must successfully import and compile
/// the project's scripts before this method can be invoked.
/// This intentionally does not create scenes, assets, or an APK.
/// </summary>
public static class MRKProjectValidation
{
    public static void ValidateScripts()
    {
        Debug.Log("MRK Racing: Unity opened the project and compiled its scripts successfully.");
        EditorApplication.Exit(0);
    }
}
