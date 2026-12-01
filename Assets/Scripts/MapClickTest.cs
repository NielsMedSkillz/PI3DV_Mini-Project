using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum SelectionLevel { None, County, Duchy, Kingdom }

public class MapClickTest : MonoBehaviour
{
    public ProvinceHighlighter highlighter;
    public ProvinceLookup provinceLookup;
    public ProvinceDatabase provinceDatabase;
    public InfoPanelManager infoPanelManager;

    [Tooltip("If the camera is further than this from the clicked point, you click kingdoms")]
    public float kingdomClickDistance = 100f;

    private SelectionLevel level = SelectionLevel.None;
    private Duchy selectedDuchy;
    private Country selectedKingdom;

    private Texture2D ProvinceMap => provinceLookup.ProvinceMap;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ClearSelection();
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        // don't click "through" the info panel onto the map
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        Province province = GetProvinceAt(hit);
        if (province == null)          // water
        {
            ClearSelection();
            return;
        }

        Debug.Log("Click distance: " + hit.distance);   // use this to tune kingdomClickDistance

        bool zoomedOut = hit.distance > kingdomClickDistance;

        if (zoomedOut) HandleZoomedOutClick(province);
        else SelectCounty(province);
    }

    void HandleZoomedOutClick(Province province)
    {
        Duchy duchy = province.duchy;
        Country kingdom = province.GetKingdom();

        // kingdom selected -> click inside it again -> duchy
        if (level == SelectionLevel.Kingdom && kingdom != null && kingdom == selectedKingdom && duchy != null)
        {
            SelectDuchy(duchy);
        }
        // duchy (or a county in it) selected -> click inside it again -> county
        else if ((level == SelectionLevel.Duchy || level == SelectionLevel.County) && duchy != null && duchy == selectedDuchy)
        {
            SelectCounty(province);
        }
        // anything else -> start over at the kingdom
        else if (kingdom != null)
        {
            SelectKingdom(kingdom);
        }
        else
        {
            SelectCounty(province);   // county has no duchy/kingdom set up
        }
    }

    void SelectCounty(Province p)
    {
        level = SelectionLevel.County;
        selectedDuchy = p.duchy;
        selectedKingdom = p.GetKingdom();

        infoPanelManager.ShowCounty(p);
        HighlightProvinces(new List<Province> { p });
    }

    void SelectDuchy(Duchy d)
    {
        level = SelectionLevel.Duchy;
        selectedDuchy = d;
        selectedKingdom = d.kingdom;

        infoPanelManager.ShowDuchy(d);
        HighlightProvinces(provinceDatabase.GetProvincesInDuchy(d));
    }

    void SelectKingdom(Country k)
    {
        level = SelectionLevel.Kingdom;
        selectedDuchy = null;
        selectedKingdom = k;

        infoPanelManager.ShowKingdom(k);
        HighlightProvinces(provinceDatabase.GetProvincesInKingdom(k));
    }

    void ClearSelection()
    {
        level = SelectionLevel.None;
        selectedDuchy = null;
        selectedKingdom = null;

        infoPanelManager.CloseAll();
        highlighter.ClearHighlight();
    }

    void HighlightProvinces(List<Province> list)
    {
        List<Color32> colors = new List<Color32>();
        foreach (Province p in list)
        {
            if (provinceLookup.TryGetColor(p.id, out Color32 c)) colors.Add(c);
        }
        highlighter.Highlight(colors);
    }

    Province GetProvinceAt(RaycastHit hit)
    {
        Vector2 uv = hit.textureCoord;
        int x = Mathf.Clamp(Mathf.FloorToInt(uv.x * ProvinceMap.width), 0, ProvinceMap.width - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt(uv.y * ProvinceMap.height), 0, ProvinceMap.height - 1);

        Color32 pixel = ProvinceMap.GetPixel(x, y);

        if (provinceLookup.TryGetProvinceID(pixel, out int id))
            return provinceDatabase.GetProvinceByID(id);

        return null;
    }
}