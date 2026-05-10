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
    public List<RectTransform> rectTransforms = new List<RectTransform>();
    Dictionary<string, Vector3> offsets = new Dictionary<string, Vector3>
    {
        //{ "Arrow", new Vector3(0, 5, 0) },
        { "PlayerName", new Vector3(0, 50, 0) },
    };

    Dictionary<string, int> stepStore = new Dictionary<string, int>();
    private GameObject vica;

    private TasksManager tasksManager;
    private Playermangement plrManagement;

    [SerializeField]
    private RectTransform objectName;
    [SerializeField]
    private Transform targetAnchor;

    [SerializeField]
    private Canvas canvas;

    [SerializeField]
    private float offset = 1f;

    public float speed = 200f;
    public Text text;

    public TextMeshProUGUI playerNameText;
    public GameObject arrowObject;

    void Awake()
    {
        foreach (RectTransform rt in transform)
        {
            rectTransforms.Add(rt);
        }

        playerNameText = rectTransforms.FirstOrDefault(r => r.name == "PlayerName")?.GetComponent<TextMeshProUGUI>();
        arrowObject = rectTransforms.FirstOrDefault(r => r.name == "Arrow")?.gameObject;

        if (canvas == null) canvas = GetComponent<Canvas>();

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
                    string newText = "";
                    foreach (RectTransform rt in rectTransforms)
                    {
                        if (rt.name == "PlayerName")
                        {
                            var text = rt.GetComponent<TextMeshProUGUI>();
                            newText = text.text.Replace(playerId + ",", "").Replace("," + playerId, "").Replace(playerId, "").Trim();
                            text.text = newText;
                            
                            if (newText.Length <= 0)
                            {
                                rt.gameObject.SetActive(!string.IsNullOrWhiteSpace(newText));
                            }
                        }
                        else if (rt.name == "Arrow")
                        {
                            if (newText.Length <= 0) rt.gameObject.SetActive(!string.IsNullOrWhiteSpace(newText));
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
                            string current = text.text.Trim();

                            if (string.IsNullOrWhiteSpace(current))
                            {
                                text.text = playerId;
                            }
                            else if (!current.Split(",").Contains(playerId))
                            {
                                text.text = current + "," + playerId;
                            }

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
            stepStore[playerId] = 1;

            if (onlyShowWhen.Contains(task.type))
            {
                if (ShowWhenStep.Contains(stepStore[playerId]))
                {
                    foreach (RectTransform rt in rectTransforms)
                    {
                        if (rt.name == "PlayerName")
                        {
                            var text = rt.GetComponent<TextMeshProUGUI>();

                            string current = text.text.Trim();

                            if (string.IsNullOrWhiteSpace(current))
                            {
                                text.text = playerId;
                            } else if (!current.Split(",").Contains(playerId))
                            {
                                text.text = current + "," + playerId;
                            }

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

                        string newText = text.text.Replace(playerId + ",", "").Replace("," + playerId, "").Replace(playerId, "").Trim();
                        text.text = newText;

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

                        string newText = text.text.Replace(playerId + ",", "").Replace("," + playerId, "").Replace(playerId, "").Trim();
                        text.text = newText;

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
        RectTransform canvaRect = canvas.GetComponent<RectTransform>();
        Vector3 screenPos = Camera.main.WorldToScreenPoint(targetAnchor.position + (Vector3.left * offset));

        if (screenPos.z < 0)
        {
            foreach (RectTransform rect in rectTransforms)
            {
                if (rect.name == "PlayerName" || rect.name == "Arrow")
                {
                    rect.gameObject.SetActive(false);
                }
            }

            return;
        }

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvaRect, screenPos, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main, out Vector2 localPoint)) { 


            foreach (RectTransform rt in rectTransforms)
            {
                if (offsets.TryGetValue(rt.name, out Vector3 offsetVec))
                {
                    rt.anchoredPosition = localPoint + new Vector2(offsetVec.x, offsetVec.y);
                }
                else
                {
                    rt.anchoredPosition = localPoint;
                }
            }
        }
    }
}