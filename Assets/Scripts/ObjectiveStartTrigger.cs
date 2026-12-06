using UnityEngine;

public class ObjectiveStartTrigger : MonoBehaviour
{
    private bool activated = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (activated)
            return;

        if (ObjectiveManager.Instance == null)
            return;

        ObjectiveManager.Instance.StartObjectives();

        activated = true;

        Collider[] colliders = GetComponents<Collider>();

        foreach (Collider col in colliders)
        {
            if (col.isTrigger)
                col.enabled = false;
        }
    }
}