
using UnityEngine;

public class TriangleCounter : MonoBehaviour
{
    void Start()
    {
        int totalTriangles = 0;

        foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>())
        {
            if (filter.sharedMesh != null)
            {
                totalTriangles += filter.sharedMesh.triangles.Length / 3;
            }
        }

        Debug.Log($"Fence Triangle Count: {totalTriangles}");
    }
}
