using UnityEditor;
using UnityEngine;

/// <summary>
/// CI entry point. Unity must import and compile scripts before this method runs.
/// It then creates the base scene and exits successfully.
/// </summary>
public static class MRKProjectValidation
{
    public static void ValidateScripts()
    {
        Debug.Log("MRK Racing: Unity imported and compiled the project scripts.");
        MRKProjectBootstrap.CreateBaseScene();
        AssetDatabase.Refresh();

        if (!System.IO.File.Exists("Assets/Scenes/MRK_Main.unity"))
        {
            Debug.LogError("MRK Racing: Base scene was not generated.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("MRK Racing: Base scene generation verified.");
        EditorApplication.Exit(0);
    }
}
