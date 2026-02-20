using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public UnityEvent<bool> AnnouncePause;

    [SerializeField] private Playermangement playermangement;
    [SerializeField] private GameObject panel;
    private bool isPaused = false;

    void Start()
    {
        if (playermangement == null) playermangement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        playermangement.togglePause.AddListener(TglePause);
        if (panel == null) panel = GameObject.Find("Panel");

        if (AnnouncePause == null) AnnouncePause = new UnityEvent<bool>();
    }

    public void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            panel.SetActive(false);
            isPaused = false;
            AnnouncePause.Invoke(isPaused);
        }
    }

    void TglePause()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            panel.SetActive(false);
            isPaused = false;
        }
        else
        {
            Time.timeScale = 0f;
            panel.SetActive(true);
            isPaused = true;
        }

        AnnouncePause.Invoke(isPaused);
    }
}
