using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Pattern", menuName = "Scriptable Objects/Pattern")]

public class TaskContent
{
    public string Recipient;
    public string Title;
    public string EmailContent;
    public string RecipientEmail;
    public string SenderName;
}
public class ControlPattern
{
    public string[] keybinds;
    public int[] waits;
}

[Serializable]
public class Pattern : ScriptableObject
{
    [SerializeField]
    public TaskContent taskContent;
    [SerializeField]
    public ControlPattern controlPT;
}
