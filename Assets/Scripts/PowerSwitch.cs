using UnityEngine;
using UnityEngine.Events;

public class PowerSwitch : MonoBehaviour
{
    [SerializeField] private FloodlightManager floodlightManager;

    [Header("Audio")]
    [SerializeField] private AudioSource lightsOn;

    public UnityEvent onPowerRestored;
    private bool activated = false;

    public void Activate()
    {
        if (activated)
            return;

        floodlightManager.TurnOn();

        if (lightsOn != null)
        {
            lightsOn.Play();
        }

        activated = true;

        onPowerRestored?.Invoke();
    }

    public void ActivateNoInvoke()
    {
        floodlightManager.TurnOn();
        activated = true;
    }

    public bool IsActivated()
    {
        return activated;
    }
}