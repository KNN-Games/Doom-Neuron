using UnityEditor;
using UnityEngine;

/// <summary>
/// Shows the UISettings asset in Project Settings > _GAME > UI. The data stays in the asset in Assets/, this is only a view.
/// </summary>
public static class UISettingsProvider
{
    private static Editor editor;

    [SettingsProvider]
    private static SettingsProvider Create()
    {
        return new SettingsProvider("Project/_GAME/UI", SettingsScope.Project)
        {
            guiHandler = _ =>
            {
                UISettings settings = Find();
                if (settings == null)
                {
                    EditorGUILayout.HelpBox("No UISettings asset. Create one: Assets > Create > Doom-Neuron > UI Settings.", MessageType.Warning);
                    return;
                }
                EditorGUILayout.ObjectField("Asset", settings, typeof(UISettings), false);
                Editor.CreateCachedEditor(settings, null, ref editor);
                editor.OnInspectorGUI();
            },
            keywords = new[] { "UI", "Canvas", "Fade", "Prefab" }
        };
    }

    private static UISettings Find()
    {
        string[] guids = AssetDatabase.FindAssets("t:UISettings");
        if (guids.Length == 0) return null;
        return AssetDatabase.LoadAssetAtPath<UISettings>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }
}
