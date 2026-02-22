using JetBrains.Annotations;
using System;
using System.Linq;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XInput;
using static UnityEngine.InputSystem.InputAction;

public class Movement : MonoBehaviour
{
    public UnityEvent onTogglePse;

    public Rigidbody body;
    public InputActionReference move;
    [SerializeField] private PlayerInput Input;
    //private PlayerInput Input;
    private float speed = 10f;
    private Vector2 inputVector;
    [SerializeField] private int playerIndex = 0;

    void Start()
    {
        if (onTogglePse == null) onTogglePse = new UnityEvent();
        if (Input == null) Input = GetComponent<PlayerInput>();
    }

    public void SetPlayerIndex(int plrIndex)
    {
        playerIndex = plrIndex;
    }

    public int GetPlayerIndex()
    {
        Debug.Log(playerIndex);
        return playerIndex;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        inputVector = ctx.ReadValue<Vector2>();
    } 

    void Update()
    {
        //Vector2 moveintput = move.action.ReadValue<Vector2>();
        Vector3 moving = new Vector3(inputVector.x , 0, inputVector.y);
        moving.Normalize();

        body.AddForce(moving * Time.deltaTime * speed, ForceMode.Impulse);
        
        if (moving != Vector3.zero)
        {
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            moving.z = -moving.z;
            Quaternion lookAt = Quaternion.LookRotation(moving, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Inverse(lookAt), Time.deltaTime * 400f);
        } else
        {
            body.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    public void OnTogglePause()
    {
        onTogglePse.Invoke();
    }
}
