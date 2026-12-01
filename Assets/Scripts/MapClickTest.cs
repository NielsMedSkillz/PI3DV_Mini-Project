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
    public MapLabelManager labelManager; 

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

        if (level == SelectionLevel.None) UpdateIdleLabels();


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

        // county has no duchy/kingdom set up -> just select the county
        if (kingdom == null)
        {
            SelectCounty(province);
            return;
        }

        // clicked outside the current kingdom (or nothing selected) -> start at the kingdom
        if (kingdom != selectedKingdom)
        {
            SelectKingdom(kingdom);
            return;
        }

        // clicked inside the current kingdom -> stay at the same level or go one deeper
        switch (level)
        {
            case SelectionLevel.Kingdom:
                if (duchy != null) SelectDuchy(duchy);
                else SelectCounty(province);
                break;

            case SelectionLevel.Duchy:
                if (duchy != null && duchy != selectedDuchy) SelectDuchy(duchy);   // switch to another duchy
                else SelectCounty(province);                                        // same duchy again -> county
                break;

            case SelectionLevel.County:
                if (duchy == selectedDuchy) SelectCounty(province);   // another county in the same duchy
                else SelectKingdom(kingdom);                           // left the duchy -> back to kingdom
                break;

            default:
                SelectKingdom(kingdom);
                break;
        }
    }
    void SelectCounty(Province p)
    {
        level = SelectionLevel.County;
        labelManager.ShowLevel(level);
        selectedDuchy = p.duchy;
        selectedKingdom = p.GetKingdom();

        infoPanelManager.ShowCounty(p);

        // all counties in the same duchy, each as its own group
        List<Province> siblings = p.duchy != null
            ? provinceDatabase.GetProvincesInDuchy(p.duchy)
            : new List<Province> { p };

        List<List<Color32>> groups = new List<List<Color32>>();
        int selectedIndex = 0;

        for (int i = 0; i < siblings.Count; i++)
        {
            groups.Add(ColorsOf(new List<Province> { siblings[i] }));
            if (siblings[i] == p) selectedIndex = i;
        }

        highlighter.HighlightGroups(groups, selectedIndex);
    }

    void SelectDuchy(Duchy d)
    {
        level = SelectionLevel.Duchy;
        labelManager.ShowLevel(level);
        selectedDuchy = d;
        selectedKingdom = d.kingdom;

        infoPanelManager.ShowDuchy(d);

        // all duchies in the same kingdom, each as its own group
        List<Duchy> siblings = d.kingdom != null
            ? provinceDatabase.GetDuchiesInKingdom(d.kingdom)
            : new List<Duchy> { d };

        List<List<Color32>> groups = new List<List<Color32>>();
        int selectedIndex = 0;

        for (int i = 0; i < siblings.Count; i++)
        {
            groups.Add(ColorsOf(provinceDatabase.GetProvincesInDuchy(siblings[i])));
            if (siblings[i] == d) selectedIndex = i;
        }

        highlighter.HighlightGroups(groups, selectedIndex);
    }

    void SelectKingdom(Country k)
    {
        level = SelectionLevel.Kingdom;
        labelManager.ShowLevel(level);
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
        UpdateIdleLabels();
    }

    // when nothing is selected, show names based on how far you're zoomed
    void UpdateIdleLabels()
    {
        Ray centerRay = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(centerRay, out RaycastHit hit)) return;   // looking at nothing: keep current labels

        bool zoomedOut = hit.distance > kingdomClickDistance;
        labelManager.ShowLevel(zoomedOut ? SelectionLevel.Kingdom : SelectionLevel.County);
    }

    void HighlightProvinces(List<Province> list)
    {
        highlighter.Highlight(ColorsOf(list));
    }

    List<Color32> ColorsOf(List<Province> list)
    {
        List<Color32> colors = new List<Color32>();
        foreach (Province p in list)
        {
            if (provinceLookup.TryGetColor(p.id, out Color32 c)) colors.Add(c);
        }
        return colors;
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