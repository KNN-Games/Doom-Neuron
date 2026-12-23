
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class FixMetaFiles
{
    [MenuItem("Tools/FMOD/Upgrade Meta Files")]
    public static void UpgradeMetaFiles()
    {
        string[] paths = AssetDatabase.GetAllAssetPaths();

        List<string> fmodPlugins = new List<string>();

        foreach (string path in paths)
        {
            if (path.IndexOf(
                "com.fmod.fmod-for-unity.v204",
                StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            if (!path.EndsWith(".so", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".a", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
                continue;

            PluginImporter importer =
                AssetImporter.GetAtPath(path) as PluginImporter;

            if (importer != null)
            {
                fmodPlugins.Add(path);
            }
        }

        if (fmodPlugins.Count == 0)
        {
            UnityEngine.Debug.LogWarning(
                "No FMOD plugins found."
            );
            return;
        }

        UnityEngine.Debug.Log(
            $"Found {fmodPlugins.Count} FMOD plugins."
        );

        try
        {
            AssetDatabase.ForceReserializeAssets(
                fmodPlugins,
                ForceReserializeAssetsOptions.ReserializeMetadata
            );

            UnityEngine.Debug.Log(
                $"Processed {fmodPlugins.Count} FMOD plugins."
            );
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError(
                $"FMOD upgrade error: {e}"
            );
        }
    }
}
