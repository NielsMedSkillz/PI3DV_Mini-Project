using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MapLabelManager : MonoBehaviour
{
    [SerializeField] private ProvinceLookup provinceLookup;
    [SerializeField] private ProvinceDatabase provinceDatabase;

    [Header("Look")]
    [SerializeField] private float kingdomFontSize = 200f;
    [SerializeField] private float duchyFontSize = 120f;
    [SerializeField] private float countyFontSize = 60f;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private float heightAboveMap = 1f;

    [Header("Tick these if the labels end up in the wrong place (mirrored)")]
    [SerializeField] private bool flipX = false;
    [SerializeField] private bool flipY = false;

    private GameObject kingdomLabels, duchyLabels, countyLabels;

    // for each province: the sum of its pixel positions and how many pixels it has
    private class PixelSum { public long x, y, count; }
    private Dictionary<int, PixelSum> sums = new Dictionary<int, PixelSum>();
    private int mapWidth, mapHeight;

    void Start()
    {
        CountPixels();

        kingdomLabels = new GameObject("Kingdom Labels");
        duchyLabels = new GameObject("Duchy Labels");
        countyLabels = new GameObject("County Labels");
        kingdomLabels.transform.SetParent(transform, false);
        duchyLabels.transform.SetParent(transform, false);
        countyLabels.transform.SetParent(transform, false);

        List<Duchy> duchies = new List<Duchy>();
        List<Country> kingdoms = new List<Country>();

        // county labels, and collect the duchies and kingdoms at the same time
        foreach (Province p in provinceDatabase.provinces)
        {
            CreateLabel(p.provinceName, new List<Province> { p }, countyFontSize, countyLabels.transform);

            if (p.duchy != null && !duchies.Contains(p.duchy)) duchies.Add(p.duchy);
            Country k = p.GetKingdom();
            if (k != null && !kingdoms.Contains(k)) kingdoms.Add(k);
        }

        foreach (Duchy d in duchies)
            CreateLabel(d.duchyName, provinceDatabase.GetProvincesInDuchy(d), duchyFontSize, duchyLabels.transform);

        foreach (Country k in kingdoms)
            CreateLabel(k.countryName, provinceDatabase.GetProvincesInKingdom(k), kingdomFontSize, kingdomLabels.transform);

        ShowLevel(SelectionLevel.None);
    }

    public void ShowLevel(SelectionLevel level)
    {
        if (kingdomLabels == null) return;   // not built yet

        kingdomLabels.SetActive(level == SelectionLevel.Kingdom || level == SelectionLevel.None);
        duchyLabels.SetActive(level == SelectionLevel.Duchy);
        countyLabels.SetActive(level == SelectionLevel.County);
    }

    void CountPixels()
    {
        Texture2D map = provinceLookup.ProvinceMap;
        mapWidth = map.width;
        mapHeight = map.height;
        Color32[] pixels = map.GetPixels32();

        // remember color -> province id so we only look each color up once
        Dictionary<int, int> idCache = new Dictionary<int, int>();

        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 c = pixels[i];
            int key = (c.r << 16) | (c.g << 8) | c.b;

            if (!idCache.TryGetValue(key, out int id))
            {
                id = provinceLookup.TryGetProvinceID(c, out int found) ? found : -1;
                idCache[key] = id;
            }
            if (id < 0) continue;   // water / unknown

            if (!sums.TryGetValue(id, out PixelSum s))
            {
                s = new PixelSum();
                sums[id] = s;
            }
            s.x += i % mapWidth;
            s.y += i / mapWidth;
            s.count++;
        }
    }

    void CreateLabel(string text, List<Province> area, float fontSize, Transform parent)
    {
        // middle of the area in pixels
        long sx = 0, sy = 0, n = 0;
        foreach (Province p in area)
        {
            if (sums.TryGetValue(p.id, out PixelSum s)) { sx += s.x; sy += s.y; n += s.count; }
        }
        if (n == 0) return;

        // pixels -> 0..1 -> world position on the map
        float u = (sx / (float)n + 0.5f) / mapWidth;
        float v = (sy / (float)n + 0.5f) / mapHeight;
        if (flipX) u = 1f - u;
        if (flipY) v = 1f - v;

        Bounds b = provinceLookup.GetComponent<Renderer>().bounds;
        Vector3 pos = new Vector3(b.min.x + u * b.size.x, b.max.y + 50f, b.min.z + v * b.size.z);

        // find the ground height under the label
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 1000f)) pos.y = hit.point.y;
        else pos.y = b.max.y;
        pos.y += heightAboveMap;

        GameObject go = new GameObject("Label " + text);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // lie flat on the map

        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = textColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.rectTransform.sizeDelta = new Vector2(1000f, 200f);   // wide box so names don't wrap
    }
}