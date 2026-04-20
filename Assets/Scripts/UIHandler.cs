using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{

    public UnityEvent<bool, string> fireEvent = new UnityEvent<bool, string>();

    [SerializeField]
    private PointS points;

    [SerializeField]
    private GameObject[] texts;

    [SerializeField]
    private PlayerInputManager inputManager;

    [SerializeField]
    private TasksManager tasksManager;

    [Header("Task Sprites")]
    [SerializeField]
    public Sprite coffee_sprite;
    [SerializeField]
    public Sprite email_sprite;
    [SerializeField]
    public Sprite paper_sprite;
    [SerializeField]
    public Sprite check_sprite;
    [SerializeField]
    public Sprite phone_sprite;

    [Space(5)]
    [Header("HP Sprites")]
    [SerializeField]
    public Sprite heart_sprite;
    [SerializeField]
    public Sprite heart_broken;

    [SerializeField]
    private GameObject[] images;

    [SerializeField]
    private TextMeshProUGUI timerLabel;

    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private TextMeshProUGUI winnerLabel;
    [SerializeField]
    private UIAnchor uiAnchor;

    [SerializeField]
    private PauseMenu pauseMenu;
    
    private string[] psKeys = {"Circle", "Triangle", "Square", "Cross"};
    private string[] xboxKeys = { "B", "A", "Y", "X" };

    private Coroutine coroutine;
    private Dictionary<string, Coroutine> plrCoroutines = new Dictionary<string, Coroutine>();

    private bool ContainsAny(string text, string[] values)
    {
        StringComparison compare = StringComparison.OrdinalIgnoreCase;

        foreach (string value in values)
        {
            if (!string.IsNullOrEmpty(value) && text.IndexOf(value, compare) >= 0) return true;
        }

        return false;
    } 

    public void toggleActive(string parentName, string textName, bool isActive)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].name == parentName)
            {
                Transform tmp = texts[i].transform.Find(textName);
                if (tmp != null)
                {
                    tmp.gameObject.SetActive(isActive);
                    break;
                }
            }
        }
    }

    public void updateText(string parentName, string textName, string textContent)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].name == parentName)
            {
                Transform tmp = texts[i].transform.Find(textName);

                if (tmp != null)
                {
                    TMP_Text tmp_t = tmp.GetComponent<TMP_Text>();
                    tmp_t.text = textContent;
                    break;
                }
            }
        }
    }

    public void updateColorText(string parentName, string textName, Color color)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].name == parentName)
            {
                Transform tmp = texts[i].transform.Find(textName);

                if (tmp != null)
                {
                    TMP_Text tmp_t = tmp.GetComponent<TMP_Text>();
                    tmp_t.color = color;
                    break;
                }
            }
        }
    }

    public void updatePoints(string playerName, int pointAmount)
    {
        updateText(playerName, "Points", $"{pointAmount} pts");
        toggleActive("Player" + inputManager.playerCount, "Points", true);
    }

    private void setHPImage(string playerName, int health)
    {
       for (int i = 0; i < texts.Length; i++)
       {
            if (texts[i].name == playerName)
            {

                Transform tmp_h1 = texts[i].transform.Find("heart1");
                Transform tmp_h2 = texts[i].transform.Find("heart2");
                Transform tmp_h3 = texts[i].transform.Find("heart3");

                if (tmp_h1 != null)
                {
                    Image img1 = tmp_h1.GetComponent<Image>();
                    img1.sprite = (health >= 1) ? heart_sprite : heart_broken;
                }
                if (tmp_h2 != null)
                {
                    Image img2 = tmp_h2.GetComponent<Image>();
                    img2.sprite = (health >= 2) ? heart_sprite : heart_broken;
                }
                if (tmp_h3 != null)
                {
                    Image img3 = tmp_h3.GetComponent<Image>();
                    img3.sprite = (health >= 3) ? heart_sprite : heart_broken;
                }
                break;
            }
        }
    }

    public void applyTaskToPlr(string playerName, PlayerTask task)
    {
        int playerIndex;
        string playerStr = playerName.Replace("Player", "");
        bool success = int.TryParse(playerStr, out playerIndex);

        toggleActive(playerName, "PlayerStatus", true);
        updateText(playerName, "PlayerStatus", "- " + task.description);

        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].transform.parent.name == playerName)
            {
                Image image = images[i].GetComponent<Image>();
                switch (task.type)
                {
                    case TaskType.MakeCoffee:
                        image.sprite = coffee_sprite;
                        break;
                    case TaskType.WriteEmail:
                        image.sprite = email_sprite;    
                        break;
                    case TaskType.BringPaper:
                        image.sprite = paper_sprite;
                        break;
                    case TaskType.AnswerPhone:
                        image.sprite = phone_sprite;
                        break;
                    default:
                        Console.WriteLine("Unknown task index.");
                        image.sprite = null;
                        break;
                }

                if (image.sprite == null) image.gameObject.SetActive(false); else image.gameObject.SetActive(true);
            }
        }

    }

    public void completeTask(string playerName, PlayerTask task)
    {
        int playerIndex;
        string playerStr = playerName.Replace("Player", "");
        bool success = int.TryParse(playerStr, out playerIndex);

        toggleActive(playerName, "TaskTimer", false);

        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].transform.parent.name == playerName)
            {
                Image image = images[i].GetComponent<Image>();
                image.sprite = check_sprite;

                if (image.sprite == null) image.gameObject.SetActive(false); else image.gameObject.SetActive(true);
            }
        }

    }

    public void announceWin(string result)
    {
        Time.timeScale = 0;
        Debug.Log(result);
        winnerLabel.text = result;
        panel.SetActive(true);
        pauseMenu.AnnouncePause.Invoke(true);
        pauseMenu.onDisable.Invoke();
    }

    void updateTimer(int timer)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(timer);

        timerLabel.text = timeSpan.ToString(@"m\:ss");

        if (timer <= 10)
        {
            coroutine ??= StartCoroutine(HighlightRed());
        } else
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;

                timerLabel.color = Color.white;
            }
        }
    }

    void updateTaskTimer(string playerId, int timer)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(timer);

        toggleActive(playerId, "TaskTimer", true);
        updateText(playerId, "TaskTimer", timeSpan.ToString(@"m\:ss"));

        if (timer <= 10)
        {
            if (!plrCoroutines.ContainsKey(playerId)) plrCoroutines[playerId] = StartCoroutine(HighlightRed());
        }
        else
        {
            if (plrCoroutines.ContainsKey(playerId))
            {
                if (plrCoroutines[playerId] != null)
                {
                    StopCoroutine(plrCoroutines[playerId]);
                }

                plrCoroutines[playerId] = null;

                updateColorText(playerId, "TaskTimer", Color.white);
            }
        }
    }

    IEnumerator HighlightRed()
    {
        if (timerLabel)
        {
            while (true)
            {
                timerLabel.color = Color.red;
                yield return new WaitForSeconds(1);
                timerLabel.color = Color.white;
                yield return new WaitForSeconds(1);
            }
        }

    }

    void Start()
    {

        fireEvent.AddListener((active, text) =>
        {
            if (ContainsAny(text, xboxKeys))
            {
                text = "x" + text.ToLower()[0];
            } else if (ContainsAny(text, psKeys))
            {

                if (text == "Circle")
                {
                    text = "po";
                } else if (text == "Cross")
                {
                    text = "px";
                } else
                {
                    text = "p" + text.ToLower()[0];
                }
            }

                uiAnchor.setKey.Invoke(active, text);
        });

        points.updateHealth.AddListener(setHPImage);
        points.updatePoints.AddListener(updatePoints);
        points.announceGameEnd.AddListener(announceWin);

        //if (tasksManager != null)
        //{
        tasksManager.publishTimer.AddListener(updateTimer);
        tasksManager.publishTaskTimer.AddListener(updateTaskTimer);
        tasksManager.onTaskAssigned.AddListener(applyTaskToPlr);
        tasksManager.onTaskCompleted.AddListener(completeTask);
        tasksManager.onTaskFailed.AddListener(disableTimer);
        //}
    }

    void disableTimer(string playerId, PlayerTask task)
    {
        toggleActive(playerId, "TaskTimer", false);
    }

    public void OnPlayerJoined(PlayerInput plr)
    {
        int playerCount = inputManager.playerCount;

        toggleActive("Player" + playerCount, "PlayerStatus", false);
        updateText("Player" + playerCount, "PlayerName", "Player " + playerCount);

        toggleActive("Player" + playerCount, "TaskTimer", false);

        toggleActive("Player" + playerCount, "PlayerName", true);
        toggleActive("Player" + playerCount, "HP", true);

        toggleActive("Player" + playerCount, "heart1", true);
        toggleActive("Player" + playerCount, "heart2", true);
        toggleActive("Player" + playerCount, "heart3", true);

        updateText("Player" + playerCount, "Points", "0 pts");
        toggleActive("Player" + playerCount, "Points", true);
    }


}
