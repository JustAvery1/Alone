using UnityEngine;

[System.Serializable]
public class Document
{
    public string documentID;
    public string title;

    [TextArea(10, 30)]
    public string content;

    public string objectiveID;
    public int progressAmount = 1;

    [HideInInspector]
    public bool hasBeenRead = false;
}