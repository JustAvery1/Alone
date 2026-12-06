using UnityEngine;

public class FloodlightManager : MonoBehaviour
{
    private Light[] floodlights;

    [SerializeField] private bool startEnabled = false;

    private void Awake()
    {
        floodlights = GetComponentsInChildren<Light>(true);

        SetFloodlights(startEnabled);
    }

    public void SetFloodlights(bool enabled)
    {
        foreach (Light light in floodlights)
        {
            if (light.type == LightType.Spot)
            {
                light.enabled = enabled;
            }
        }
    }

    public void TurnOn()
    {
        SetFloodlights(true);
    }

    public void TurnOff()
    {
        SetFloodlights(false);
    }
}