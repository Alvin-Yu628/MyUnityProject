using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Events;
using System.Linq;
using Unity.VisualScripting;

public class SubTasks : MonoBehaviour
{
    //events
    public UnityEvent<GamepadButton[]> publishBTPattern;

    //tasks
    private bool coffee_task = false;
    private bool print_task = false;
    // items
    private bool mug = false;
    private bool Computer_On = false;
    private bool print_Key = false;
    private bool mug_task = false;
    private bool B_paper = false;
    private bool paper_task = false;    
    private bool holding = false;
    private bool computer_task = false;
    // gameobject for tasks
    public GameObject coffee;
    public GameObject Empty_coffee;
    public GameObject paper;
    public GameObject Computer;
    public GameObject coffeemachine;
    public GameObject printmachine;
    public GameObject blank_paper;
    public GameObject clone;
    // When task is achieved
    private bool coffeemade = false;
    private bool printingdone = false;
    public bool coffeetaskdone = false;
    public bool printingtaskdone = false;

    private PlayerInput playerInput;
    // Player Transform
    public Transform player;
    public Transform P_mug;

    [SerializeField]
    private PatternWorker patternWorker;
    [SerializeField]
    private Playermangement plrManagement;
    [SerializeField]
    private TasksManager tasksManager;
    private PlayerTask[] currentTask;

    private GamepadButton[] expectedInput = {};
    private GamepadButton[] plrEnteredPT = {};
    Dictionary<string, PlayerTask> currentTasks = new Dictionary<string, PlayerTask>();
    /*
     * enum TaskType
    {
        MakeCoffee = 1,
        DoTasks = 2,
        BringPaper = 3
    }
     */

    Controls controls;

    void Awake()
    {
        if (publishBTPattern == null) publishBTPattern = new UnityEvent<GamepadButton[]>();

        coffeemachine = GameObject.Find("Coffee Machine");
        printmachine = GameObject.Find("Printer");
        Computer = GameObject.Find("Computer");
        playerInput = GetComponent<PlayerInput>();

        if (tasksManager == null) tasksManager = GameObject.Find("GameManager").GetComponent<TasksManager>();
        if (plrManagement == null) plrManagement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        if (patternWorker == null) patternWorker = GameObject.Find("GameManager").GetComponent<PatternWorker>();
    }

    void Start()
    {
        tasksManager.onTaskAssigned.AddListener((playerId, task) =>
        {
            currentTasks[playerId] = task;
        });

        publishBTPattern.AddListener((buttonPatterns) =>
        {
            expectedInput = buttonPatterns;
        });

        plrManagement.inputPressed.AddListener((playerName, inputControl) =>
        {
            if (gameObject.name == playerName)
            {
                if (currentTasks.ContainsKey(playerName)) {
                    if (currentTasks[playerName].type == TaskType.WriteEmail)
                    {
                        if (expectedInput.Length != 0)
                        {
                            if (expectedInput[plrEnteredPT.Length] == inputControl)
                            {
                                plrEnteredPT.Append(inputControl);
                            }
                        }
                        else Debug.Log("array is empty");
                    }
                }
            }
        });
    }

    void OnEnable()
    {
        if (controls == null)
        {
            controls = new Controls();
            controls.Enable();
        }
    }

    void OnDisable()
    {
        controls.Disable();
    }

    private bool? checksumPlayer(string playerName, TaskType taskType)
    {
        var task = currentTasks.ContainsKey(playerName);
        if (task)
        { 
            return currentTasks[playerName].type == taskType;
        }

        return null;
    }
    
    private bool? logicEnable()
    {
        foreach (var task in currentTasks.Values)
        {
            if (task.type == TaskType.WriteEmail)
            {
                computer_task = true;
            }
        }

        return computer_task;
    }

    IEnumerator focusInput()
    {
        var patterns = patternWorker.generateKeyPatterns(10);
        foreach(var button in patterns)
        {
            Debug.Log(button.DisplayName());
        }
        publishBTPattern.Invoke(patterns);
        yield return new WaitUntil(() => expectedInput.Length == plrEnteredPT.Length);
        Debug.Log("completed");
        expectedInput = System.Array.Empty<GamepadButton>();
        plrEnteredPT = System.Array.Empty<GamepadButton>();

    }

    //public void PatternMatching()

    public void OnInteract()
    {
        logicEnable();

        if (coffeemachine == null)
        {
            coffeemachine = GameObject.Find("Coffee Machine");
        }
        if (mug && holding == false && B_paper == false)
        {
            clone = Instantiate(Empty_coffee, P_mug.position,P_mug.rotation, player);
            clone.transform.Rotate(-90,0,0);
            holding = true;
            mug_task = true;
        }
        if (B_paper && print_Key && holding == false && mug == false)
        {
            clone = Instantiate(blank_paper, P_mug.position, P_mug.rotation, player);
            holding = true;
            paper_task = true;
        }
        if (Computer_On) //check print task
        {
            if (computer_task) //first check if it is going to be computer task
            {
                //pattern matching here
                StartCoroutine(focusInput());
                return;
            }
            print_Key = true;
            Computer_On = false;
            Computer.SetActive(false);
        }

        if (coffee_task && coffeemachine.activeSelf && !printingdone && mug_task)
        {
            Debug.Log(clone);
            Debug.Log("value true");
            coffeemachine.SetActive(false);
            Destroy(clone);
            clone = Instantiate(coffee, P_mug.position, P_mug.rotation, player);
            clone.transform.Rotate(-90, 0, 0);
            coffee_task = false;
            coffeemade = true;
        }
        if (print_task && print_Key && printmachine.activeSelf && !coffeemade && paper_task)
        {
            Debug.Log("value true");
            printmachine.SetActive(false);
            Destroy(clone);
            clone = Instantiate(paper, P_mug.position, P_mug.rotation, player);
            print_task = false;
            printingdone=true;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coffee"))
        {
            coffee_task = true;
        }
        if (other.gameObject.CompareTag("Printer"))
        {
            print_task = true;
        }
        if (other.gameObject.CompareTag("Coffee Empty"))
        {
            mug = true;
        }
        if (other.gameObject.CompareTag("Paper"))
        {
            B_paper = true;
        }
        if (other.gameObject.CompareTag("Computer"))
        {
            Computer_On = true;
        }

        if (other.gameObject.CompareTag("Boss") && coffeemade)
        {
            coffeemade = false;
            coffeetaskdone = true;
            Destroy(clone);
            holding = false;
            coffeemachine.SetActive(true);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, TaskType.MakeCoffee) == true)
            {
                tasksManager.playerCompleted.Invoke(playerName);
            } else
            {
                tasksManager.playerFailed.Invoke(playerName);
            }
        }
        if (other.gameObject.CompareTag("Boss") && printingdone)
        {
            printingdone = false;
            printingtaskdone = true;
            Destroy(clone);
            holding = false;
            printmachine.SetActive(true);
            Computer.SetActive(true);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, TaskType.BringPaper) == true)
            {
                tasksManager.playerCompleted.Invoke(playerName);
            } else
            {
                tasksManager.playerFailed.Invoke(playerName);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        coffee_task = false;
        print_task = false;
        mug = false;
        B_paper = false;
        Computer_On = false;
    }
}
