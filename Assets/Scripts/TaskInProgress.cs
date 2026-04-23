using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TaskInProgress : MonoBehaviour
{
    public UnityEvent<string, bool, string> OnCall = new UnityEvent<string, bool, string>();

    [SerializeField]
    private TaskType[] onlyShowWhen = { };

    [SerializeField]
    private int[] ShowWhenStep = { };

    private RectTransform rectComponent;
    private RectTransform mainRT;
    private Image imageComp;
    private List<RectTransform> rectTransforms = new List<RectTransform>();
    Dictionary<string, Vector3> offsets = new Dictionary<string, Vector3>
    {
        { "Arrow", new Vector3(0, 5, 0) },
        { "PlayerName", new Vector3(0, 20, 0) },
    };

    Dictionary<string, int> stepStore = new Dictionary<string, int>();
    private GameObject vica;

    private TasksManager tasksManager;
    private Playermangement plrManagement;

    [SerializeField]
    private RectTransform objectName;
    [SerializeField]
    private Transform targetAnchor;

    private float offset = 1.5f;

    public float speed = 200f;
    public Text text;

    void Awake()
    {
        foreach (RectTransform rt in transform)
        {
            rectTransforms.Add(rt);
        }

        var bgComponents = GameObject.Find("Background game components");
        if (tasksManager == null) tasksManager = bgComponents.transform.Find("GameManager").gameObject.GetComponent<TasksManager>();
        if (plrManagement == null) plrManagement = bgComponents.transform.Find("Player input manager").gameObject.GetComponent<Playermangement>();

        tasksManager.toggleUI.AddListener((name, enable) =>
        {
            if (transform.parent.name == name)
            {
                foreach (RectTransform rt in transform)
                {
                    if (rt.name == "PlayerName")
                    {
                        var text = rt.GetComponent<TextMeshProUGUI>();
                        rt.gameObject.SetActive(enable);
                    }
                    else if (rt.name == "Arrow")
                    {
                        rt.gameObject.SetActive(enable);
                    }
                }
            }
        });

        plrManagement.playerJoin.AddListener((player) =>
        {
            AddPlayer(player);
        });

        tasksManager.onChangeStep.AddListener((playerId, task, step) =>
        {

            var Exists = stepStore.ContainsKey(playerId);
            
            if (Exists)
            {
                if (ShowWhenStep.Contains(stepStore[playerId]))
                {
                    foreach (RectTransform rt in rectTransforms)
                    {
                        if (rt.name == "PlayerName")
                        {
                            var text = rt.GetComponent<TextMeshProUGUI>();
                            text.text = "";
                            rt.gameObject.SetActive(false);
                        }
                        else if (rt.name == "Arrow")
                        {
                            rt.gameObject.SetActive(false);
                        }
                    }
                }

                stepStore[playerId] = step;
            }

            Debug.Log(stepStore[playerId]);

            if (ShowWhenStep.Contains(stepStore[playerId]))
            {
                if (onlyShowWhen.Contains(task.type))
                {
                    foreach (RectTransform rt in rectTransforms)
                    {
                        if (rt.name == "PlayerName")
                        {
                            var text = rt.GetComponent<TextMeshProUGUI>();
                            text.text = playerId;
                            rt.gameObject.SetActive(true);
                        }
                        else if (rt.name == "Arrow")
                        {
                            rt.gameObject.SetActive(true);
                        }
                    }
                }
            }
        });

        tasksManager.onTaskAssigned.AddListener((playerId, task) =>
        {
            if (onlyShowWhen.Contains(task.type))
            {
                stepStore[playerId] = 1;

                if (ShowWhenStep.Contains(stepStore[playerId]))
                {
                    foreach (RectTransform rt in rectTransforms)
                    {
                        if (rt.name == "PlayerName")
                        {
                            var text = rt.GetComponent<TextMeshProUGUI>();
                            text.text = playerId;
                            rt.gameObject.SetActive(true);
                        }
                        else if (rt.name == "Arrow")
                        {
                            rt.gameObject.SetActive(true);
                        }
                    }
                }
            }
        });

        tasksManager.onTaskCompleted.AddListener((playerId, task) =>
        {
            if (onlyShowWhen.Contains(task.type))
            {
                foreach (RectTransform rt in rectTransforms)
                {
                    if (rt.name == "PlayerName")
                    {
                        var text = rt.GetComponent<TextMeshProUGUI>();
                        text.text = "";
                        rt.gameObject.SetActive(false);
                    }
                    else if (rt.name == "Arrow")
                    {
                        rt.gameObject.SetActive(false);
                    }
                }
            }
        });

        tasksManager.onTaskFailed.AddListener((playerId, task) =>
        {
            if (onlyShowWhen.Contains(task.type))
            {
                foreach (RectTransform rt in rectTransforms)
                {
                    if (rt.name == "PlayerName")
                    {
                        var text = rt.GetComponent<TextMeshProUGUI>();
                        text.text = "";
                        rt.gameObject.SetActive(false);
                    }
                    else if (rt.name == "Arrow")
                    {
                        rt.gameObject.SetActive(false);
                    }
                }
            }
        });
    }

    void Start()
    {
        if (objectName != null)
        {
            vica = objectName.Find("vica").gameObject;
            rectComponent = vica.GetComponent<RectTransform>();
            imageComp = rectComponent.GetComponent<Image>();
            imageComp.fillAmount = 0.0f;
            if (mainRT == null) mainRT = transform.Find(objectName.name).GetComponent<RectTransform>();
        }

        if (targetAnchor == null) targetAnchor = transform.parent;

        OnCall.AddListener((parentName, enable, textContent) =>
        {
            if (transform.parent.name == parentName)
            {
                Debug.Log(transform.parent.name);
                transform.Find(objectName.name).gameObject.SetActive(true);
                if (transform.Find(objectName.name).gameObject.activeSelf)
                {
                    StartCoroutine(StartCount());
                }
            }
        });
    }

    public void AddPlayer(PlayerInput player)
    {
        stepStore.Add(player.name, 0);
    }

    void setPercent(float percentage)
    {
      if (imageComp != null)
        {
            imageComp.fillAmount = (float)percentage;
            int a = (int)(imageComp.fillAmount * 100);
            text.text = a + "%";
        }
    }

    private IEnumerator StartCount()
    {
        float elapsed = 0f;

        setPercent(0);

        while (elapsed < speed)
        {
            elapsed += Time.deltaTime;
            float clamp = Mathf.Clamp01(elapsed / speed);
            float lerp = Mathf.Lerp(0, 1, clamp);
            imageComp.fillAmount = lerp;
            setPercent(lerp);
            yield return null;
        }

        setPercent(1);
        yield return new WaitForSeconds(1);
        transform.Find(objectName.name).gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(targetAnchor.position + Vector3.left * offset);

        if (screenPos.z < 0)
        {
            transform.Find(objectName.name).gameObject.SetActive(false);
            return;
        }

        foreach (Transform t in rectTransforms)
        {
            var obj = offsets.ContainsKey(t.name);

            if (obj)
            {
                t.position = screenPos + offsets[t.name];
            } else
            {
                t.position = screenPos;
            }
        }
    }
}