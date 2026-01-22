using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIHandler : MonoBehaviour
{
    [SerializeField]
    private PointS points;

    [SerializeField]
    private TextMeshProUGUI[] texts;

    [SerializeField]
    private PlayerInputManager inputManager;

    public void updateText(string textName, int textContent)
    {
        Debug.Log(textName);
        Debug.Log(textContent);
        for (int i = 0; i < texts.Length; i++)
        {
            var text = texts[i];

            if (text.name == textName)
            {
                text.gameObject.SetActive(true);
                text.text = textName+": "+textContent.ToString();
            }
        }
    }

    public void updatePlayer()
    {
        Debug.Log("player joined");
        Debug.Log(inputManager.playerCount);
        updateText("Player" + inputManager.playerCount, 0);
    }

    void Start()
    {
        points.updatePoints.AddListener(updateText);
    }
}
