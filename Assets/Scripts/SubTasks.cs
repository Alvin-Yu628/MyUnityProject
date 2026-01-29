using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SubTasks : MonoBehaviour
{
    // tasks
    private bool coffee_task = false;
    private bool print_task = false;
    // items
    private bool mug = false;
    private bool mug_task = false;
    private bool holding = false;
    // gameobject for tasks
    public GameObject coffee;
    public GameObject Empty_coffee;
    public GameObject paper;
    public GameObject coffeemachine;
    public GameObject printmachine;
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
    private TasksManager tasksManager;
    private PlayerTask[] currentTask;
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
        coffeemachine = GameObject.Find("Coffee Machine");
        printmachine = GameObject.Find("Printer");
        paper = transform.Find("Paper").gameObject;
        playerInput = GetComponent<PlayerInput>();

        if (tasksManager == null) tasksManager = FindFirstObjectByType<TasksManager>();
    }

    void Start()
    {
        tasksManager.onTaskAssigned.AddListener((playerId, task) =>
        {
            currentTasks[playerId] = task;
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

    private bool? checksumPlayer(string playerName, int taskType)
    {
        var task = currentTasks.ContainsKey(playerName);
        if (task)
        { 
            return currentTasks[playerName].type == taskType;
        }

        return null;
    }

    public void OnInteract()
    {
        if (coffeemachine == null)
        {
            coffeemachine = GameObject.Find("Coffee Machine");
        }
        if (mug && holding == false)
        {
            clone = Instantiate(Empty_coffee, P_mug.position,P_mug.rotation, player);
            holding = true;
            mug_task = true;
        }

        if (coffee_task && coffeemachine.activeSelf && !printingdone && mug_task)
        {
            Debug.Log(clone);
            Debug.Log("value true");
            coffeemachine.SetActive(false);
            Destroy(clone);
            clone = Instantiate(coffee, P_mug.position, P_mug.rotation, player);
            coffee_task =false;
            coffeemade=true;
        }
        if (print_task && printmachine.activeSelf && !coffeemade)
        {
            Debug.Log("value true");
            printmachine.SetActive(false);
            paper.SetActive(true);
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

        if (other.gameObject.CompareTag("Boss") && coffeemade)
        {
            coffeemade = false;
            coffeetaskdone = true;
            Destroy(clone);
            holding = false;
            coffeemachine.SetActive(true);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, 1) == true)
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
            paper.SetActive(false);
            printmachine.SetActive(true);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, 3) == true)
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
    }
}
