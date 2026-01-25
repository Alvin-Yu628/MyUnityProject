using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIHandler : MonoBehaviour
{
    [SerializeField]
    private PointS points;

    [SerializeField]
    private GameObject[] texts;

    [SerializeField]
    private PlayerInputManager inputManager;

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

    public void updatePoints(string playerName, int pointAmount)
    {
        updateText(playerName, "Points", $"{pointAmount} pts");
        toggleActive("Player" + inputManager.playerCount, "Points", true);
    }

    private void Start()
    {
        points.updatePoints.AddListener(updatePoints);

        PlayerInputManager.instance.JoinPlayer(0, -1, null);
    }
    void OnPlayerJoined (PlayerInput plr)
    {
        Debug.Log("player joined");
        Debug.Log(inputManager.playerCount);
        int playerCount = inputManager.playerCount;

        toggleActive("Player" + playerCount, "PlayerStatus", false);
        updateText("Player" + playerCount, "PlayerName", "Player " + playerCount);

        toggleActive("Player" + playerCount, "PlayerName", true);
        toggleActive("Player" + playerCount, "HP", true);

        toggleActive("Player" + playerCount, "heart1", true);
        toggleActive("Player" + playerCount, "heart2", true);
        toggleActive("Player" + playerCount, "heart3", true);

        updateText("Player" + playerCount, "Points", "0 pts");
        toggleActive("Player" + playerCount, "Points", true);
    }


}
