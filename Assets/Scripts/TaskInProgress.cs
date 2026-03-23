using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TaskInProgress : MonoBehaviour
{
    public UnityEvent<string, bool, string> OnCall = new UnityEvent<string, bool, string>();
    private RectTransform rectComponent;
    private RectTransform mainRT;
    private Image imageComp;
    private GameObject vica;

    [SerializeField]
    private RectTransform objectName;
    [SerializeField]
    private Transform targetAnchor;

    private float offset = 1.5f;

    public float speed = 200f;
    public Text text;

    void Start()
    {
        vica = objectName.Find("vica").gameObject;
        rectComponent = vica.GetComponent<RectTransform>();
        imageComp = rectComponent.GetComponent<Image>();
        imageComp.fillAmount = 0.0f;

        if (targetAnchor == null) targetAnchor = transform.parent;
        if(mainRT == null) mainRT = transform.Find(objectName.name).GetComponent<RectTransform>();

        OnCall.AddListener((parentName, enable, textContent) =>
        {
            if (transform.parent.name == parentName)
            {
                Debug.Log(transform.parent.name);
                transform.Find(objectName.name).gameObject.SetActive(true);
                StartCoroutine(StartCount());
            }
        });
    }

    void setPercent(float percentage)
    {
        imageComp.fillAmount = (float) percentage;
        int a = (int)(imageComp.fillAmount * 100);
        text.text = a + "%";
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

        mainRT.position = screenPos;
    }
}