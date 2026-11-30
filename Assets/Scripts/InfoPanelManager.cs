using UnityEngine;
using TMPro;

public class InfoPanelManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI IDText;
    [SerializeField] private TextMeshProUGUI NameText;
    [SerializeField] private TextMeshProUGUI OwnerText;

    [SerializeField] private ProvinceDatabase provinceDatabase;

    public void SetInfo(string id, string name, string owner)
    {
        IDText.text = id;
        NameText.text = name;
        OwnerText.text = owner;
    }

    public void ShowProvince(int provinceID)
    {
        Province province = provinceDatabase.GetProvinceByID(provinceID);
        if (province == null) { Debug.LogWarning("Province not found: " + provinceID); return; }

        string owner = province.owner != null ? province.owner.countryName : "None";

        string duchy = "None";
        if (province.duchy != null)
        {
            Country h = provinceDatabase.GetDuchyHolder(province.duchy);
            duchy = province.duchy.duchyName + " (held by " + (h != null ? h.countryName : "nobody") + ")";
        }

        string kingdom = "None";
        Country k = province.GetKingdom();
        if (k != null)
        {
            Country h = provinceDatabase.GetKingdomHolder(k);
            kingdom = k.countryName + " (held by " + (h != null ? h.countryName : "nobody") + ")";
        }

        SetInfo("ID: " + province.id, province.provinceName,
                "Owner: " + owner + "\nDuchy: " + duchy + "\nKingdom: " + kingdom);
    }


    
}