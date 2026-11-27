using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CountryMapPainter : MonoBehaviour
{
    [SerializeField] private ProvinceLookup provinceLookup;
    [SerializeField] private ProvinceDatabase provinceDatabase;
    [SerializeField] private DecalProjector projector;
    [SerializeField, Range(0f, 1f)] private float opacity = 0.5f;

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

        Material mat = new Material(projector.material);
        mat.mainTexture = overlay;
        projector.material = mat;

        Bounds b = provinceLookup.GetComponent<Renderer>().bounds;
        projector.transform.position = new Vector3(b.center.x, projector.transform.position.y, b.center.z);
        projector.size = new Vector3(b.size.x, b.size.z, projector.size.z);

        Refresh();
    }

    // Call this again whenever a province changes owner
    public void Refresh()
    {
        Color32[] result = new Color32[w * h];
        byte alpha = (byte)(opacity * 255f);

        // work out each province color only once, not once per pixel
        Dictionary<int, Color32> cache = new Dictionary<int, Color32>();

        for (int i = 0; i < mapPixels.Length; i++)
        {
            Color32 p = mapPixels[i];
            int key = (p.r << 16) | (p.g << 8) | p.b;

            if (!cache.TryGetValue(key, out Color32 c))
            {
                c = new Color32(0, 0, 0, 0);

                if (provinceLookup.TryGetProvinceID(p, out int id))
                {
                    Province province = provinceDatabase.GetProvinceByID(id);
                    if (province != null && province.owner != null)
                    {
                        Color32 mc = province.owner.mapColor;
                        c = new Color32(mc.r, mc.g, mc.b, alpha);
                    }
                }
                cache[key] = c;
            }

            result[i] = c;
        }

        overlay.SetPixels32(result);
        overlay.Apply();
    }
}