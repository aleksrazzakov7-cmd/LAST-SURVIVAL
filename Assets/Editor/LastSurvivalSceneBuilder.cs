using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LastSurvivalSceneBuilder
{
    [MenuItem("LAST-SURVIVAL/Build Main Menu Scene")]
    public static void Build()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cameraObject=new GameObject("Main Camera");
        var camera=cameraObject.AddComponent<Camera>();
        camera.tag="MainCamera";
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.08f,.10f,.12f);
        cameraObject.AddComponent<AudioListener>();
        new GameObject("LAST-SURVIVAL Main Menu").AddComponent<MainMenuController>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/MainMenu.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity",true)};
        AssetDatabase.SaveAssets();
        Debug.Log("LAST-SURVIVAL main menu scene generated.");
    }
}
