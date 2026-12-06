using UnityEngine;

public class ItemPickup : MonoBehaviour, InteractInterface
{
    public int itemIndex;

    public void Interact()
    {
        if (HotbarManager.Instance.AddItem(itemIndex))
        {
            Destroy(gameObject);
        }
    }
}