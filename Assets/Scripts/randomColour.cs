using System.Collections;
using UnityEngine;

public class randomColour : MonoBehaviour
{
    public Light Light;
    bool change = false;

    // Update is called once per frame
    void Start()
    {
        change = true;
    }

    void Update()
    {
        if (change)
        {
            change = false;
            StartCoroutine(ColorChange());
        }
    }
    IEnumerator ColorChange()
    { 
        yield return new WaitForSeconds(0.5f);
        Light.color = new Color32(System.Convert.ToByte(Random.Range(0, 255)), System.Convert.ToByte(Random.Range(0, 255)), System.Convert.ToByte(Random.Range(0, 255)), 255);
        change = true;
    }
}
