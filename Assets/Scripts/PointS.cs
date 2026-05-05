using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PointS : MonoBehaviour
{

    public UnityEvent<string> announceGameEnd;
    public UnityEvent<string, int> updatePoints;
    public UnityEvent<string, int> updateHealth;

    [Header("References")]
    [SerializeField]
    private TasksManager tasksManager;
    [SerializeField]
    private Playermangement playermangement;
    private int currentPlayers = 0;

    Dictionary<string, int> playerPoints = new Dictionary<string, int>();
    Dictionary<string, int> playerHealth = new Dictionary<string, int>();

    SortedDictionary<int, string> getRank()
    {
        SortedDictionary<int, string> scoreBoard = new SortedDictionary<int, string>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
        foreach (var player in playerPoints)
        {
            scoreBoard.Add(player.Value, player.Key);
        }

        return scoreBoard;
    }

    void Awake()
    {

        if (tasksManager == null)
        {
            tasksManager = GetComponent<TasksManager>();
        }

        if (announceGameEnd == null)
        {
            announceGameEnd = new UnityEvent<string>();
        }

        if (updatePoints == null)
        {
            updatePoints = new UnityEvent<string, int>();
        }

        if (updateHealth == null)
        {
            updateHealth = new UnityEvent<string, int>();
        }

        if (playermangement == null)
        {
            playermangement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        }
    }

    public KeyValuePair<string, int>? getPlayerDataIndex(int index)
    {
        int i = 0;

        foreach (var plrData in playerPoints)
        {
            if (i == index)
            {
                return plrData;
            }

            i++;
        }

        return null;
    }

    public void announceWinner()
    {
        Debug.Log("Announced Winner");
        Debug.Log(playerPoints.Count);

        if (playerPoints.Count > 1) // if player count is bigger than one
        {
            var plr_one = getPlayerDataIndex(0); //gets player one's data
            var plr_two = getPlayerDataIndex(1); // gets player two's data

            Debug.Log(plr_one.HasValue + ", " + plr_two.HasValue);
            if (plr_one.HasValue && plr_two.HasValue)
            {
                if (plr_one.Value.Value == plr_two.Value.Value)
                {
                    announceGameEnd.Invoke($"No clear winner! Tied at {plr_one.Value.Value} points!");
                } else
                {
                    for (int i = 1; i <= playerPoints.Count; i++)
                    {
                        var playerId = "Player" + i;
                        Debug.Log(playerId);
                        var temp = playerPoints;
                        if (temp.ContainsKey(playerId))
                        {
                            if (temp[playerId] <= 0)
                            {
                                temp.Remove(playerId); //concluding the game by announcing winner
                            }
                        }

                        if (temp.Count == 1)
                        {
                            var first = temp.First();
                            announceGameEnd.Invoke(first.Key + " has won with " + first.Value + " points!");
                        }
                    }
                }
            }
        } else
        {
            var first = playerPoints.First();
            if (first.Value <= 0)
            {
                announceGameEnd.Invoke("No one won.");
            } else
            {
                announceGameEnd.Invoke(first.Key + " has won with " + first.Value + " points!");
            }
        }

    }

    void Start()
    {
        if (playermangement.playerJoin != null)
        {
            playermangement.playerJoin.AddListener((PlayerInput plr) =>
            {
                currentPlayers++;
                playerPoints["Player"+currentPlayers] = 0;
                Debug.Log(plr.name);
                Debug.Log("PlayerCount:" + currentPlayers);
            });
        }

        if (tasksManager.onTaskCompleted != null)
        {
            tasksManager.onTaskCompleted.AddListener((playerId, task) =>
            {
                Debug.Log(playerPoints.ContainsKey(playerId));
                if (playerPoints.ContainsKey(playerId))
                {
                    playerPoints[playerId] += 1;
                    Debug.Log($"{playerId} has now {playerPoints[playerId]} points.");
                }
                else
                {
                    playerPoints[playerId] = 1;
                }

                updatePoints.Invoke(playerId, playerPoints[playerId]);
            });
        }

        if (tasksManager.onTaskFailed != null)
        {
            tasksManager.onTaskFailed.AddListener((playerId, task) =>
            {

                if (playerHealth.ContainsKey(playerId))
                {
                    playerHealth[playerId] -= 1;

                    if (playerHealth[playerId] <= 0)
                    {
                        announceWinner();
                    }
                }
                else
                {
                    playerHealth[playerId] = 2;
                }
                updateHealth.Invoke(playerId, playerHealth[playerId]);
            });
        }

        if (updateHealth != null)
        {
            updateHealth.AddListener((playerId, plrHealth) =>
            {
                if (plrHealth <= 0)
                {
                    announceWinner();
                }
            });
        }
    }
}
