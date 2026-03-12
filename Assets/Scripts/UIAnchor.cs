using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class UIAnchor : MonoBehaviour
{
    public UnityEvent<bool, string> setKey = new UnityEvent<bool, string>();
    public Transform targetAnchor; 
    private RectTransform rectTransform;
    private TextMeshProUGUI textMesh;
    private float offset = 1.5f;

    [SerializeField] private Sprite[] keyIcons;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        if (targetAnchor != null) targetAnchor = transform.parent.parent.parent;
        if(textMesh == null) textMesh = GetComponent<TextMeshProUGUI>();

        setKey.AddListener((active, text) =>
        {
            toggleVisible(active);
            setText(text);
        });
    }

    void LateUpdate()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(targetAnchor.position + Vector3.left*offset);

        if (screenPos.z < 0)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        rectTransform.position = screenPos;
    }

    public void toggleVisible(bool visible)
    {
        textMesh.enabled = visible;
    }

    public void setText(string text)
    {
        textMesh.text = $"<sprite name={text}>";
    }
}