using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Objective
{
    public string objectiveID;
    public string title;

    [TextArea]
    public string description;

    public int requiredAmount = 1;

    [HideInInspector]
    public int currentAmount = 0;

    public UnityEvent onObjectiveCompleted;
}