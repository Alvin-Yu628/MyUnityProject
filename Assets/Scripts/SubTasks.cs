using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Events;
using System.Linq;
using Unity.VisualScripting;
using System;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

public class SubTasks : MonoBehaviour
{
    //events
    public UnityEvent<string, bool, string> CallObject = new UnityEvent<string, bool, string>();
    public UnityEvent<PlayerTask> playTaskSound = new UnityEvent<PlayerTask>();
    public UnityEvent<string[]> publishBTPattern;

    //tasks
    private bool coffee_task = false;
    private bool print_task = false;
    private bool phone_task = false;
    // items
    private bool mug = false;
    private bool Computer_On = false;
    private bool print_Key = false;
    private bool mug_task = false;
    private bool B_paper = false;
    private bool paper_task = false;    
    private bool holding = false;
    private bool computer_task = false;
    private bool calldone = false;
    private bool coffeeTime = false;

    private bool lastPatternCorrect = false;
    // gameobject for tasks
    public GameObject coffee;
    public GameObject Empty_coffee;
    public GameObject paper;
    public GameObject Computer;
    public GameObject coffeemachine;
    public GameObject printmachine;
    public GameObject phonebox;
    public GameObject blank_paper;
    public GameObject phone;
    public GameObject clone;
    public GameObject printerShake;
    public GameObject printer;

    // When task is achieved
    private bool coffeemade = false;
    private bool printingdone = false;
    public bool coffeetaskdone = false;
    public bool printingtaskdone = false;
    public bool phonetaskdone = false;

    private bool isWaitingForPattern = false;
    private double patternStartTime;
    private int currentStep = 0;

    private PlayerInput playerInput;
    // Player Transform
    public Transform player;
    public Transform P_mug;

    [SerializeField] private GameObject PaperStackInRoom;

    [SerializeField]
    private Pushing pushing;
    [SerializeField]
    private UIHandler uiHandler;
    [SerializeField]
    private PatternWorker patternWorker;
    [SerializeField]
    private Playermangement plrManagement;
    [SerializeField]
    private TasksManager tasksManager;
    private PlayerTask[] currentTask;

    [SerializeField]
    private GameObject findtutorial;

    private Animator animator;

    private List<GameObject> UIAnchors = new List<GameObject>();

    private List<GameObject> papers = new List<GameObject>();
    
    private GameObject sounds;
    private GameObject buttonClick;

    //paper stack
    [Header("Paper Stack Meshes")]
    [SerializeField] private Mesh full;
    [SerializeField] private Mesh mid;
    [SerializeField] private Mesh low;

    private List<string> expectedInput = new List<string>();
    private List<string> plrEnteredPT = new List<string>();
    Dictionary<string, PlayerTask> currentTasks = new Dictionary<string, PlayerTask>();
    /*
     * enum TaskType
    {
        MakeCoffee = 1,
        DoTasks = 2,
        BringPaper = 3,
        AnswerPhone = 4
    }
     */

    Controls controls;

    void Awake()
    {
        if (publishBTPattern == null) publishBTPattern = new UnityEvent<string[]>();
        if (uiHandler == null) uiHandler = GameObject.Find("Player input manager").GetComponent<UIHandler>();
        if (coffeemachine == null) coffeemachine = GameObject.Find("Coffee Machine");
        if (printerShake == null) printerShake = GameObject.Find("PrinterShake");
        if(printer == null) printer = GameObject.Find("Printer");
        if (phone == null) phone = GameObject.Find("Phone");

        findtutorial = GameObject.Find("TutorialMode");

        printmachine = GameObject.Find("Printer");
       
        if (findtutorial)
        {
            phonebox = GameObject.Find("Task 1").transform.Find("Phone").gameObject;
            PaperStackInRoom = GameObject.Find("Task 2").transform.Find("Paper_Stack1").gameObject;
        } else
        {
            phonebox = GameObject.Find("Assets (third party)").transform.Find("Phone desk").Find("Telephone").Find("Phone").gameObject;
            PaperStackInRoom = GameObject.Find("Paper room").transform.Find("Paper").gameObject;
        }

        GameObject blueDesk = GameObject.Find("Blue Desk");
        Computer = blueDesk.transform.Find("Computer").gameObject;
        sounds = GameObject.Find("sound");
        buttonClick = sounds.transform.Find("buttonsound").gameObject;
        playerInput = GetComponent<PlayerInput>();
        pushing = GetComponent<Pushing>();

        if (tasksManager == null) tasksManager = GameObject.Find("GameManager").GetComponent<TasksManager>();
        if (plrManagement == null) plrManagement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        if (patternWorker == null) patternWorker = GameObject.Find("GameManager").GetComponent<PatternWorker>();

        animator = GetComponent<Animator>();

        foreach (var item in GameObject.FindGameObjectsWithTag("UIAnchor"))
        {
            UIAnchors.Add(item);
        }
    }
    
