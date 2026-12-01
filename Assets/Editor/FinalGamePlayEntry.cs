using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class FinalGamePlayEntry
{
    const string Menu = "Assets/Scenes/MenuScene.unity";
    const string Game = "Assets/Scenes/FinalGame.unity";

    static FinalGamePlayEntry()
    {
        EditorApplication.delayCall += Configure;
        EditorSceneManager.activeSceneChangedInEditMode += (_, next) => ConfigureScene(next.path);
    }

    static void Configure() => ConfigureScene(SceneManager.GetActiveScene().path);

    static void ConfigureScene(string path)
    {
        if (path == Game || path == Menu)
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Menu);
        else if (AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == Menu)
            EditorSceneManager.playModeStartScene = null;
    }
}
