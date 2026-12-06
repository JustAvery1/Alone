using UnityEngine;

public class FogZone : MonoBehaviour
{
    public float reducedFogDensity = 0.005f;
    public float transitionSpeed = 2f;

    private float originalFogDensity;
    private float targetFogDensity;

    private void Start()
    {
        originalFogDensity = RenderSettings.fogDensity;
        targetFogDensity = originalFogDensity;
    }

    private void Update()
    {
        RenderSettings.fogDensity = Mathf.Lerp(
            RenderSettings.fogDensity,
            targetFogDensity,
            Time.deltaTime * transitionSpeed
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.gameObject.name);

        if (other.CompareTag("Player"))
        {
            targetFogDensity = reducedFogDensity;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetFogDensity = originalFogDensity;
        }
    }
}