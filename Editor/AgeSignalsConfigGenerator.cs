using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class AgeSignalsConfigGenerator
{
    private const string ParentFolder = "Assets/Settings/AgeSignals/Resources";

    static AgeSignalsConfigGenerator()
    {
        EditorApplication.delayCall += Generate;
    }

    [MenuItem("OneUp/AgeSignals/Create Missing Config")]
    public static void Generate()
    {
        CreateFolder("Assets", "Settings");
        CreateFolder("Assets/Settings", "AgeSignals");
        CreateFolder("Assets/Settings/AgeSignals", "Resources");

        string path = $"{ParentFolder}/{AgeSignalsConfigs.FileName}.asset";
        if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
            return;
        if (Resources.Load<AgeSignalsConfigs>(AgeSignalsConfigs.FileName) != null)
            return;

        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<AgeSignalsConfigs>(), path);
        Debug.Log($"AgeSignalsConfigGenerator - Created {path}");
    }

    private static void CreateFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            AssetDatabase.CreateFolder(parent, name);
    }
}
