using UnityEngine;

[System.Serializable]
public class Province
{
    public int id;
    public string provinceName;
    public Country owner;    // who actually owns this county right now
    public Duchy duchy;      // which duchy the county belongs to
    public Color mapColor;   // county color (leave empty to use the ID map color)

    public Country GetKingdom()
    {
        return duchy != null ? duchy.kingdom : null;
    }
}