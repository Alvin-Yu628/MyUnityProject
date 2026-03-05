using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1.0f;
    }

    public void PlayGame()
    {
        Debug.Log("Letsa Go");
        SceneManager.LoadScene("easy level");
        Time.timeScale = 1.0f;
    }

    public void PlayTutorial()
    {
        SceneManager.LoadScene("Tutorial");
        Time.timeScale = 1.0f;
    }


    public void QuitGame()
    {
        Debug.Log("Bye Bye");
        Application.Quit();
    }
}
