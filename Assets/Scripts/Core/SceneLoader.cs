using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private const string MenuScene = "MainMenu";
    private const string GameScene = "Game";

    public static void LoadMenu()
    {
        SceneManager.LoadScene(MenuScene);
    }

    public static void LoadGame()
    {
        SceneManager.LoadScene(GameScene);
    }
}