using UnityEngine;

using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ProvinceHighlighter : MonoBehaviour
{
    [SerializeField] private ProvinceLookup provinceLookup;
    [SerializeField] private DecalProjector projector;
    [SerializeField] private Color32 borderColor = new Color32(255, 255, 255, 255);
    [SerializeField] private int borderThickness = 2;

    private Texture2D overlay;
    private Color32[] mapPixels;
    private int w, h;

    void Start()
    {
        Texture2D map = provinceLookup.ProvinceMap;
        w = map.width;
        h = map.height;
        mapPixels = map.GetPixels32();

        overlay = new Texture2D(w, h, TextureFormat.RGBA32, false);
        overlay.filterMode = FilterMode.Point;

        // copy the material so we don't edit the asset itself
        Material mat = new Material(projector.material);
        mat.mainTexture = overlay;
        projector.material = mat;

        // fit the projector to the map area
        Bounds b = provinceLookup.GetComponent<Renderer>().bounds;
        projector.transform.position = new Vector3(b.center.x, projector.transform.position.y, b.center.z);
        projector.size = new Vector3(b.size.x, b.size.z, projector.size.z);

        ClearHighlight();
    }

    public void ClearHighlight()
    {
        overlay.SetPixels32(new Color32[w * h]);   // all transparent
        overlay.Apply();
    }

    public void Highlight(Color32 color)
    {
        Color32[] result = new Color32[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (!Same(mapPixels[y * w + x], color)) continue;

                // border pixel = a pixel a few steps away is a different color
                if (!Same(Get(x - borderThickness, y), color) ||
                    !Same(Get(x + borderThickness, y), color) ||
                    !Same(Get(x, y - borderThickness), color) ||
                    !Same(Get(x, y + borderThickness), color))
                {
                    result[y * w + x] = borderColor;
                }
            }
        }

        overlay.SetPixels32(result);
        overlay.Apply();
    }

    Color32 Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return new Color32(0, 0, 0, 0);
        return mapPixels[y * w + x];
    }

    static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b;
}