using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;

public class SubTasks : MonoBehaviour
{
    // tasks
    private bool coffee_task = false;
    private bool print_task = false;
    // gameobject for tasks
    public GameObject coffee;
    public GameObject paper;
    public GameObject coffeemachine;
    public GameObject printmachine;
    // When task is achieved
    private bool coffeemade = false;
    private bool printingdone = false;
    public bool coffeetaskdone = false;
    public bool printingtaskdone = false;
    private PlayerInput playerInput;

    [SerializeField]
    private TasksManager tasksManager;
    private PlayerTask currentTask;

    /*
     * enum TaskType
    {
        MakeCoffee = 1,
        DoTasks = 2,
        BringPaper = 3
    }
     */

    Controls controls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        coffeemachine = GameObject.Find("Coffee Machine");
        printmachine = GameObject.Find("Printer");
        paper = transform.Find("Paper").gameObject;
        coffee = transform.Find("Coffee").gameObject;
        playerInput = GetComponent<PlayerInput>();

        if (tasksManager == null) tasksManager = FindFirstObjectByType<TasksManager>();
    }

    void Start()
    {
        tasksManager.onTaskAssigned.AddListener((playerId, task) =>
        {
            currentTask = task;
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

    public void OnInteract()
    {
        if (coffeemachine == null)
        {
            coffeemachine = GameObject.Find("Coffee Machine");
        }

        if (coffee_task && coffeemachine.activeSelf)
        {
            Debug.Log("value true");
            coffeemachine.SetActive(false);
            coffee.SetActive(true);
            coffee_task=false;
            coffeemade=true;
        }
        if (print_task && printmachine.activeSelf)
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
        
        if (other.gameObject.CompareTag("Boss") && coffeemade)
        {
            coffeetaskdone=true;
            coffee.SetActive(false);
            coffeemachine.SetActive(true);

            if (currentTask != null)
            {
                var logic = (currentTask.type == 1 ? currentTask : null);
                if (logic != null)
                {
                    tasksManager.playerCompleted.Invoke("Player" + (playerInput.playerIndex + 1).ToString());
                }
                else
                {
                    tasksManager.playerFailed.Invoke("Player" + (playerInput.playerIndex + 1).ToString());
                }
            }
        }
        if (other.gameObject.CompareTag("Boss") && printingdone)
        {
            printingtaskdone=true;
            paper.SetActive(false);
            printmachine.SetActive(true);

            if (currentTask != null)
            {
                var logic = (currentTask.type == 3 ? currentTask : null);
                if (logic != null)
                {
                    tasksManager.playerCompleted.Invoke("Player" + (playerInput.playerIndex + 1).ToString());
                } else
                {
                    tasksManager.playerFailed.Invoke("Player" + (playerInput.playerIndex + 1).ToString());
                }
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        coffee_task = false;
        print_task = false;
    }
}
