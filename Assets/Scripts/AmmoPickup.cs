using UnityEngine;

public class AmmoPickup : MonoBehaviour, InteractInterface
{
    [SerializeField] private int ammoAmount = 24;
    [SerializeField] private Gun gun;

    public void Interact()
    {
        if (gun == null)
            return;

        int ammoAdded = gun.AddAmmo(ammoAmount);

        ammoAmount -= ammoAdded;

        if (ammoAmount <= 0)
        {
            Destroy(gameObject);
        }
    }
}