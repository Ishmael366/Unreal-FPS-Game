using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Browser compatibility for the existing scene material; gameplay code is unchanged.
public sealed class BrowserWaterCompatibility : IPreprocessBuildWithReport
{
    public int callbackOrder { get { return 0; } }
    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.WebGL) return;
        Shader fallback = Shader.Find("Standard");
        if (fallback == null) return;
        foreach (string guid in AssetDatabase.FindAssets("PT_Water_mat t:Material"))
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if (material == null || material.name != "PT_Water_mat") continue;
            Color color = material.HasProperty("_DeepColor") ? material.GetColor("_DeepColor") : new Color(0.16189f, 0.31577f, 0.32075f, 1f);
            material.shader = fallback;
            material.shaderKeywords = new string[0];
            material.SetColor("_Color", color);
            material.renderQueue = 2000;
            EditorUtility.SetDirty(material);
        }
        AssetDatabase.SaveAssets();
    }
}
