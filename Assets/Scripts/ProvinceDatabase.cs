using UnityEngine;

public class ProvinceDatabase : MonoBehaviour
{
    public Province[] provinces;

    public Province GetProvinceByID(int id)
    {
        foreach (Province province in provinces)
        {
            if (province.id == id)
            {
                return province;
            }
        }

        return null;
    }

    // Returns the country that owns ALL counties in the duchy, or null if it's split
    public Country GetDuchyHolder(Duchy duchy)
    {
        Country holder = null;

        foreach (Province p in provinces)
        {
            if (p.duchy != duchy) continue;
            if (p.owner == null) return null;

            if (holder == null) holder = p.owner;
            else if (holder != p.owner) return null;
        }

        return holder;
    }

    // Returns the country that owns ALL counties in the kingdom, or null if it's split
    public Country GetKingdomHolder(Country kingdom)
    {
        Country holder = null;

        foreach (Province p in provinces)
        {
            if (p.GetKingdom() != kingdom) continue;
            if (p.owner == null) return null;

            if (holder == null) holder = p.owner;
            else if (holder != p.owner) return null;
        }

        return holder;
    }

}