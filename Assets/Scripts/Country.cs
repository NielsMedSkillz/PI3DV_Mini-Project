using UnityEngine;

[CreateAssetMenu(fileName = "New Country", menuName = "Grand Strategy/Country")]
public class Country : ScriptableObject
{
    public string countryName;
    public Color mapColor;
    public string rulerName = "Unknown";
}