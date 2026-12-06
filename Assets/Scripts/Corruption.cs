using UnityEngine;

public class PortalCorruption : MonoBehaviour
{
    public Material veinMaterial;
    public LayerMask groundLayer;

    public int mainVeins = 12;
    public int segments = 25;

    public float spreadDistance = 30f;
    public float veinWidth = 0.15f;
    public float randomness = 0.6f;
    public float groundOffset = 0.05f;

    [Range(0f, 1f)]
    public float branchChance = 0.2f;

    private void Start()
    {
        for (int i = 0; i < mainVeins; i++)
        {
            float angle = i * Mathf.PI * 2f / mainVeins;

            Vector3 direction = new Vector3(
                Mathf.Cos(angle), 0, Mathf.Sin(angle)
            );

            CreateVein(transform.position, direction, spreadDistance, veinWidth, segments, true);
        }
    }

    private void CreateVein(
        Vector3 start,
        Vector3 direction,
        float length,
        float width,
        int pointCount,
        bool canBranch)
    {
        GameObject vein = new GameObject("Corruption Vein");
        vein.transform.SetParent(transform);

        LineRenderer line = vein.AddComponent<LineRenderer>();

        line.material = veinMaterial;
        line.positionCount = pointCount;
        line.startWidth = width;
        line.endWidth = 0.01f;
        line.useWorldSpace = true;

        line.numCornerVertices = 2;

        line.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        line.receiveShadows = false;

        Vector3 current = start;
        float step = length / (pointCount - 1);

        for (int i = 0; i < pointCount; i++)
        {
            if (i > 0)
            {
                Vector3 variation = new Vector3(
                    Random.Range(-randomness, randomness),
                    0,
                    Random.Range(-randomness, randomness)
                );

                current += (direction + variation).normalized * step;
            }

            if (Physics.Raycast(
                current + Vector3.up * 100f,
                Vector3.down,
                out RaycastHit hit,
                200f,
                groundLayer))
            {
                current.y = hit.point.y + groundOffset;
            }

            line.SetPosition(i, current);

            if (canBranch && i > 2 && i < pointCount - 1)
            {
                if (Random.value < branchChance)
                {
                    Vector3 branchDirection =
                        Quaternion.Euler(
                            0,
                            Random.Range(-80f, 80f),
                            0
                        ) * direction;

                    CreateVein(
                        current,
                        branchDirection,
                        length * Random.Range(0.15f, 0.4f),
                        width * 0.45f,
                        8,
                        false
                    );
                }
            }
        }
    }
}