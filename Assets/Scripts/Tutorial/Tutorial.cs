using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

public class Tutorial : MonoBehaviour
{
    public Canvas tutorial;
    public GameObject one;
    public GameObject two;
    public GameObject three;
    public GameObject four;
    public bool oneComplete = false;
    public bool twoComplete = false;
    public bool threeComplete = false;
    public bool fourComplete = false;

    void Update()
    {
        if (!oneComplete)
        {
            stepOne();
        }
        if (!twoComplete && oneComplete)
        {
            stepTwo();
        }
        if (!threeComplete && twoComplete)
        {
            StepThree();
        }
        if (!fourComplete && threeComplete)
        {
            StepFour();
        }
    }
    public void stepOne()
    {
        Debug.Log("Enabled step one");
        if (Input.GetKeyDown("w") /* || Input.GetKeyDown("a") || Input.GetKeyDown("s") || Input.GetKeyDown("d")) */ )
        {
            Debug.Log("Pressed button");
            StartCoroutine(DelayStepOne());
        }
    }
    IEnumerator DelayStepOne()
    {
        yield return new WaitForSeconds(3);

        oneComplete = true;
        one.SetActive(false);
        two.SetActive(true);
    }

    public void stepTwo()
    {
        Debug.Log("Enabled step two");
        StartCoroutine(DelayStepTwo());
    }

    IEnumerator DelayStepTwo()
    {
        yield return new WaitForSeconds(5);

        twoComplete = true;
        two.SetActive(false);
        three.SetActive(true);
    }
    public void StepThree()
    {
        Debug.Log("Enabled Step three");
        StartCoroutine(DelayStepThree());
    }

    IEnumerator DelayStepThree()
    {
        yield return new WaitForSeconds(1);

        threeComplete = true;
        three.SetActive(false);
        four.SetActive(true);
    }

    public void StepFour()
    {
        Debug.Log("Enabled Step Four");
    }
}

