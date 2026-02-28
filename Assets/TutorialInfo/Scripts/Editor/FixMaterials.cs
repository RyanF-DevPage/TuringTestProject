using UnityEngine;
using UnityEditor;

public class FixMaterials
{
    [MenuItem("Tools/Fix 2D Materials To URP Lit")]
    static void Fix()
    {
        string[] materials = AssetDatabase.FindAssets("t:Material");

        foreach (string guid in materials)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat.shader.name.Contains("2D"))
            {
                mat.shader = Shader.Find("Universal Render Pipeline/Lit");
                EditorUtility.SetDirty(mat);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Materials fixed.");
    }
}