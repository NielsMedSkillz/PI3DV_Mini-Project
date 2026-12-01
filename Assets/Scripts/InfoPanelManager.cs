using System.Text;
using UnityEngine;
using TMPro;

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

    public void ShowCounty(Province p)
    {
        Open(countyPanel);
        countyTitle.text = p.provinceName;
        countyBody.text =
            "Owner: " + Name(p.owner) +
            "\nDuchy: " + (p.duchy != null ? p.duchy.duchyName : "None") +
            "\nKingdom: " + Name(p.GetKingdom());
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