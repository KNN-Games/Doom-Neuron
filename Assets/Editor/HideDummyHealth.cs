using UnityEditor;

[CustomEditor(typeof(Dummy))]
[CanEditMultipleObjects]
public class HideDummyHealth : Editor
{
    public override void OnInspectorGUI()
    {
        // No default inspector on purpose, Dummy has nothing to configure
        EditorGUILayout.HelpBox("Dummy is immortal. It only logs the damage it takes.", MessageType.Info);
    }
}
