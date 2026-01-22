using UnityEngine;

public class Pushing : MonoBehaviour
{
    private bool playerclose = false;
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
        }
            
        if (other.gameObject.CompareTag("Player") && push_pressed)
        {
            //var push = new Vector3(pushspeed, 0, 0);
            push_pressed = false;
            //other.transform.forward = new Vector3(5,0,0);
            other.rigidbody.AddForce(other.transform.localPosition * pushspeed, ForceMode.Impulse);
            playerclose = false;

        }
    }
    void OnPush()
    {
        if (playerclose)
        {
            push_pressed = true;
            
        }
    }
}   
