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

        if (province == null)
        {
            
            Debug.LogWarning("Province not found: " + provinceID);
            return;
        }

        SetInfo("ID: " + province.id.ToString(), province.provinceName, "Owner: " + province.owner.countryName);
    }
}