using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using System;
using UnityEngine.Events;

public class Tutorial : MonoBehaviour
{
    public UnityEvent nextStep = new UnityEvent();
    public Canvas tutorial;
    [SerializeField]
    public GameObject[] objs = { };
    public GameObject[] circles = { };
    public int index = 0;
    public GameObject lastObject;

    [SerializeField] private TasksManager TasksManagerTutorial;

    public void SlideChange(GameObject obj)
    {
        if (lastObject != null) lastObject.SetActive(false);

        obj.SetActive(true);
        lastObject = obj;
    }


    public void stepOne()
    {
        Debug.Log("Enabled step one");
        if (Input.GetKeyDown("w") /* || Input.GetKeyDown("a") || Input.GetKeyDown("s") || Input.GetKeyDown("d")) */ )
        {
            Debug.Log("Pressed button");
            nextStep.Invoke();
        }
    }

    private void setCircle(bool vis)
    {
        for (int i = 0; i < circles.Length; i++)
        {
            var circle = circles[i];

            circle.SetActive(vis);
        }
    }

    IEnumerator waitFor()
    {
       if (index < objs.Length-1)
        {
            index++;
            lastObject = objs[index - 1];
            Debug.Log(lastObject);
            Debug.Log(objs[index]);
            SlideChange(objs[index]);
            yield return new WaitForSeconds(3);
            nextStep.Invoke();

        }
    }

    IEnumerator loopCircle()
    {
        for (int i = 1; i < 4; i++)
        {
            setCircle(true);
            yield return new WaitForSeconds(0.5f);
            setCircle(false);
            yield return new WaitForSeconds(0.5f);
            setCircle(true);
            yield return new WaitForSeconds(0.5f);
            setCircle(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    //IEnumerator DelayStepOne()
    //{


    //    oneComplete = true;
    //    one.SetActive(false);
    //    two.SetActive(true);
    //}

    //public void stepTwo()
    //{
    //    Debug.Log("Enabled step two");
    //    StartCoroutine(DelayStepTwo());
    //}

    //IEnumerator DelayStepTwo()
    //{
    //    yield return new WaitForSeconds(5);

    //    twoComplete = true;
    //    two.SetActive(false);
    //    three.SetActive(true);
    //}
    //public void StepThree()
    //{
    //    Debug.Log("Enabled Step three");
    //    StartCoroutine(DelayStepThree());
    //}

    //IEnumerator DelayStepThree()
    //{
    //    yield return new WaitForSeconds(1);

    //    threeComplete = true;
    //    three.SetActive(false);
    //    four.SetActive(true);
    //}

    //public void StepFour()
    //{
    //    Debug.Log("Enabled Step Four");
    //}
    void Start()
    {
        
        SlideChange(objs[index]);

        nextStep.AddListener(() =>
        {
            if (index < 2) StartCoroutine(waitFor());
        });

        TasksManagerTutorial.onTaskAssigned.AddListener((playerName, task) =>
        {
            if (index <= 3) StartCoroutine(waitFor());
            StartCoroutine(loopCircle());
        });
    }


    void Update()
    {
        if (index == 0)
        {
            stepOne();
        } else if (index == 3)
        {
            TasksManagerTutorial.readyPlayers.Invoke();
        }
    }
}

