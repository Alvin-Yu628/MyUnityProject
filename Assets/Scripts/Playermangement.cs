using UnityEngine;
using UnityEngine.InputSystem;

public class Playermangement : MonoBehaviour
{
    public Transform[] Spawnpoints;
    private int playercount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPlayerJoined(PlayerInput player)
    {
        player.transform.position = Spawnpoints[playercount].transform.position;
        if (playercount == 0 )
        {
            player.GetComponent<Movement>();
        }
        playercount++;
    }
}
