using System.Collections.Generic;
using UnityEngine;

public class ProvinceLookup : MonoBehaviour
{
    private Dictionary<Color32, int> provinces;

    void Awake()
    {
        provinces = new Dictionary<Color32, int>()
        {
            { new Color32(0, 255, 0, 255), 0 },
            { new Color32(255, 0, 0, 255), 1 },
            { new Color32(0, 0, 255, 255), 2 },
            { new Color32(178, 0, 255, 255), 3 },
            { new Color32(0, 38, 255, 255), 4 },
            { new Color32(0, 255, 255, 255), 5 },
            { new Color32(255, 255, 0, 255), 6 },
            { new Color32(255, 0, 255, 255), 7 },
        };
    }

    public bool TryGetProvinceID(Color32 color, out int provinceID)
    {
        return provinces.TryGetValue(color, out provinceID);
    }
}