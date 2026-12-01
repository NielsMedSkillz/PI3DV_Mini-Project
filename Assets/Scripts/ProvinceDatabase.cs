using System.Collections.Generic;
using UnityEngine;

public class ProvinceDatabase : MonoBehaviour
{
    public Province[] provinces;

    public Province GetProvinceByID(int id)
    {
        foreach (Province province in provinces)
        {
            if (province.id == id) return province;
        }
        return null;
    }

    public List<Province> GetProvincesInDuchy(Duchy duchy)
    {
        List<Province> result = new List<Province>();
        foreach (Province p in provinces)
        {
            if (p.duchy == duchy) result.Add(p);
        }
        return result;
    }

    public List<Province> GetProvincesInKingdom(Country kingdom)
    {
        List<Province> result = new List<Province>();
        foreach (Province p in provinces)
        {
            if (p.GetKingdom() == kingdom) result.Add(p);
        }
        return result;
    }

    public List<Duchy> GetDuchiesInKingdom(Country kingdom)
    {
        List<Duchy> result = new List<Duchy>();
        foreach (Province p in provinces)
        {
            if (p.duchy != null && p.duchy.kingdom == kingdom && !result.Contains(p.duchy))
                result.Add(p.duchy);
        }
        return result;
    }

    // Returns the country that owns ALL counties in the duchy, or null if it's split
    public Country GetDuchyHolder(Duchy duchy)
    {
        return GetSingleOwner(GetProvincesInDuchy(duchy));
    }

    // Returns the country that owns ALL counties in the kingdom, or null if it's split
    public Country GetKingdomHolder(Country kingdom)
    {
        return GetSingleOwner(GetProvincesInKingdom(kingdom));
    }

    private Country GetSingleOwner(List<Province> list)
    {
        Country holder = null;
        foreach (Province p in list)
        {
            if (p.owner == null) return null;
            if (holder == null) holder = p.owner;
            else if (holder != p.owner) return null;
        }
        return holder;
    }
}