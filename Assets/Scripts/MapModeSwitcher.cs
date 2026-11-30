using UnityEngine;
using UnityEngine.InputSystem;

public class MapModeSwitcher : MonoBehaviour
{
    [SerializeField] private CountryMapPainter painter;

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.f1Key.wasPressedThisFrame) painter.SetMapMode(MapMode.Realm);
        if (kb.f2Key.wasPressedThisFrame) painter.SetMapMode(MapMode.County);
        if (kb.f3Key.wasPressedThisFrame) painter.SetMapMode(MapMode.Duchy);
        if (kb.f4Key.wasPressedThisFrame) painter.SetMapMode(MapMode.Kingdom);

        // M cycles to the next mode
        if (kb.mKey.wasPressedThisFrame)
        {
            int next = ((int)painter.CurrentMode + 1) % 4;
            painter.SetMapModeByIndex(next);
        }
    }
}