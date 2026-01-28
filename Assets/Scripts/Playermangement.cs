using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Playermangement : MonoBehaviour
{
    public Transform[] Spawnpoints;
    private int playercount;
    public Transform[] playerChars;

    public UnityEvent<PlayerInput> onPlayerJoin;
    public UnityEvent onPlayerLeave;

    void OnPlayerJoined(PlayerInput player)
    {
        player.transform.position = Spawnpoints[playercount].transform.position;
        player.gameObject.name = "Player" + (playercount+1);
        playerChars.Append(player.transform);
        onPlayerJoin.Invoke(player);
        if (playercount == 0)
        {
            player.GetComponent<Movement>();
        }
        playercount++;
    }

    void OnPlayerLeave(PlayerInput player)
    {
        onPlayerLeave.Invoke();
        playercount--;
    }
}