    void OnEnable()
    {
        for (int i = 0; i < PaperStackInRoom.transform.childCount; i++)
        {
            var getChild = PaperStackInRoom.transform.GetChild(i).gameObject;

            papers.Add(getChild);
        }
    }

    void Start()
    {
        CallObject.AddListener((parentName, enable, textContent) =>
        {
            foreach (var item in UIAnchors)
            {
                if (item.transform.parent.name == parentName)
                {
                    var getScript = item.GetComponent<TaskInProgress>();

                    if (getScript != null)
                    {
                        getScript.OnCall.Invoke(parentName, enable, textContent);
                    }
                }
            }
        });

        tasksManager.onTaskCompleted.AddListener((playerId, task) =>
        {
            if (playerId == gameObject.name)
            {
                StopAllSounds();
                if (task.type == TaskType.BringPaper)
                {
                    MeshRenderer printerRen = printer.GetComponent<MeshRenderer>();
                    if (printerRen != null) printerRen.enabled = true;

                    SkinnedMeshRenderer printerRenderer = printerShake.transform.Find("Printer.001").GetComponent<SkinnedMeshRenderer>();

                    if (printerRenderer != null)
                    {
                        printerRenderer.enabled = false;
                    }

                }
            }
        });

        tasksManager.onTaskAssigned.AddListener((playerId, task) =>
        {
            currentTasks[playerId] = task;

            if (playerId == gameObject.name)
            {
                StopAllSounds();
                
                switch(task.type)
                {
                    case TaskType.BringPaper:
                    {
                        MeshRenderer printerRen = printer.GetComponent<MeshRenderer>();
                        if (printerRen != null) printerRen.enabled = false;

                        SkinnedMeshRenderer printerRenderer = printerShake.transform.Find("Printer.001").GetComponent<SkinnedMeshRenderer>();

                        if (printerRenderer != null)
                        {
                            printerRenderer.enabled = true;
                        }
                       
                    }
                    break;
                    case TaskType.AnswerPhone:
                    {
                        sounds.transform.Find("phoneringing").GetComponent<AudioSource>().Play();
                    }
                    break;
                }
            }
        });

        tasksManager.onTaskFailed.AddListener((playerId, task) =>
        {
            if (playerId == gameObject.name)
            {
                StopAllSounds();
                if (task.type == TaskType.BringPaper)
                {
                    MeshRenderer printerRen = printer.GetComponent<MeshRenderer>();
                    if (printerRen != null) printerRen.enabled = true;

                    SkinnedMeshRenderer printerRenderer = printerShake.transform.Find("Printer.001").GetComponent<SkinnedMeshRenderer>();

                    if (printerRenderer != null)
                    {
                        printerRenderer.enabled = false;
                    }

                }
            }
        });

        tasksManager.playerFailed.AddListener((task) =>
        {
            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingPhone", false);
            animator.SetBool("HoldingItem", false);

            sounds.transform.Find("coffeemaking").GetComponent<AudioSource>().Stop();

            if (clone)
            {
                Destroy(clone);
                clone = null;
            }
        });

        pushing.beingPushed.AddListener((position) =>
        {
            if (clone) clone = null;
            holding = false;

            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingPhone", false);
            animator.SetBool("HoldingItem", false);

            if (computer_task)
            {
                uiHandler.fireEvent.Invoke(false, "");
                Computer_On = true;
                isWaitingForPattern = false;
                expectedInput.Clear();
                plrEnteredPT.Clear();
            }
        });

        pushing.onPickUp.AddListener((playerName, tool) =>
        {
            Debug.Log(playerName);
            Debug.Log(tool);

            if (playerName == gameObject.name)
            {
                Transform find = transform.Find(tool);

                Debug.LogWarning(find);

                if (find != null)
                {
                    if (find.CompareTag("Coffee"))
                    {
                        coffeemade = true;
                        holding = true;
                        clone = find.gameObject;

                        animator.SetBool("HoldingItem", true);
                    } else if (find.CompareTag("Paper"))
                    {
                        printingdone = true;
                        holding = true;
                        clone = find.gameObject;

                        animator.SetBool("HoldingItem", true);
                    } else if (find.CompareTag("Coffee Empty"))
                    {
                        holding = true;
                        clone = find.gameObject;

                        animator.SetBool("HoldingItem", true);
                    } else if (find.name == "Printed_Paper_Stack")
                    {
                        holding = true;
                        clone = find.gameObject;

                        animator.SetBool("HoldingItem", true);
                    } else if (find.CompareTag("PhoneBox"))
                    {
                        holding = true;
                        clone = find.gameObject;

                        animator.SetBool("HoldingPhone", true);
                    }
                }
            }
        });

        if (controls == null)
        {
            controls = new Controls();
            controls.Enable();
        }
    }

