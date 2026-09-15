using UnityEngine;
using TMPro;

public class InfoPanelManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI IDText;
    [SerializeField] private TextMeshProUGUI NameText;
    [SerializeField] private TextMeshProUGUI OwnerText;

    [SerializeField] private ProvinceDatabase provinceDatabase;

    public void ShowProvince(int provinceID)
    {
        Province province = provinceDatabase.GetProvinceByID(provinceID);

        if (province == null)
        {
            Debug.LogWarning("Province not found: " + provinceID);
            return;
        }

        IDText.text = "ID: " + province.id.ToString();
        NameText.text = province.provinceName;
        OwnerText.text = "Owner: " + province.owner;
    }
}