using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ProvinceLookup))]
public class ProvinceLookupEditor : Editor
{
    [SerializeField] private SerializedProperty colorMappings;

    private int selectedMapping = -1;

    private void OnEnable()
    {
        colorMappings = serializedObject.FindProperty("colorMappings");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField(
            "Province Map Picker",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        EditorGUILayout.Space(10);

        DrawMappings();

        EditorGUILayout.Space(15);

        ProvinceLookup lookup = (ProvinceLookup)target;
        Texture2D texture = lookup.ProvinceMap;

        if (texture != null)
        {
            DrawMap(texture);
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Assign your province map above.",
                MessageType.Info
            );
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawMappings()
    {
        EditorGUILayout.LabelField(
            "Province Mappings",
            EditorStyles.boldLabel
        );

        for (int i = 0; i < colorMappings.arraySize; i++)
        {
            SerializedProperty mapping =
                colorMappings.GetArrayElementAtIndex(i);

            SerializedProperty color =
                mapping.FindPropertyRelative("color");

            SerializedProperty id =
                mapping.FindPropertyRelative("provinceID");

            EditorGUILayout.BeginHorizontal();

            // Show the stored color
            Rect colorRect =
                GUILayoutUtility.GetRect(30, 20);

            EditorGUI.DrawRect(colorRect, color.colorValue);

            // Province ID
            EditorGUILayout.PropertyField(
                id,
                GUIContent.none,
                GUILayout.Width(80)
            );

            string buttonText =
                selectedMapping == i
                ? "CLICK MAP..."
                : "Pick From Map";

            if (GUILayout.Button(buttonText))
            {
                selectedMapping = i;
            }

            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                colorMappings.DeleteArrayElementAtIndex(i);

                if (selectedMapping == i)
                    selectedMapping = -1;

                break;
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(5);

        if (GUILayout.Button("+ Add Province Mapping"))
        {
            colorMappings.InsertArrayElementAtIndex(
                colorMappings.arraySize
            );

            SerializedProperty newMapping =
                colorMappings.GetArrayElementAtIndex(
                    colorMappings.arraySize - 1
                );

            newMapping.FindPropertyRelative("provinceID").intValue =
                colorMappings.arraySize;

            newMapping.FindPropertyRelative("color").colorValue =
                Color.black;
        }

        if (selectedMapping >= 0)
        {
            EditorGUILayout.HelpBox(
                "Now click the province on the map below.",
                MessageType.Info
            );
        }
    }

    private void DrawMap(Texture2D texture)
    {
        EditorGUILayout.LabelField(
            "Click Province",
            EditorStyles.boldLabel
        );

        float availableWidth =
            EditorGUIUtility.currentViewWidth - 40;

        float aspect =
            (float)texture.height / texture.width;

        float height =
            availableWidth * aspect;

        Rect mapRect =
            GUILayoutUtility.GetRect(
                availableWidth,
                height
            );

        GUI.DrawTexture(
            mapRect,
            texture,
            ScaleMode.ScaleToFit,
            false
        );

        HandleMapClick(texture, mapRect);
    }

    private void HandleMapClick(
        Texture2D texture,
        Rect mapRect
    )
    {
        if (selectedMapping < 0)
            return;

        Event e = Event.current;

        if (e.type != EventType.MouseDown ||
            e.button != 0)
            return;

        if (!mapRect.Contains(e.mousePosition))
            return;

        Vector2 local =
            e.mousePosition - mapRect.position;

        float u =
            local.x / mapRect.width;

        float v =
            1f - (local.y / mapRect.height);

        int x =
            Mathf.Clamp(
                Mathf.FloorToInt(u * texture.width),
                0,
                texture.width - 1
            );

        int y =
            Mathf.Clamp(
                Mathf.FloorToInt(v * texture.height),
                0,
                texture.height - 1
            );

        try
        {
            Color32 pickedColor =
                texture.GetPixel(x, y);

            SerializedProperty mapping =
                colorMappings.GetArrayElementAtIndex(
                    selectedMapping
                );

            SerializedProperty color =
                mapping.FindPropertyRelative("color");

            color.colorValue = pickedColor;

            Debug.Log(
                "Province color selected: RGB(" +
                pickedColor.r + ", " +
                pickedColor.g + ", " +
                pickedColor.b + ")"
            );

            selectedMapping = -1;

            serializedObject.ApplyModifiedProperties();

            EditorUtility.SetDirty(target);

            e.Use();
        }
        catch (UnityException)
        {
            Debug.LogError(
                "The province texture must have Read/Write enabled!"
            );

            selectedMapping = -1;
        }
    }
}