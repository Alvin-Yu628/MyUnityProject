using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Tasks", menuName = "Scriptable Objects/Tasks")]

[Serializable]
public class Tasks : ScriptableObject
{

    [SerializeField]
    public PlayerTask[] tasks;

    public PlayerTask GetRandomTask()
    {
        System.Random random = new System.Random();
        int randomIndex = random.Next(0, tasks.Length);
        return tasks[randomIndex];
    }
}