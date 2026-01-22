using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{

    public void PlayGame()
    {
        Debug.Log("Letsa Go");
        LoadingSceneManager.Instance.SwitchToScene(1);
    }


    public void QuitGame()
    {
        Debug.Log("Bye Bye");
        Application.Quit();
    }
}
