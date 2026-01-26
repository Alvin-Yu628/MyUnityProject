using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Pushing : MonoBehaviour
{
    private bool playerclose = false;
    private Rigidbody player2;
    private bool push_pressed = false;
    public float pushspeed = 10;
    private float pushtime = 10;
    private bool pushtrue = true;
    private IEnumerator timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = Pushcooldown();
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
        // Requires two conditions, one player being close and second being cooldown being over
        if (playerclose && pushtrue)
        {
            Vector3 pushForward = transform.forward;
            player2.AddForce(-pushForward * pushspeed, ForceMode.Impulse);
            playerclose = false;
            
            StartCoroutine(timer);

        }

    }
    //Push cooldown
    IEnumerator Pushcooldown()
    {
        pushtrue = false;
        yield return new WaitForSeconds(pushtime);
        pushtrue = true;

    }
}   
