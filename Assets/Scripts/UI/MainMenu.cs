using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        LevelFlow.StartGame();
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
