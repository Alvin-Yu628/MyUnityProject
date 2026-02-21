using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PatternWorker : MonoBehaviour
{
    public GamepadButton[] buttonPool = {
        GamepadButton.South,
        GamepadButton.West,
        GamepadButton.East,
        GamepadButton.North,
    };

    public GamepadButton[] generateKeyPatterns(int size)
    {
        GamepadButton[] keyPatterns = new GamepadButton[size];
        for (int i = 0; i < size; i++)
        {
            GamepadButton randomButton = buttonPool[Random.Range(0, buttonPool.Length)];
            keyPatterns.Append(randomButton);
        }

        return keyPatterns;
    }
}
