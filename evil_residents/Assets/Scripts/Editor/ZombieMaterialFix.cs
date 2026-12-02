using UnityEngine;
using UnityEditor;

public class ZombieMaterialFix : EditorWindow
{
    [MenuItem("HorrorGame/Fix Zombie Materials")]
    public static void FixZombieMats()
    {
        Shader customLit = Shader.Find("Custom/CustomLit");
        if (customLit == null)
        {
            Debug.LogError("CustomLit shader not found!");
            return;
        }

        string texPath = "Assets/ZombieMale_AAB/Model/Textures/";
        string matPath = "Assets/ZombieMale_AAB/Model/Materials/";

        // Direct mapping: material file -> albedo texture file
        string[,] mapping = new string[,]
        {
            { "ZombieMale_Head_V1_MAT.mat", "ZombieMale_Head_MAT_AlbedoTransparency_V7_1.png" },
            { "ZombieMale_LowerBody_MAT_V1.mat", "ZombieMale_LowerBody_MAT_AlbedoTransparency_V7.png" },
            { "ZombieMale_Shirt_MAT_V1.mat", "ZombieMale_Shirt_MAT_AlbedoTransparency_V7.png" },
            { "Zombie_Eyes_MAT_V1.mat", "Zombie_Eyes_MAT_AlbedoTransparency_V5.png" },
            { "ZombieMale_Body_MAT_V1.mat", "ZombieMale_LowerBody_MAT_AlbedoTransparency_V7.png" }, // Body shares lower body texture
        };

        int fixCount = 0;
        for (int i = 0; i < mapping.GetLength(0); i++)
        {
            string matFile = matPath + mapping[i, 0];
            string texFile = texPath + mapping[i, 1];

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matFile);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texFile);

            if (mat == null)
            {
                Debug.LogWarning($"Material not found: {matFile}");
                continue;
            }

            // Switch to CustomLit
            mat.shader = customLit;

            if (tex != null)
            {
                mat.SetTexture("_MainTex", tex);
                mat.SetColor("_Color", Color.white);
                Debug.Log($"<color=green>FIXED: {mat.name} -> {tex.name}</color>");
                fixCount++;
            }
            else
            {
                mat.SetColor("_Color", new Color(0.6f, 0.4f, 0.4f));
                Debug.LogWarning($"Texture not found: {texFile}");
            }

            EditorUtility.SetDirty(mat);
        }

        // Also fix Teeth (no albedo texture, just set a color)
        Material teeth = AssetDatabase.LoadAssetAtPath<Material>(matPath + "ZombieMale_Teeth_MAT_V1.mat");
        if (teeth != null)
        {
            teeth.shader = customLit;
            teeth.SetColor("_Color", new Color(0.85f, 0.8f, 0.7f)); // Yellowish teeth
            EditorUtility.SetDirty(teeth);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"<color=green>[ZOMBIE FIX] Force-applied {fixCount} skin textures to zombie!</color>");
    }
}
