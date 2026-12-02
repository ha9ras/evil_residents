using UnityEngine;
using UnityEditor;

public class MaterialUpgrader : EditorWindow
{
    [MenuItem("HorrorGame/EMERGENCY FIX EVERYTHING!")]
    public static void EmergencyFix()
    {
        Shader customShader = Shader.Find("Custom/CustomLit");
        if (customShader == null) return;

        // 1. Gather every single Material on the hard drive into a dictionary
        string[] allGuids = AssetDatabase.FindAssets("t:Material");
        System.Collections.Generic.Dictionary<string, Material> diskMats = new System.Collections.Generic.Dictionary<string, Material>();
        
        foreach (string guid in allGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) diskMats[mat.name] = mat;
        }

        // 2. Scan every hard drive material to hunt for "lost" textures and lock them into MainTex
        int textureRecoveryCount = 0;
        foreach (Material mat in diskMats.Values)
        {
            // CAPTURE all textures BEFORE switching shader (shader swap can wipe them!)
            Texture mainTex = null;
            Texture normalMap = null;
            Color color = Color.white;
            
            if (mat.HasProperty("_MainTex")) mainTex = mat.GetTexture("_MainTex");
            if (mainTex == null && mat.HasProperty("_BaseMap")) mainTex = mat.GetTexture("_BaseMap");
            if (mainTex == null && mat.HasProperty("_Diffuse")) mainTex = mat.GetTexture("_Diffuse");
            if (mainTex == null && mat.mainTexture != null) mainTex = mat.mainTexture;
            
            if (mat.HasProperty("_BumpMap")) normalMap = mat.GetTexture("_BumpMap");
            if (mat.HasProperty("_Color")) color = mat.GetColor("_Color");
            
            // Switch shader
            if (mat.shader != customShader)
            {
                mat.shader = customShader;
                EditorUtility.SetDirty(mat);
            }

            // RE-APPLY textures AFTER shader switch
            if (mainTex != null)
            {
                mat.SetTexture("_MainTex", mainTex);
                EditorUtility.SetDirty(mat);
                textureRecoveryCount++;
            }
            if (normalMap != null && mat.HasProperty("_BumpMap"))
            {
                mat.SetTexture("_BumpMap", normalMap);
            }
            mat.SetColor("_Color", color);
        }
        AssetDatabase.SaveAssets();

        // 3. Force every object in the scene to drop corrupted memory and load the fixed hard drive copies
        // Note: Using Renderer hits BOTH MeshRenderers (House) and SkinnedMeshRenderers (Gun!)
        Renderer[] allRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        int rendererFixCount = 0;

        foreach (Renderer renderer in allRenderers)
        {
            Material[] mats = renderer.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null)
                {
                    string cleanName = mats[i].name.Replace(" (Instance)", "");
                    
                    if (diskMats.TryGetValue(cleanName, out Material flawlessDiskCopy))
                    {
                        mats[i] = flawlessDiskCopy;
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                renderer.sharedMaterials = mats;
                rendererFixCount++;
            }
        }

        Debug.Log($"[CRITICAL SUCCESS] Recovered {textureRecoveryCount} lost textures inside files, and forcefully healed {rendererFixCount} 3D models in the scene. The world is beautiful again.");
    }
}
