using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.InputSystem.LowLevel;

public class Playermangement : MonoBehaviour
{

    public UnityEvent togglePause;
    public UnityEvent<string, GamepadButton> inputPressed;

    public Transform[] Spawnpoints;
    private int playercount;
    public Transform[] playerChars;

    public UnityEvent<PlayerInput> playerJoin;
    public UnityEvent onPlayerLeave;

    [SerializeField] private GameObject pauseMenuUI;

    void Start()
    {
        if (togglePause == null) togglePause = new UnityEvent();
        if (playerJoin == null) playerJoin = new UnityEvent<PlayerInput>();
        if (inputPressed == null) inputPressed = new UnityEvent<string, GamepadButton>();

        playerJoin.AddListener(PauseRequest);
    }

    void OnPlayerJoined(PlayerInput player)
    {
        player.transform.position = Spawnpoints[playercount].transform.position;
        player.gameObject.name = "Player" + (playercount+1);
        
        playerChars.Append(player.transform);

        playerJoin.Invoke(player);
        //if (playercount == 0)
        //{
        //    player.GetComponent<Movement>();
        //}
        playercount++;
    }

    void OnPlayerLeave(PlayerInput player)
    {
        onPlayerLeave.Invoke();
        playercount--;
    }

    public void PauseRequest(PlayerInput player)
    {
        var move = player.GetComponent<Movement>();
        Debug.Log(move);
        move.SetPlayerIndex(playercount + 1);
        move.onTogglePse.AddListener(() =>
        {
            togglePause.Invoke();
        });

        move.onkeyPressed.AddListener((playerName, keyPressed) =>
        {
            inputPressed.Invoke(playerName, keyPressed);
        });
    }
}
