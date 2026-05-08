using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TasksManager : MonoBehaviour
{

    [SerializeField]
    private Tasks tasks;
    private Dictionary<string, PlayerTask> currentTask = new Dictionary<string, PlayerTask>();
    private string gameStatus = "notready";

    private int totalRounds = 0;
    private int startcooldown = 10;
    private int waitTime = 20;


    public UnityEvent<string> finishPunishPlayer = new UnityEvent<string>();
    public UnityEvent readyPlayers = new UnityEvent();
    public UnityEvent<string, PlayerTask> onTaskAssigned;
    public UnityEvent<string, PlayerTask> onTaskCompleted;
    public UnityEvent<string, PlayerTask> onTaskFailed;

    public UnityEvent<string, int> handleStep = new UnityEvent<string, int>();
    public UnityEvent<string, bool> handleToggleUI = new UnityEvent<string, bool>();

    public UnityEvent<string, PlayerTask, int> onChangeStep = new UnityEvent<string, PlayerTask, int>();
    public UnityEvent<string, bool> toggleUI = new UnityEvent<string, bool>();

    public UnityEvent<int> publishTimer = new UnityEvent<int>();
    public UnityEvent<string, int> publishTaskTimer = new UnityEvent<string, int>();

    public UnityEvent<string> playerCompleted;
    public UnityEvent<string> playerFailed;

    [SerializeField]
    private PointS points;
    [SerializeField]
    private Playermangement plrManagement;
    [SerializeField]
    private PauseMenu pauseMenu;
    [SerializeField]
    private PlayerInputManager playerInputManager;
    private Coroutine mainLoopC;

    private bool isBusy = false;
    private bool allowDuplicateTasks = false;
    private bool isPaused = false;
    private int currentPlayers = 0;

    // Game Types:
    // 1: Timer enabled for each task
    // 2: Do as much tasks as possible before the timer runs out (5 minutes)

    private int gameType = 1;
    private int timer = 180;
    private GameObject findTutorial;

    [Header("Lighting")]
    [SerializeField]
    private GameObject lighting;
    [SerializeField]
    private ParticleSystem particles;
    private Thread thread;

    public GameObject sounds;

    public HashSet<PlayerTask> taskBeingCompleted = new HashSet<PlayerTask>();
    Dictionary<string, Coroutine> playerCRtimer = new Dictionary<string, Coroutine>();


    //Unity Default Event Functions

    void Awake()
    {
        if (tasks == null) tasks = GetComponent<Tasks>();
        if (points == null) points = GetComponent<PointS>();
        if (sounds == null) sounds = GameObject.Find("sounds");

        if (onTaskAssigned == null) onTaskAssigned = new UnityEvent<string, PlayerTask>();
        if (onTaskCompleted == null) onTaskCompleted = new UnityEvent<string, PlayerTask>();
        if (onTaskFailed == null) onTaskFailed = new UnityEvent<string, PlayerTask>();

        if (publishTimer == null) publishTimer = new UnityEvent<int>();

        findTutorial = GameObject.Find("TutorialMode");

      if (!findTutorial)
        {
            if (!lighting) lighting = GameObject.Find("Lighting");
            if (lighting) particles = lighting.GetComponent<ParticleSystem>();
        }

        if (pauseMenu == null) pauseMenu = GetComponent<PauseMenu>();
        pauseMenu.AnnouncePause.AddListener((paused) =>
        {
            isPaused = paused;
        });

        readyPlayers.AddListener(() =>
        {
            gameStatus = "ready";
        });

        handleStep.AddListener((playerId, step) =>
        {
            if (currentTask.ContainsKey(playerId))
            {
                onChangeStep.Invoke(playerId, (currentTask.ContainsKey(playerId) ? currentTask[playerId] : null), step);
            }
        });

        handleToggleUI.AddListener((name, enable) =>
        {
            toggleUI.Invoke(name, enable);
        });

        finishPunishPlayer.AddListener((playerName) =>
        {
            SpawnNewTask(playerName);
        });
    }

    // Enumerators
    IEnumerator StartTimer()
    {
        for (int i = startcooldown; i > 0; i--)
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

    IEnumerator TimerLoop(int waitTime)
    {
        for (int i = waitTime; i > 0; i--)
        {
            yield return new WaitUntil(() => !isPaused);
            Debug.Log("Game ends in: " + i + " seconds");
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

        points.announceWinner();
    }

    IEnumerator TaskTimeout(string playerId, PlayerTask task)
    {
        int remaining = task.timeToComplete;

        for (int i = remaining;  i > 0; i--)
        {
            publishTaskTimer.Invoke(playerId, (int)i);
            Debug.Log(playerId + " got " + (int)i + " until the task ends.");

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

        if (currentTask.ContainsKey(playerId))
        {
            var cTask = currentTask[playerId];

            if (!cTask.isCompleted && ReferenceEquals(cTask, task))
            {
                playerFailed.Invoke(playerId);
                Debug.Log(playerId + " has not completed the task: " + task.description);
            }
        }

        playerCRtimer.Remove(playerId);
    }

    void StartTask()
    {
        if (findTutorial != null)
        {
            Debug.Log("Tutorial Mode Detected");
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

                PlayerTask selectedTask = tasks.GetSpecificTask(TaskType.WriteEmail);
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

                Coroutine newCoroutine = StartCoroutine(TaskTimeout("Player" + i, selectedTask));
                playerCRtimer["Player" + i] = newCoroutine;
            }
        } else
        {
  
            for (int i = 1; i <= playerInputManager.playerCount; i++)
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

                PlayerTask selectedTask;
                do
                {
                    selectedTask = tasks.GetRandomTask();
                } while (taskBeingCompleted.Contains(selectedTask)); // find a random task while the task is not shown available

                selectedTask.isCompleted = false;
                selectedTask.taskSetAt = Time.time;
                taskBeingCompleted.Add(selectedTask);

                currentTask["Player" + i] = selectedTask;
                
                onTaskAssigned.Invoke("Player" + i, selectedTask);
                Debug.Log("Player" + i + " is assigned to do " + selectedTask.description);

                Coroutine newCoroutine = StartCoroutine(TaskTimeout("Player"+i, selectedTask));
                playerCRtimer["Player" + i] = newCoroutine;
            }
        }

            totalRounds += 1;
    }

    void StartTask2()
    {
        for (int i = 1; i <= currentPlayers; i++)
        {
            PlayerTask selectedTask;
            do
            {
                selectedTask = tasks.GetRandomTask();
            } while (taskBeingCompleted.Contains(selectedTask));

            selectedTask.isCompleted = false;
            selectedTask.taskSetAt = Time.time;
            taskBeingCompleted.Add(selectedTask);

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
        }
    }

    IEnumerator MainLoop()
    {
        if (gameType == 1) // current game type
        {
            yield return new WaitUntil(() => currentPlayers > 0);

            if (findTutorial != null)
            {
                if (gameStatus == "notready") yield return new WaitUntil(() => gameStatus == "ready");
            }

            while (true)
            {
                if (totalRounds <= 0) yield return StartCoroutine(StartTimer()); else yield return StartCoroutine(TimerLoop(timer));

                StartTask();
                yield return null;
            }
        }
        else if (gameType == 2)
        {
            yield return new WaitUntil(() => currentPlayers > 0);

            yield return StartCoroutine(StartTimer());

            //Testing phase
            StartTask2();
            isBusy = true;
            yield return StartCoroutine(TimerLoop(timer));
            isBusy = false;

            //for (int x = 1; x <= currentPlayers; x++)
            //{
            //    var playerId = "Player" + x;

            //    if (currentTask.ContainsKey(playerId))
            //    {
            //        var cTask = currentTask[playerId];

            //        if (cTask && !cTask.isCompleted)
            //        {
            //            onTaskFailed.Invoke(playerId, cTask);
            //            currentTask.Remove(playerId);
            //            Debug.Log(playerId + " has not completed the task: " + cTask.description);
            //        }
            //    }
            //}
        }
    }

    //Event Functions
    void onPlrJoin(PlayerInput plr)
    {
        currentPlayers++;
        Debug.Log(plr.name + " has joined");
        Debug.Log("PlayerCount:" + currentPlayers);

        if (currentPlayers >= 1 && isBusy)
        {
            StartTask2();
        }
    }

    IEnumerator EmitLighting()
    {
        sounds.transform.Find("lightning").GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(2.0f);
        foreach (Transform t in lighting.transform)
        {
            GameObject lightingObject = t.gameObject;
            ParticleSystem particles = t.GetComponent<ParticleSystem>();

            if (particles != null)
            {
                particles.Emit(10);
            }
        }
    }

    private PlayerTask GetRandomTask()
    {
        const int maxAttempts = 100; // code can't seem to find an unique task, so this is just a failsafe to prevent infinite loops
        for (int i = 0; i < maxAttempts; i++)
        {
            PlayerTask selectedTask = tasks.GetRandomTask();
            if (!taskBeingCompleted.Contains(selectedTask))
            {
                return selectedTask;
            }
        }

        return null; // function can't find a task after 100 tries so it returns null instead
    }

    void SpawnNewTask(string playerId)
    {

        if (currentTask.TryGetValue(playerId, out PlayerTask oldTask))
        {
            if (oldTask.isCompleted)
            {
                onTaskCompleted.Invoke(playerId, oldTask);
            }

            taskBeingCompleted.Remove(oldTask);
            currentTask.Remove(playerId);
        }

        PlayerTask selectedTask = GetRandomTask();

        if (selectedTask == null)
        {
            Debug.LogWarning("No available tasks to assign to " + playerId);
            return;
        }

        selectedTask.isCompleted = false;
        selectedTask.taskSetAt = Time.time;
        taskBeingCompleted.Add(selectedTask);
        currentTask[playerId] = selectedTask;

        onTaskAssigned.Invoke(playerId, selectedTask);
        Debug.Log(playerId + " is assigned to do " + selectedTask.description);


        if (playerCRtimer.ContainsKey(playerId))
        {
            StopCoroutine(playerCRtimer[playerId]);
        }

        Coroutine newCoroutine = StartCoroutine(TaskTimeout(playerId, selectedTask));
        playerCRtimer[playerId] = newCoroutine;

        Debug.Log("Started timer");

    }

    void Start()
    {
        gameStatus = "notready";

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
                currentTask[playerId].isCompleted = true;
                taskBeingCompleted.Remove(currentTask[playerId]);
            }

            SpawnNewTask(playerId);
        });

        playerFailed.AddListener((playerId) =>
        {
            StartCoroutine(EmitLighting());

            if (currentTask.ContainsKey(playerId))
            {
                taskBeingCompleted.Remove(currentTask[playerId]);
                onTaskFailed.Invoke(playerId, currentTask[playerId]);
            }
        });

        //playerInputManager.JoinPlayer(0, -1, null);

        mainLoopC = StartCoroutine(MainLoop());
    }
}
