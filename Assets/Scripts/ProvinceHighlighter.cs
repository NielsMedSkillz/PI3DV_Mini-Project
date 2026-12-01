using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ProvinceHighlighter : MonoBehaviour
{
    [SerializeField] private ProvinceLookup provinceLookup;
    [SerializeField] private DecalProjector projector;
    [SerializeField] private Color32 borderColor = new Color32(255, 255, 255, 255);
    [SerializeField] private int borderThickness = 2;

    [SerializeField] private Color32 siblingBorderColor = new Color32(255, 255, 255, 110);

    [SerializeField] private int siblingBorderThickness = 1;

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

        ClearHighlight();
    }

    public void ClearHighlight()
    {
        overlay.SetPixels32(new Color32[w * h]);
        overlay.Apply();
    }

    // one county
    public void Highlight(Color32 color)
    {
        Highlight(new List<Color32> { color });
    }

    // several counties outlined as one area (a duchy or kingdom)
    public void Highlight(List<Color32> colors)
    {
        HashSet<int> selected = new HashSet<int>();
        foreach (Color32 c in colors) selected.Add(Key(c));

        Color32[] result = new Color32[w * h];
        int t = borderThickness;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (!selected.Contains(Key(mapPixels[y * w + x]))) continue;

                if (!selected.Contains(Key(Get(x - t, y))) ||
                    !selected.Contains(Key(Get(x + t, y))) ||
                    !selected.Contains(Key(Get(x, y - t))) ||
                    !selected.Contains(Key(Get(x, y + t))))
                {
                    result[y * w + x] = borderColor;
                }
            }
        }

        overlay.SetPixels32(result);
        overlay.Apply();
    }

    // Draws an outline around each group. The group at selectedIndex gets the strong border,
// the rest get the dimmer sibling border.
    public void HighlightGroups(List<List<Color32>> groups, int selectedIndex)
    {
        // which group each province color belongs to
        Dictionary<int, int> groupOf = new Dictionary<int, int>();
        for (int g = 0; g < groups.Count; g++)
        {
            foreach (Color32 c in groups[g]) groupOf[Key(c)] = g;
        }

        Color32[] result = new Color32[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (!groupOf.TryGetValue(Key(mapPixels[y * w + x]), out int g)) continue;

                bool selected = g == selectedIndex;
                int t = selected ? borderThickness : siblingBorderThickness;

                // border pixel = a nearby pixel belongs to a different group (or none)
                if (GroupAt(x - t, y, groupOf) != g ||
                    GroupAt(x + t, y, groupOf) != g ||
                    GroupAt(x, y - t, groupOf) != g ||
                    GroupAt(x, y + t, groupOf) != g)
                {
                    result[y * w + x] = selected ? borderColor : siblingBorderColor;
                }
            }
        }

        overlay.SetPixels32(result);
        overlay.Apply();
    }

    int GroupAt(int x, int y, Dictionary<int, int> groupOf)
    {
        return groupOf.TryGetValue(Key(Get(x, y)), out int g) ? g : -1;
    }

    Color32 Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return new Color32(0, 0, 0, 0);
        return mapPixels[y * w + x];
    }

    static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;


    
}