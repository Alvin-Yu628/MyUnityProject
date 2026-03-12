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

    public PlayerTask GetTaskByIndex(int index)
    {
        return tasks[index];
    }

    public PlayerTask GetSpecificTask(TaskType type)
    {
        PlayerTask result = null;

        foreach (PlayerTask task in tasks)
        {
            if (task.type == type)
            {
                result = task; 
                break;
            }
        }

        return result;
    }
}