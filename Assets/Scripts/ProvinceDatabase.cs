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
}