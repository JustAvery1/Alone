using UnityEngine;

public class DocumentInteraction : MonoBehaviour, InteractInterface
{
    public string documentID;

    public void Interact()
    {
        DocumentManager.Instance.OpenDocument(documentID);
    }
}