    void StopAllSounds()
    {
        sounds.transform.Find("typing").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("coffeemaking").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("boiling").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("phoneringing").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("pouring").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("printing").GetComponent<AudioSource>().Stop();
    }

    void OnDisable()
    {
        if (controls != null)
        {
            controls.Disable();
        }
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
    
    private void logicEnable()
    {
        if (currentTasks.ContainsKey(gameObject.name))
        {
            var task = currentTasks[gameObject.name];

            if (task.type == TaskType.WriteEmail)
            {
                computer_task = true;
            }
            else if (task.type == TaskType.BringPaper)
            {
                paper_task = true;
            }
        }
    }
    
    private string GetControllerKeyName(string key)
    {
        string ExpectedDevice = playerInput.currentControlScheme;
        Debug.Log(ExpectedDevice);

        if (ExpectedDevice != null)
        {
            if (ExpectedDevice.Contains("Keyboard"))
            {
                var keyboard = Keyboard.current;
                if (keyboard == null) return key;

                return keyboard[key].displayName;
            }
            else if (ExpectedDevice.Contains("Gamepad"))
            {
                var gamepad = Gamepad.current;
                if (gamepad == null) return key;

                return gamepad[key].displayName;
            }
        }

        return null;
    }

    private void ValidatePattern()
    {
        Debug.LogWarning("Expected:");
        foreach (var str in expectedInput)
        {
            Debug.Log(str);
        }

        Debug.LogWarning("Entered:");
        foreach (var str in plrEnteredPT)
        {
            Debug.Log(str);
        }

        if (expectedInput.SequenceEqual(plrEnteredPT))  //if player enters the correct key pattern then
        {
            Debug.LogWarning("Correct Input Pattern");
            tasksManager.playerCompleted.Invoke(gameObject.name);
        }
        else
        {
            Debug.LogWarning("Wrong Input pattern");
            tasksManager.playerFailed.Invoke(gameObject.name);
        }

        animator.SetBool("OnComputer", false);

        sounds.transform.Find("typing").GetComponent<AudioSource>().Stop();

        uiHandler.fireEvent.Invoke(false, "");
        Computer_On = true;
        computer_task = false;
        isWaitingForPattern = false;
        expectedInput.Clear();
        plrEnteredPT.Clear();
    }

    public void StartPatternMatch()
    {
        if (currentTasks.ContainsKey(gameObject.name))
        {
            if (currentTasks[gameObject.name].type == TaskType.WriteEmail)
            {
                if (expectedInput.Count == 0)
                {
                    var device = playerInput.currentControlScheme;
                    Debug.Log(device);
                    expectedInput = patternWorker.generateKeyPatterns(5, device);
                    var temp = new List<string>();
                    foreach (var str in expectedInput)
                    {
                        temp.Add(GetControllerKeyName(str));
                    }

                    expectedInput = temp;
                }
                var key = GetControllerKeyName(expectedInput[plrEnteredPT.Count]);
                uiHandler.fireEvent.Invoke(true, key);
                Debug.LogWarning("First Input: " + key);
                plrEnteredPT.Clear();
                isWaitingForPattern = true;
                patternStartTime = Time.unscaledTime;
            }
        }
    }

    public void OnComputerInteraction(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (!isWaitingForPattern) return;

        if (Time.unscaledTime - patternStartTime < 0.05f) return;

        InputControl control = ctx.control;
        Debug.Log("Key Pushed: " + control.displayName);

        plrEnteredPT.Add(control.displayName);

        if (plrEnteredPT.Count >= expectedInput.Count)
        {
            ValidatePattern();
        }
        else
        {
            var key = GetControllerKeyName(expectedInput[plrEnteredPT.Count]);
            uiHandler.fireEvent.Invoke(true, key);
            Debug.LogWarning("Next Input: " + key);
            buttonClick.GetComponent<AudioSource>().Play();
        }
    }

    public Transform getObject(string ObjectName)
    {
        Transform findResult = null;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            var transform = gameObject.transform.GetChild(i);
            if (transform.gameObject.name ==  ObjectName)
            {
                findResult = transform;
            }
        }

        return findResult;
    }

