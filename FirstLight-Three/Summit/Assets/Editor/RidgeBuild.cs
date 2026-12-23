using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public class RidgeBuild
{
    public static void Run()
    {
        var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Ridge", typeof(Camera), typeof(AudioListener), typeof(Summit));
        cam.tag = "MainCamera";
        EditorSceneManager.SaveScene(sc, "Assets/Ridge.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Ridge.unity", true) };
        PlayerSettings.productName = "First Light";
        PlayerSettings.companyName = "North Ridge";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Ridge.unity" }, "../Build/FirstLight.exe",
                                               BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Failed");
    }
}
