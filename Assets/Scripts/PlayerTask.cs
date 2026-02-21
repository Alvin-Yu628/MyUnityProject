using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerTask", menuName = "Scriptable Objects/PlayerTask")]

public class PlayerTask: ScriptableObject
{
    public string title;
    [TextArea(3, 10)]
    public string description;
    [SerializeField]
    public TaskType type;
    public int timeToComplete;
    public bool isCompleted;
    public float taskSetAt;
    
}