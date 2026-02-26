using UnityEngine;
using UnityEngine.UIElements;

public class Tutorial : MonoBehaviour
{
    public Canvas tutorial;
    public GameObject one;
    public GameObject two;

    void Start()
    {
        stepOne();
    }

    public void stepOne()
    {
        Debug.Log("Enabled step one");
        if (Input.GetKeyDown("w") /* || Input.GetKeyDown("a") || Input.GetKeyDown("s") || Input.GetKeyDown("d")) */ )
        {
            Debug.Log("Pressed button");
            //WaitForSeconds(3);
            one.SetActive(false);
            two.SetActive(false);
            stepTwo();
        }
    }

    public void stepTwo()
    {
        Debug.Log("Enabled step two");
    }
}

