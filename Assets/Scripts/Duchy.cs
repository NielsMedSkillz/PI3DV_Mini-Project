using UnityEngine;

[CreateAssetMenu(fileName = "New Duchy", menuName = "Grand Strategy/Duchy")]
public class Duchy : ScriptableObject
{
    public string duchyName;
    public Color mapColor;
    public Country kingdom;   // which kingdom territory this duchy is part of
}