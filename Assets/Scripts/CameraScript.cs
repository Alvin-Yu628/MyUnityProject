using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{

    [SerializeField]
    private Camera m_camera;
    [SerializeField]
    private PlayerInputManager m_playerInputManager;
    [SerializeField]
    private Playermangement playermangement;

    public float cameraHeightOffset = 5f;
    public float followSpeed = 5f;
    public float verticalOffset = 20f;

    private Vector3 m_position;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void getDesired()
    {
        if (m_playerInputManager.playerCount != 0)
        {
            Vector3 totalPosition = Vector3.zero;

            var chars = playermangement.playerChars;

            foreach (Transform player in chars)
            {
                Console.WriteLine(player.name);
                totalPosition += player.position;
            }

            m_position = totalPosition / m_playerInputManager.playerCount;
            Console.WriteLine(totalPosition);

        }
    }

    void Start()
    {
        if (m_camera == null) m_camera = GetComponent<Camera>();
        if (playermangement == null) playermangement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        if (m_playerInputManager == null) m_playerInputManager = GameObject.Find("Player input manager").GetComponent<PlayerInputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        getDesired();
        Vector3 targetPosition = m_position + Vector3.up * cameraHeightOffset;
        m_camera.transform.position = Vector3.Lerp(m_camera.transform.position, targetPosition + Vector3.back * verticalOffset, Time.deltaTime * followSpeed);
        m_camera.transform.LookAt(m_position);
    }
}
