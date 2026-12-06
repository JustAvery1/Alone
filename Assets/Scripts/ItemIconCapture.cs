using UnityEngine;
using System.IO;

public class ItemIconCapture : MonoBehaviour
{
    public int resolution = 512;
    public string fileName = "FlashlightIcon";

    [ContextMenu("Capture Icon")]
    public void CaptureIcon()
    {
        Camera cam = GetComponent<Camera>();

        RenderTexture rt = new RenderTexture(
            resolution, resolution, 24,
            RenderTextureFormat.ARGB32
        );

        RenderTexture previousTarget = cam.targetTexture;
        RenderTexture previousActive = RenderTexture.active;

        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;

        Texture2D image = new Texture2D(
            resolution, resolution,
            TextureFormat.RGBA32, false
        );

        image.ReadPixels(
            new Rect(0, 0, resolution, resolution),
            0, 0
        );

        image.Apply();

        byte[] png = image.EncodeToPNG();

        File.WriteAllBytes(
            Application.dataPath + "/" + fileName + ".png",
            png
        );

        cam.targetTexture = previousTarget;
        RenderTexture.active = previousActive;

        DestroyImmediate(rt);
        DestroyImmediate(image);

        #if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
        #endif

        Debug.Log("Icon saved: " + fileName);
    }
}