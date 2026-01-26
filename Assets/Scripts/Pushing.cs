using UnityEngine;

public class Pushing : MonoBehaviour
{
    private bool playerclose = false;
    private Rigidbody player2;
    private bool push_pressed = false;
    public float pushspeed = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerclose = true;
            player2 = other.rigidbody;
        }
    }
    void OnPush()
    {
        if (playerclose)
        {
            Vector3 pushForward = transform.forward;
            player2.AddForce(-pushForward * pushspeed, ForceMode.Impulse);
            playerclose = false;

        }

    }
}   
