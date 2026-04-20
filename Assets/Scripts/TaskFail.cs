using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

// Script for grabbing the player for when they fail a task and make them wait until they can do a task again
public class TaskFail : MonoBehaviour
{
    public Rigidbody rb;
    public GameObject Boss;
    public GameObject window;
    public bool introuble = false;

    [SerializeField] private TasksManager tasksManager;

    private float timer = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Boss = GameObject.Find("BossMan");
        window = GameObject.Find("Window");

        if (rb == null) rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (tasksManager == null) tasksManager = GameObject.Find("GameManager").GetComponent<TasksManager>();

        tasksManager.onTaskFailed.AddListener((playerName, playerTask) =>
        {
            if (gameObject.name == playerName)
            {
                BossAttacks();
            }
        }); 
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (introuble)
    //    {
    //        BossAttacks();
    //        introuble = false;
    //    }
    //    if (timer == 0)
    //    {
    //        timer = 5;
    //        fly();

    //    }
    //}

    public void BossAttacks()
    {
        rb.transform.position = Boss.transform.position;
        StartCoroutine(Timing());

    }
    public void fly()
    {
        Vector3 newVector = new Vector3(window.transform.position.x, window.transform.position.y, window.transform.position.z);
        rb.transform.position = newVector;
        Vector3 moving = -window.transform.forward;
        rb.AddForce(moving * 15, ForceMode.Impulse);
    }

    IEnumerator Timing()
    {
        yield return new WaitForSeconds(timer);
        fly();
        tasksManager.finishPunishPlayer.Invoke(gameObject.name);
        //timer = 0;
    }
}
