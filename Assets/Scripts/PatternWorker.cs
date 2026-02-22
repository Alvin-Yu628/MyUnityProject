using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PatternWorker : MonoBehaviour
{
    public string[] keyList = {
        "buttonNorth", "buttonEast", "buttonSouth", "buttonWest"
    };

    public List<string> generateKeyPatterns(int size)
    {
        List<string> keyPatterns = new List<string>();
        for (int i = 0; i < size; i++)
        {
            string randomButton = keyList[Random.Range(0, keyList.Length)];
            keyPatterns.Add(randomButton);
        }

        return keyPatterns;
    }
}
