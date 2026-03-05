using TMPro;
using UnityEngine;

public class OverheadScript : MonoBehaviour
{
    public Transform targetAnchor; 
    private RectTransform rectTransform;

    private float offset = 1.5f;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        if (targetAnchor != null) targetAnchor = transform.parent.parent.parent;

        gameObject.GetComponent<TextMeshProUGUI>().text = targetAnchor.name;
    }

    void LateUpdate()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(targetAnchor.position + Vector3.up*offset);

        if (screenPos.z < 0)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        rectTransform.position = screenPos;
    }
}