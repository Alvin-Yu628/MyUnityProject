using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System.Collections.Generic;

public class Playermangement : MonoBehaviour
{

    public UnityEvent togglePause;

    public Transform[] Spawnpoints;
    private int playercount;
    public Transform[] playerChars;
    public Dictionary<string, string> inputDevices = new Dictionary<string, string>();

    public UnityEvent<PlayerInput> playerJoin;
    public UnityEvent onPlayerLeave;

    void Start()
    {
        if (togglePause == null) togglePause = new UnityEvent();
        if (playerJoin == null) playerJoin = new UnityEvent<PlayerInput>();

        playerJoin.AddListener(PauseRequest);
    }

    public void OnPlayerJoined(PlayerInput player)
    {
        var playerName = "Player" + (playercount + 1);
        var device = player.devices[0];
        string decidedDevice = "";

        player.transform.position = Spawnpoints[playercount].transform.position;
        player.gameObject.name = playerName;

        decidedDevice = device.name;

        Debug.Log(device.displayName);

        if (device.name == "Mouse")
        {
            decidedDevice = "Keyboard";
        }

        inputDevices[playerName] = decidedDevice;
        
        playerChars.Append(player.transform);

        playerJoin.Invoke(player);
        //if (playercount == 0)
        //{
        //    player.GetComponent<Movement>();
        //}
        playercount++;
    }

    public void OnPlayerLeave(PlayerInput player)
    {
        onPlayerLeave.Invoke();
        playercount--;
    }

    public void PauseRequest(PlayerInput player)
    {
        var move = player.GetComponent<Movement>();
        move.SetPlayerIndex(playercount + 1);
        move.onTogglePse.AddListener(() =>
        {
            togglePause.Invoke();
        });
    }
}
