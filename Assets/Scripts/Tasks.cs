using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Tasks", menuName = "Scriptable Objects/Tasks")]
[Serializable]
public class PlayerTask
{
    public string title;
    [TextArea(3, 10)]
    public string description;
    public int type;
    public int timeToComplete;
    public bool isCompleted;
    public float taskSetAt;
}

[Serializable]
public class Tasks : ScriptableObject
{

    [SerializeField]
    public PlayerTask[] tasks;
    public enum TaskType
    {
        MakeCoffee = 1,
        Computer = 2,
        BringPaper = 3
    }

    public PlayerTask GetRandomTask()
    {
        System.Random random = new System.Random();
        int randomIndex = random.Next(0, tasks.Length);
        return tasks[randomIndex];
    }
}