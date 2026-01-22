using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Movement : MonoBehaviour
{
    public Rigidbody body;
    public InputActionReference move;
    private PlayerInput Input;
    //private PlayerInput Input;
    private float speed = 10f;
    private Vector2 inputVector;
    [SerializeField] private int playerIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //Input = GetComponent<PlayerInput>();
    }
    public int GetPlayerIndex()
    {
        Debug.Log(playerIndex);
        return playerIndex;
    }

    public void OnMove(InputValue input)
    {
        inputVector = input.Get<Vector2>();
    } 

    // Update is called once per frame
    void Update()
    {
        //Vector2 moveintput = move.action.ReadValue<Vector2>();
        Vector3 moving = new Vector3(inputVector.x , 0, inputVector.y);

        body.AddForce(moving * Time.deltaTime * speed, ForceMode.Impulse);
    }

}
