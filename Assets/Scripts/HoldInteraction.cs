using UnityEngine;
using UnityEngine.Events;

public class HoldInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public string interactionPrompt = "Hold E to access laptop";
    public string progressMessage = "Turning on power";
    public float interactionDuration = 5f;

    [Header("Objective Settings")]
    public string objectiveID;
    public int progressAmount = 1;

    [Header("Audio")]
    [SerializeField] private AudioSource interactionAudio;

    public UnityEvent onInteractionCompleted;

    private bool isCompleted = false;

    public bool IsCompleted()
    {
        return isCompleted;
    }

    public void CompleteInteraction()
    {
        if (isCompleted)
            return;

        StopInteractionSound();

        if (ObjectiveManager.Instance == null)
            return;

        bool accepted = ObjectiveManager.Instance.AddProgress(
            objectiveID, progressAmount
        );

        if (accepted)
        {
            isCompleted = true;

            onInteractionCompleted?.Invoke();
        }
    }

    public void StartInteractionSound()
    {
        if (interactionAudio != null && !interactionAudio.isPlaying)
        {
            interactionAudio.Play();
        }
    }

    public void StopInteractionSound()
    {
        if (interactionAudio != null)
        {
            interactionAudio.Stop();
        }
    }
}