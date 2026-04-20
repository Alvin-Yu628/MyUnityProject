using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public UnityEvent onTogglePse;
    public UnityEvent<string, bool> callAnimation = new UnityEvent<string, bool>();

    public Rigidbody body;
    public InputActionReference move;
    [SerializeField] private PlayerInput Input;
    //private PlayerInput Input;
    private float speed = 55f;
    private Vector2 inputVector;
    [SerializeField] private int playerIndex = 0;
    private float smooth;

    [SerializeField] private Animator controller;
    [SerializeField] private Pushing pushing;
    private bool isPushed = false;

    //private bool isGrounded = false;
    //[SerializeField] private LayerMask groundLayer;
    //private Transform ground;

    void Start()
    {
        if (onTogglePse == null) onTogglePse = new UnityEvent();
        if (Input == null) Input = GetComponent<PlayerInput>();
        if (controller == null) controller = GetComponent<Animator>();
        if (pushing == null) pushing = GetComponent<Pushing>();

        //ground = GameObject.Find("Floor").transform;

        pushing.beingPushed.AddListener((v) =>
        {
            StartCoroutine(pushed());
        });

        callAnimation.AddListener((animationName, enable) =>
        {
            if (animationName != null && enable != null) return;

            controller.SetBool(animationName, enable);
        });
    }

    IEnumerator pushed()
    {
        isPushed = true;
        yield return new WaitForSeconds(2);
        isPushed = false;
    }

    public void SetPlayerIndex(int plrIndex)
    {
        playerIndex = plrIndex;
    }

    public int GetPlayerIndex()
    {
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
    

        if (moving.x != 0 || moving.z != 0) //if player inputs movement controls then
        {
            controller.SetBool("Walk", true); // set animator state walking to true
            controller.SetBool("Idle", false);
        }
        else
        {
            controller.SetBool("Walk", false); //otherwise false
            controller.SetBool("Idle", true);
        }

        var walkBlend = moving * Time.deltaTime * speed;
        body.AddForce(walkBlend, ForceMode.Impulse);

        Vector3 velo = body.linearVelocity;
        float target = velo.magnitude >= 0.1f ? 1f : 0f;

        smooth = Mathf.MoveTowards(smooth, target, 6f * Time.deltaTime);
        controller.SetFloat("Blend", smooth);

        if (moving != Vector3.zero)
        {
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            //moving.z = -moving.z;
            Quaternion lookAt = Quaternion.LookRotation(moving, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookAt, Time.deltaTime * 400f);
        } else
        {
            body.constraints = RigidbodyConstraints.FreezeRotation;
        }

        //if (ground != null)
        //{
        //    var dist = (transform.position - ground.position).magnitude;
        //    isGrounded = Physics.Raycast(transform.position, Vector3.down, dist + 0.1f);
        //}
    }

    public void OnTogglePause()
    {
        onTogglePse.Invoke();
    }
}
