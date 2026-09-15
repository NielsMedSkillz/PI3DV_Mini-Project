using UnityEngine;
using UnityEngine.InputSystem;

public class MapClickTest : MonoBehaviour
{
    public Texture2D provinceMap;
    public ProvinceLookup provinceLookup;
    public InfoPanelManager infoPanelManager;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GetProvinceColor(hit);
            }
        }
    }

    void GetProvinceColor(RaycastHit hit)
    {
        Vector2 uv = hit.textureCoord;

        int x = Mathf.FloorToInt(uv.x * provinceMap.width);
        int y = Mathf.FloorToInt(uv.y * provinceMap.height);

        x = Mathf.Clamp(x, 0, provinceMap.width - 1);
        y = Mathf.Clamp(y, 0, provinceMap.height - 1);

        Color32 pixelColor = provinceMap.GetPixel(x, y);

        Debug.Log(
            "Clicked color: RGB(" +
            pixelColor.r + ", " +
            pixelColor.g + ", " +
            pixelColor.b + ")"
        );

        LookupProvince(pixelColor);
    }

    void LookupProvince(Color32 pixelColor)
    {
        if (provinceLookup.TryGetProvinceID(pixelColor, out int provinceID))
        {
            Debug.Log("Province ID: " + provinceID);

            infoPanelManager.ShowProvince(provinceID);
        }
        else
        {
            infoPanelManager.SetInfo("ID: NaN", "Water", "Owner: Poseidon");
            Debug.Log("No province linked to this color");
        }
    }
}