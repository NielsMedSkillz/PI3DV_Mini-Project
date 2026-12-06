using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InfoPanelManager : MonoBehaviour
{
    [SerializeField] private ProvinceDatabase provinceDatabase;

    [Header("County panel")]
    [SerializeField] private GameObject countyPanel;
    [SerializeField] private TextMeshProUGUI countyTitle;
    [SerializeField] private TextMeshProUGUI countyBody;

    [Header("Duchy panel")]
    [SerializeField] private GameObject duchyPanel;
    [SerializeField] private TextMeshProUGUI duchyTitle;
    [SerializeField] private TextMeshProUGUI duchyBody;

    [Header("Kingdom panel")]
    [SerializeField] private GameObject kingdomPanel;
    [SerializeField] private TextMeshProUGUI kingdomTitle;
    [SerializeField] private TextMeshProUGUI kingdomBody;
    [SerializeField] private TextMeshProUGUI kingdomRulerName;
    [SerializeField] private TextMeshProUGUI kingdomRulerTitle;

    [SerializeField] private Button buildButton, upgradeButton;
    
    void Start()
    {
        CloseAll();
    }

    public void CloseAll()
    {
        countyPanel.SetActive(false);
        duchyPanel.SetActive(false);
        kingdomPanel.SetActive(false);
    }

    private Province currentProvince;

    public void BuildHoldingButton()
    {
        if (currentProvince == null) return;
        currentProvince.BuildHolding(HoldingType.Castle);
        ShowCounty(currentProvince);
    }

    public void UpgradeHoldingButton()
    {
        if (currentProvince == null) return;
        currentProvince.UpgradeHolding();
        ShowCounty(currentProvince);
    }

    public void ShowCounty(Province p)
    {
        currentProvince = p;
        Open(countyPanel);
        countyTitle.text = p.provinceName;
        countyBody.text =
            "Owner: " + Name(p.owner) +
            "\nDuchy: " + (p.duchy != null ? p.duchy.duchyName : "None") +
            "\nKingdom: " + Name(p.GetKingdom()) +
            "\n\nHolding: " + p.HoldingText +
            "\nIncome: " + p.GetIncome() + " / month";

        //buildButton.gameObject.SetActive(p.CanBuildHolding);
        //upgradeButton.gameObject.SetActive(p.CanUpgradeHolding);
    }

    public void ShowDuchy(Duchy d)
    {
        Open(duchyPanel);
        duchyTitle.text = d.duchyName;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Kingdom: " + Name(d.kingdom));
        sb.AppendLine("Held by: " + Name(provinceDatabase.GetDuchyHolder(d), "nobody"));
        sb.AppendLine();
        sb.AppendLine("Counties:");
        foreach (Province p in provinceDatabase.GetProvincesInDuchy(d))
            sb.AppendLine("- " + p.provinceName + " (" + Name(p.owner) + ")");

        duchyBody.text = sb.ToString();
    }

    public void ShowKingdom(Country k)
    {
        Country holder = provinceDatabase.GetKingdomHolder(k);
        if (holder != null)
        {
            kingdomRulerName.text = holder.rulerName;
            kingdomRulerTitle.text = "King of " + k.countryName;
        }
        else
        {
            kingdomRulerName.text = "No ruler";
            kingdomRulerTitle.text = "The kingdom is divided";
        }
        
        Open(kingdomPanel);
        kingdomTitle.text = k.countryName;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Held by: " + Name(provinceDatabase.GetKingdomHolder(k), "nobody"));
        sb.AppendLine();
        sb.AppendLine("Duchies:");
        foreach (Duchy d in provinceDatabase.GetDuchiesInKingdom(k))
            sb.AppendLine("- " + d.duchyName + " (held by " + Name(provinceDatabase.GetDuchyHolder(d), "nobody") + ")");

        kingdomBody.text = sb.ToString();
    }

    private void Open(GameObject panel)
    {
        CloseAll();
        panel.SetActive(true);
    }

    private static string Name(Country c, string none = "None")
    {
        return c != null ? c.countryName : none;
    }
}