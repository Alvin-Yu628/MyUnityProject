using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PatternWorker : MonoBehaviour
{
    public string[] keyList = {
        "buttonNorth", "buttonEast", "buttonSouth", "buttonWest"
    };

    public string[] keyboardList =
    {
        "H", "J", "K", "L"
    };

    public List<string> generateKeyPatterns(int size, string input)
    {
        Debug.Log(input);
        List<string> keyPatterns = new List<string>();
        for (int i = 0; i < size; i++)
        {
            string randomButton = (input == "Gamepad" ? keyList[Random.Range(0, keyList.Length)] : keyboardList[Random.Range(0, keyboardList.Length)]);
            keyPatterns.Add(randomButton);

        }

        return keyPatterns;
    }
}
