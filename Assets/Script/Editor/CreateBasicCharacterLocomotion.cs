using UnityEditor;
using UnityEngine;

public class CreateBasicCharacterLocomotion : EditorWindow
{
    private GameObject m_ModelCharacter;
    [MenuItem("GPO/Create Character/Create Basic Character Locomotion")]
    public static void ShowWindow()
    {
        GetWindow<CreateBasicCharacterLocomotion>("Create Basic Character Locomotion");
    }
    private void OnGUI()
    {
        LabelName();
        ModelCharacterAddField();
    }
    void LabelName()
    {
        GUIStyle style = new GUIStyle(EditorStyles.boldLabel);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = 20;
        GUILayout.Label("Create Basic Locomotion Character", style);

    }
    void ModelCharacterAddField()
    {
        m_ModelCharacter = (GameObject)EditorGUILayout.ObjectField
        (
            "Model Prefab",
            m_ModelCharacter,
            typeof(GameObject),
            true
        );
    }
    
}
