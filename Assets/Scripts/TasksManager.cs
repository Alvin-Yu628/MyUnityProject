using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TasksManager : MonoBehaviour
{

    [SerializeField]
    private Tasks tasks;
    private Dictionary<string, PlayerTask> currentTask = new Dictionary<string, PlayerTask>();
    private int waitTime = 10;

    public UnityEvent<string, PlayerTask> onTaskAssigned;
    public UnityEvent<string, PlayerTask> onTaskCompleted;
    public UnityEvent<string, PlayerTask> onTaskFailed;

    public UnityEvent<int> publishTimer;

    public UnityEvent<string> playerCompleted;
    public UnityEvent<string> playerFailed;

    //private Task? _loopTask = null;
    private CancellationTokenSource _tokenSource;

    [SerializeField]
    private Playermangement plrManagement;
    [SerializeField]
    private PauseMenu pauseMenu;
    private Coroutine mainLoopC;

    private bool isPaused = false;
    private int currentPlayers = 0;

    void OnEnable()
    {
        _tokenSource = new CancellationTokenSource();
    }

    void Awake()
    {
        if (tasks == null) tasks = GetComponent<Tasks>();
        if (onTaskAssigned == null) onTaskAssigned = new UnityEvent<string, PlayerTask>();
        if (onTaskCompleted == null) onTaskCompleted = new UnityEvent<string, PlayerTask>();
        if (onTaskFailed == null) onTaskFailed = new UnityEvent<string, PlayerTask>();
        
        if (publishTimer == null) publishTimer = new UnityEvent<int>();

        if (pauseMenu == null) pauseMenu = GetComponent<PauseMenu>();
        pauseMenu.AnnouncePause.AddListener((paused) =>
        {
            isPaused = paused;
        });
    }

    void onPlrJoin(PlayerInput plr)
    {
        currentPlayers++;
        Debug.Log(plr.name);
        Debug.Log("PlayerCount:"+currentPlayers);
    }

    IEnumerator TimerLoop()
    {
        for (int i = waitTime; i > 0; i--)
        {
            yield return new WaitUntil(() => !isPaused);
            Debug.Log("Next task assignment in: " + i + " seconds");
            publishTimer.Invoke(i);

            float elapsed = 0f;
            while (elapsed < 1f)
            {
                if (!isPaused)
                {
                    elapsed += Time.deltaTime;
                }

                yield return null;
            }
        }
    }

    IEnumerator TaskTimeout(string playerId, PlayerTask task)
    {
        float remaining = task.timeToComplete;

        while (remaining > 0f)
        {
            if (!isPaused)
            {
                remaining -= Time.deltaTime;
            }

            yield return null;
        }

        if (currentTask.ContainsKey(playerId))
        {
            var cTask = currentTask[playerId];
            
            if (!cTask.isCompleted && ReferenceEquals(cTask, task))
            {
                onTaskFailed.Invoke(playerId, task);
                currentTask.Remove(playerId);
                Debug.Log(playerId + " has not completed the task: " + task.description);
            }
        }
    }

    IEnumerator MainLoop()
    {
        while (true)
        {

            yield return StartCoroutine(TimerLoop());

            for (int i = 1; i <= currentPlayers; i++)
            {
                //if (currentTask.ContainsKey("Player" + i))
                //{
                //    var now = Time.time;
                //    var current = currentTask["Player" + i];
                //    if (now - current.taskSetAt > current.timeToComplete)
                //    {
                //        onTaskFailed.Invoke("Player" + i, currentTask["Player" + i]);
                //        currentTask.Remove("Player" + i);
                //    }
                //}

                PlayerTask selectedTask = tasks.GetRandomTask();
                selectedTask.isCompleted = false;
                selectedTask.taskSetAt = Time.time;

                if (currentTask.ContainsKey("Player" + i))
                {
                    currentTask["Player" + i] = selectedTask;
                }
                else
                {
                    currentTask.Add("Player" + i, selectedTask);
                }

                onTaskAssigned.Invoke("Player" + i, selectedTask);
                Debug.Log("Player" + i + " is assigned to do " + selectedTask.description);

                StartCoroutine(TaskTimeout("Player" + i,selectedTask));
            }

          

            //if (ct.IsCancellationRequested)
            //{
            //    return;
            //}
        }
    }

    void Start()
    {
        plrManagement.playerJoin.AddListener(onPlrJoin);

        //onTaskAssigned.AddListener(async (playerId, task) =>
        //{
        //    if (currentTask.ContainsKey(playerId))
        //    {
        //        var cTask = currentTask[playerId];
        //        await Task.Delay(cTask.timeToComplete * 1000);
        //        bool completed = cTask.isCompleted;

        //        if (!completed) onTaskFailed.Invoke(playerId, task);
        //        Debug.Log(completed ? playerId + " has completed the task: " + task.description : playerId + " has not completed the task: " + task.description);
        //    }
        //});

        playerCompleted.AddListener((playerId) =>
        {
            if (currentTask.ContainsKey(playerId))
            {
                var cTask = currentTask[playerId];
                currentTask[playerId].isCompleted = true;
                onTaskCompleted.Invoke(playerId, currentTask[playerId]);
                currentTask.Remove(playerId);
            }
        });

        playerFailed.AddListener((playerId) =>
        {
            if (currentTask.ContainsKey(playerId))
            {
                onTaskFailed.Invoke(playerId, currentTask[playerId]);
            }
        });

        PlayerInputManager.instance.JoinPlayer(0, -1, null);

       mainLoopC = StartCoroutine(MainLoop());

        //CancellationToken ct = _tokenSource.Token;
        //_loopTask = Task.Run(async () =>
        //{

        //    ct.ThrowIfCancellationRequested();


        //}, _tokenSource.Token);
    }

    //void OnDisable()
    //{
    //    try
    //    {
    //        _tokenSource.Cancel();
    //    }
    //    catch (System.Exception e)
    //    {
    //        Debug.Log("Exception on cancellation: " + e.Message);
    //    } finally
    //    {
    //        _tokenSource.Dispose();
    //        _tokenSource = null;
    //    }
    //}
}
