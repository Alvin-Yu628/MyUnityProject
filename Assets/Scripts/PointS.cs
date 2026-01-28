using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PointS : MonoBehaviour
{

    public UnityEvent<string, int> announceWinner;
    public UnityEvent<string, int> updatePoints;
    public UnityEvent<string, int> updateHealth;

    [Header("References")]
    [SerializeField]
    private TasksManager tasksManager;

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

        if (announceWinner == null)
        {
            announceWinner = new UnityEvent<string, int>();
        }

        if (updatePoints == null)
        {
            updatePoints = new UnityEvent<string, int>();
        }

        if (updateHealth == null)
        {
            updateHealth = new UnityEvent<string, int>();
        }
    }

    void Start()
    {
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
                Debug.Log(playerPoints.ContainsKey(playerId));
                if (playerPoints.ContainsKey(playerId))
                {
                    if (playerHealth.ContainsKey(playerId))
                    {
                        playerHealth[playerId] -= 1;
                    }
                    else
                    {
                        playerHealth[playerId] = 2;
                    }
                    updateHealth.Invoke(playerId, playerHealth[playerId]);
                    //else
                    //{
                    //    playerPoints[playerId] = 0;

                    //    var temp = playerPoints;
                    //    temp.Remove(playerId); //concluding the game by announcing winner

                    //    if (temp.Count == 1)
                    //    {
                    //        var first = temp.First();
                    //        announceWinner.Invoke(first.Key, first.Value);
                    //    }
                    //}
                }
                //else
                //{
                //    playerPoints[playerId] = -1;
                //    Debug.Log($"Player {playerId} has now {playerPoints[playerId]} points.");
                //}
            });
        }
    }
}
