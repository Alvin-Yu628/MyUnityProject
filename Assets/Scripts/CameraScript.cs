using System.Collections.Generic;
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

    [SerializeField] private GameObject cameraBoundPart;

    private Collider cameraBound;
    private Collider boxBound;

    [Header("Camera Settings")]
    public float cameraHeightOffset = 5f;
    public float followSpeed = 15f;
    public float verticalOffset = 20f;

    [Header("FOV Settings")]
    public float minFOV = 30f;
    public float maxFOV = 45f;
    public float maxSpread = 10f;

    private List<Transform> tsList = new List<Transform>();

    private Vector3 m_position;
    private float maxDistance = 0f;

    private float cameraHalfWidth;

    void getDesired()
    {
        //Debug.Log(m_playerInputManager.playerCount);
       

        if (tsList.Count != 0)
        {
            Vector3 totalPosition = Vector3.zero;
            

            foreach (Transform ts in tsList)
            {
                Vector3 pos = ts.position;
                totalPosition += pos;
            }

            m_position = totalPosition / m_playerInputManager.playerCount;

            foreach (Transform t in tsList)
            {
                float dist = Vector3.Distance(t.position, m_position);
                if (dist > maxDistance) maxDistance = dist;
            }
        }
    }

    void Start()
    {
        if (m_camera == null) m_camera = GetComponent<Camera>();
        if (playermangement == null) playermangement = GameObject.Find("Player input manager").GetComponent<Playermangement>();
        if (m_playerInputManager == null) m_playerInputManager = GameObject.Find("Player input manager").GetComponent<PlayerInputManager>();

        if (cameraBoundPart == null) cameraBoundPart = GameObject.Find("CameraBound");

        cameraBound = cameraBoundPart.GetComponent<Collider>();
        boxBound = cameraBoundPart.GetComponent<Collider>();
    }

    public void OnPlayerJoined(PlayerInput player)
    {
        tsList.Add(player.transform);
    }

    void FixedUpdate()
    {
        getDesired();
        Vector3 targetPosition = m_position + Vector3.up * cameraHeightOffset;

        float normalized = Mathf.Clamp01(maxDistance / maxSpread);
        float targetFOV = Mathf.Lerp(minFOV, maxFOV, normalized);
        
        if (cameraBound != null && boxBound.bounds.size != Vector3.zero) 
        { 
            cameraHalfWidth = m_camera.aspect * m_camera.orthographicSize;

            float minX = boxBound.bounds.min.x + cameraHalfWidth;
            float maxX = boxBound.bounds.max.x + cameraHalfWidth;

            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        }

        m_camera.transform.position = Vector3.Lerp(m_camera.transform.position, targetPosition + Vector3.back * verticalOffset, Time.deltaTime * followSpeed);
        m_camera.fieldOfView = Mathf.Lerp(m_camera.fieldOfView, targetFOV, Time.deltaTime * followSpeed);
        //m_camera.transform.LookAt(m_position);
    }
}
