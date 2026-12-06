using UnityEngine;

public class PortalAnimation : MonoBehaviour
{
    [SerializeField] private Renderer portalRenderer;

    [Range(0f, 1f)] public float targetOpening = 1f;
    [Range(0f, 1f)] public float targetInstability = 0.35f;
    [Min(0f)] public float transitionSpeed = 0.5f;

    private MaterialPropertyBlock properties;
    private float opening, instability;

    private static readonly int Opening =
        Shader.PropertyToID("_Opening");

    private static readonly int Instability =
        Shader.PropertyToID("_Instability");

    private void Awake()
    {
        Initialize();

        opening = targetOpening;
        instability = targetInstability;
    }

    private void Initialize()
    {
        if (portalRenderer == null)
            portalRenderer = GetComponentInChildren<Renderer>();

        if (properties == null)
            properties = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (properties == null || portalRenderer == null)
            Initialize();

        if (portalRenderer == null)
            return;

        opening = Mathf.MoveTowards(
            opening,
            targetOpening,
            transitionSpeed * Time.deltaTime
        );

        instability = Mathf.MoveTowards(
            instability,
            targetInstability,
            transitionSpeed * Time.deltaTime
        );

        portalRenderer.GetPropertyBlock(properties);

        properties.SetFloat(Opening, opening);
        properties.SetFloat(Instability, instability);

        portalRenderer.SetPropertyBlock(properties);
    }

    public void OpenPortal()
    {
        targetOpening = 1f;
    }

    public void ClosePortal()
    {
        targetOpening = 0f;
    }

    public void DestabilizePortal()
    {
        targetInstability = 1f;
    }
}