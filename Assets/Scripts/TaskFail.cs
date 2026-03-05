using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Events;
using System.Linq;
using Unity.VisualScripting;
using System;

// Script for grabbing the player for when they fail a task and make them wait until they can do a task again
public class TaskFail : MonoBehaviour
{
    public Rigidbody rb;
    public Transform Boss;
    public Transform window;
    public Transform player;
    public AudioSource in_trouble;

    private bool introuble = false;

    private float timer = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = player.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (introuble)
        {
            BossAttacks();
            introuble = false;
            in_trouble.Play();
        }
        Debug.Log(timer);
    }
    public void BossAttacks()
    {
        player.transform.position = Boss.transform.position;
        StartCoroutine(Timing());
        Vector3 moving = new Vector3(0, 0, -50);
        player.transform.position = window.transform.position;
        rb.AddForce(moving * 50, ForceMode.Impulse);

    }
    private void OnTriggerEnter(Collider other)
    {
       if (other.gameObject.CompareTag("Player"))
       {
            introuble = true;
       }
    }
    IEnumerator Timing()
    {
        yield return new WaitForSeconds(timer);
        timer = 0;
    }
}
