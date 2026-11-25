using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ProvinceColorMapping
{
    [HideInInspector]
    public Color32 color;

    public int provinceID;
}

public class ProvinceLookup : MonoBehaviour
{
    [SerializeField]
    private List<ProvinceColorMapping> colorMappings = new List<ProvinceColorMapping>();

    private Dictionary<Color32, int> provinces;

    [SerializeField] private Texture2D provinceMap;   // drag your flat color map here
    public Texture2D ProvinceMap => provinceMap;

    void Awake()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        provinces = new Dictionary<Color32, int>();

        foreach (ProvinceColorMapping mapping in colorMappings)
        {
            if (provinces.ContainsKey(mapping.color))
            {
                Debug.LogError(
                    "Duplicate province color found: " + mapping.color,
                    this
                );

                continue;
            }

            provinces.Add(mapping.color, mapping.provinceID);
        }
    }

    public bool TryGetProvinceID(Color32 color, out int provinceID)
    {
        return provinces.TryGetValue(color, out provinceID);
    }
}