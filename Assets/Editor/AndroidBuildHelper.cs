#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor helper: configure Android PlayerSettings for the project and export a Gradle project
/// Use: Window -> Export -> Export Android Gradle Project (this is a simple helper)
/// </summary>
public class AndroidBuildHelper : MonoBehaviour
{
    [MenuItem("BirdsSort/Configure Android PlayerSettings")]
    static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "YourCompany";
        PlayerSettings.productName = "Birds Sort 3D";
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel19; // change if needed
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel31;
        PlayerSettings.bundleVersion = "0.1.0";
        Debug.Log("Android player settings configured. Please set keystore manually before release builds.");
    }

    [MenuItem("BirdsSort/Export Gradle Project")]
    static void ExportGradleProject()
    {
        string path = EditorUtility.SaveFolderPanel("Export Android Gradle Project", "", "BirdsSort-GradleExport");
        if (string.IsNullOrEmpty(path)) return;
        // set to export as Gradle
        EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
        string[] scenes = new string[] { EditorBuildSettings.scenes[0].path };
        BuildPipeline.BuildPlayer(scenes, path + "/BirdsSort", BuildTarget.Android, BuildOptions.None);
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        Debug.Log("Gradle project exported to: " + path);
    }
}
#endif
