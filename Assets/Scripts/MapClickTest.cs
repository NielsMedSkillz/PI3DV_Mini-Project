using UnityEngine;
using UnityEngine.InputSystem;

public class MapClickTest : MonoBehaviour
{
    private Texture2D ProvinceMap => provinceLookup.ProvinceMap;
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

        int x = Mathf.FloorToInt(uv.x * ProvinceMap.width);
        int y = Mathf.FloorToInt(uv.y * ProvinceMap.height);

        x = Mathf.Clamp(x, 0, ProvinceMap.width - 1);
        y = Mathf.Clamp(y, 0, ProvinceMap.height - 1);

        Color32 pixelColor = ProvinceMap.GetPixel(x, y);

        //Debug.Log(
            //"Clicked color: RGB(" +
            //pixelColor.r + ", " +
            //pixelColor.g + ", " +
            //pixelColor.b + ")"
        //);

        Debug.Log(
        $"Clicked RGBA: ({pixelColor.r}, {pixelColor.g}, " +
        $"{pixelColor.b}, {pixelColor.a})"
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