    public void findAndDestroy(string stringName)
    {
        foreach (Transform t in gameObject.transform)
        {
            if (t.gameObject.name.Contains(stringName))
            {
                Destroy(t.gameObject);
            }
        }
    }

    public void OnInteract()
    {
        logicEnable();

        if (coffeemachine == null)
        {
            coffeemachine = GameObject.Find("kitchen").transform.Find("Coffee_Mug_Empty (1)").gameObject;
        }
        if (mug && holding == false && B_paper == false)
        {
            clone = Instantiate(Empty_coffee, P_mug.position,P_mug.rotation, player);
            clone.transform.Rotate(-90,0,0);
            holding = true;
            mug_task = true;

            currentStep = 2;

            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingPhone", false);
            animator.SetBool("HoldingItem", true);
        }
        if (B_paper && print_Key && holding == false && mug == false)
        {
            clone = Instantiate(blank_paper, P_mug.position, P_mug.rotation, player);
            holding = true;
            paper_task = true;

            currentStep = 3;

            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingPhone", false);
            animator.SetBool("HoldingItem", true);

            for (int i = 0; i < papers.Count; i++)
            {
                var obj = papers[i];
                var filter = obj.GetComponent<MeshFilter>();

                if (filter.sharedMesh == full)
                {
                    filter.sharedMesh = mid;
                    break;
                }
                else if (filter.sharedMesh == mid)
                {
                    filter.sharedMesh = low;
                    break;
                }
                else if (filter.sharedMesh == low)
                {
                    filter.sharedMesh = null;
                    break;
                }
                else continue;
            }
        }
        if (Computer_On) //check print task
        {
            if (computer_task)
            {
                CallObject.Invoke("UIAnchorComputer", true, "");
                Computer_On = false;
                StartPatternMatch();

                animator.SetBool("OnComputer", true);
                animator.SetBool("HoldingPhone", false);
                animator.SetBool("HoldingItem", false);

                sounds.transform.Find("typing").GetComponent<AudioSource>().Play();

                return;
            } else if (paper_task)
            {
                CallObject.Invoke("UIAnchorComputer", true, "");
                print_Key = true;
                Computer_On = false;
                Computer.SetActive(false);

                animator.SetBool("OnComputer", false);

                StartCoroutine(DoubleClicks());

                currentStep = 2;
            }
        }
        if (phone_task && holding == false) //phone
        {

            clone = Instantiate(phone, P_mug.position, P_mug.rotation, player);
            holding = true;

            if (holding) CallObject.Invoke("UIAnchorPhone", true, "");

            animator.SetBool("HoldingPhone", true);
            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingItem", false);

            sounds.transform.Find("phoneringing").GetComponent<AudioSource>().Stop();

            Transform hand = GameObject.Find("Holding Hand").transform;

            clone.name = "phone_clone";
            clone.transform.localScale = new Vector3(4,4,4);
            clone.transform.Rotate(48, 180, 0);
            clone.transform.localPosition = new Vector3(hand.localPosition.x + 1.3f, hand.localPosition.y + 0.3f, hand.localPosition.z - 0.2f);
            //clone.transform.position = new Vector3(hand.position.x + 0.6f, hand.position.y + 0.1f, hand.position.z + 0.005f);
            phonebox.SetActive(false);
            StartCoroutine(On_Thephonne());
            phone_task = false;
        }
        
        if (coffee_task && coffeemachine.activeSelf && !printingdone && mug_task && holding) //Destroys mug clone and starts timer for coffee to be made
        {
            Debug.Log(clone);
            Debug.Log("value true");
            Destroy(clone);
            mug_task = false;
            if (!mug_task) CallObject.Invoke("UIAnchorMug", true, "");
            StartCoroutine(On_Coffee());

            animator.SetBool("HoldingItem", false);
        }
        if (coffee_task && coffeemachine.activeSelf && !printingdone && coffeeTime && holding) //Picks up made coffee when coffeeTime returns true and player interacts
        {
            //coffeemachine.SetActive(false);
            clone = Instantiate(coffee, P_mug.position, P_mug.rotation, player);
            clone.transform.Rotate(-90, 0, 0);
            clone.name = "coffee_clone";
            coffee_task = false;
            coffeeTime = false;
            coffeemade = true;

            //tasksManager.handleToggleUI.Invoke("UIAnchorCoffee", false);

            sounds.transform.Find("pouring").GetComponent<AudioSource>().Play();

            animator.SetBool("OnComputer", false);
            animator.SetBool("HoldingPhone", false);
            animator.SetBool("HoldingItem", true);
        }
        if (print_task && print_Key && printmachine.activeSelf && !coffeemade && paper_task && holding) //printer task
        {
            Debug.Log("value true");
            //printmachine.SetActive(false);
            Destroy(clone);
            clone = Instantiate(paper, P_mug.position, P_mug.rotation, player);
            clone.name = "paper_clone";
            print_task = false;
            printingdone = true;

            sounds.transform.Find("printing").GetComponent<AudioSource>().Play();

            animator.SetBool("HoldingItem", false);
        }

        tasksManager.handleStep.Invoke(gameObject.name, currentStep);
    }
    void OnTriggerEnter(Collider other)
    {
        if (coffeemachine == null)
        {
            coffeemachine = GameObject.Find("Coffee Machine");
        }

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
        if (other.gameObject.CompareTag("PhoneBox"))
        {
            phone_task = true;
        }
        if (other.gameObject.CompareTag("PhoneBox") && calldone && holding) 
        {
            calldone = false;
            phonetaskdone = true;

            findAndDestroy("phone_clone");

            holding = false;
            phonebox.SetActive(true);

            animator.SetBool("HoldingPhone", false);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, TaskType.AnswerPhone) == true)
            {
                tasksManager.playerCompleted.Invoke(playerName);
            }
            else
            {
                tasksManager.playerFailed.Invoke(playerName);
            }
        }
        if (other.gameObject.CompareTag("Boss") && coffeemade)
        {
            coffeemade = false;
            coffeetaskdone = true;

            findAndDestroy("coffee_clone");

            animator.SetBool("HoldingItem", false);

            holding = false;
            if (coffeemachine == null) //if script can't find coffeemachine or if it is null then
            {
                var getObj = getObject("Coffee Machine");

                if (getObj != null)
                {
                    coffeemachine = getObj.gameObject;
                }
            }

            //coffeemachine.SetActive(true);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, TaskType.MakeCoffee) == true)
            {
                tasksManager.playerCompleted.Invoke(playerName);
            } else
            {
                tasksManager.playerFailed.Invoke(playerName);
            }

            currentStep = 0;
            tasksManager.handleStep.Invoke(gameObject.name, currentStep);
        }
        if (other.gameObject.CompareTag("Boss") && printingdone)
        {
            printingdone = false;
            printingtaskdone = true;

            findAndDestroy("paper_clone");

            holding = false;
            //printmachine.SetActive(true);
            Computer.SetActive(true);

            animator.SetBool("HoldingItem", false);

            var playerName = gameObject.name;
            if (checksumPlayer(playerName, TaskType.BringPaper) == true)
            {
                tasksManager.playerCompleted.Invoke(playerName);
            } else
            {
                tasksManager.playerFailed.Invoke(playerName);
            }

            currentStep = 0;
            tasksManager.handleStep.Invoke(gameObject.name, currentStep);
        }
    }
    void OnTriggerExit(Collider other)
    {
        coffee_task = false;
        print_task = false;
        mug = false;
        B_paper = false;
        Computer_On = false;
        phone_task = false;
    }
    IEnumerator On_Thephonne()
    {
        yield return new WaitForSeconds(5);
        calldone = true;

    }
    IEnumerator On_Coffee()
    {
        sounds.transform.Find("coffeemaking").GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(2);
        sounds.transform.Find("coffeemaking").GetComponent<AudioSource>().Stop();
        sounds.transform.Find("boiling").GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(3);
        sounds.transform.Find("boiling").GetComponent<AudioSource>().Stop();
        coffeeTime = true;
    }

    IEnumerator DoubleClicks()
    {
        for (int i = 0; i < 2; i++) //double clicks
        {
            sounds.transform.Find("clicks").GetComponent<AudioSource>().Play();
            yield return new WaitForSeconds(0.2f);

        }
    }
}
