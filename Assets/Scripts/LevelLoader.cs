using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1.0f;
    }

    public void PlayGame()
    {
        Debug.Log("Letsa Go");
        SceneManager.LoadScene(1);
        Time.timeScale = 1.0f;
    }

    public void PlayTutorial()
    {
        SceneManager.LoadScene(2);
        Time.timeScale = 1.0f;
    }


    public void QuitGame()
    {
        Debug.Log("Bye Bye");
        Application.Quit();
    }
}
