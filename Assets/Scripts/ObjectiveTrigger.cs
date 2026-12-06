using UnityEngine;

public class ObjectiveTrigger : MonoBehaviour
{
    public string objectiveIDToComplete;
    public int progressAmount = 1;

    private bool activated = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (activated)
            return;

        if (ObjectiveManager.Instance == null)
            return;

        bool accepted = ObjectiveManager.Instance.AddProgress(objectiveIDToComplete, progressAmount);

        if (accepted)
        {
            activated = true;

            Collider[] colliders = GetComponents<Collider>();

            foreach (Collider col in colliders)
            {
                if (col.isTrigger)
                    col.enabled = false;
            }
        }
    }
}