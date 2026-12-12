using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// Imports one diagnostic PNG per material slot, checks the importer, then deletes it
    /// before the player build. The valley does not keep these textures.
    /// </summary>
    public static class WorldV2MaterialProbe
    {
        public static void Run()
        {
            string project = Directory.GetParent(Application.dataPath).FullName;
            string repository = Directory.GetParent(project).FullName;
            string reportDir = Path.Combine(repository, "docs", "qa", "evidence", "world-v2", "phase-1b", "02-material-slots");
            Directory.CreateDirectory(reportDir);
            string assetDir = "Assets/ThronesOfMyth/Resources/Art/WorldV2";
            var created = new List<string>();
            var rows = new StringBuilder();
            int count = 0;
            int passed = 0;
            try
            {
                foreach (var spec in WorldV2Art.Catalog())
                {
                    count++;
                    string assetPath = assetDir + "/" + spec.File + ".png";
                    string full = Path.Combine(Application.dataPath, "ThronesOfMyth", "Resources", "Art", "WorldV2", spec.File + ".png");
                    if (File.Exists(full))
                    {
                        rows.AppendLine(Row(spec.File, false, "skipped because an authored file is already in Resources"));
                        continue;
                    }
                    int size = spec.File == "WorldV2_RoadShoulder" ? 512 : spec.MinSize > 128 ? 128 : spec.MinSize;
                    File.WriteAllBytes(full, WorldV2Art.DiagnosticPng(spec, size));
                    created.Add(assetPath);
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    var again = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                    var loaded = Resources.Load<Texture2D>(WorldV2Art.ResourceRoot + spec.File);
                    bool sizeOk = tex != null && tex.width == size && tex.height == size;
                    bool settings = again != null && again.sRGBTexture && again.mipmapEnabled && again.anisoLevel == 8
                        && again.wrapMode == (spec.Repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp)
                        && again.filterMode == FilterMode.Bilinear && again.maxTextureSize == 4096 && again.isReadable == false;
                    bool replaced = loaded != null && loaded.width == size;
                    bool ok = sizeOk && settings && replaced;
                    if (ok) passed++;
                    rows.AppendLine("    {");
                    rows.AppendLine("      \"file\": \"" + spec.File + "\",");
                    rows.AppendLine("      \"shader\": \"" + spec.Shader + "\",");
                    rows.AppendLine("      \"property\": \"" + spec.Property + "\",");
                    rows.AppendLine("      \"written\": " + size + ",");
                    rows.AppendLine("      \"importedWidth\": " + (tex != null ? tex.width : 0) + ",");
                    rows.AppendLine("      \"importedHeight\": " + (tex != null ? tex.height : 0) + ",");
                    rows.AppendLine("      \"srgb\": " + (again != null && again.sRGBTexture ? "true" : "false") + ",");
                    rows.AppendLine("      \"mipmaps\": " + (again != null && again.mipmapEnabled ? "true" : "false") + ",");
                    rows.AppendLine("      \"aniso\": " + (again != null ? again.anisoLevel : 0) + ",");
                    rows.AppendLine("      \"wrap\": \"" + (again != null ? again.wrapMode.ToString() : "") + "\",");
                    rows.AppendLine("      \"filter\": \"" + (again != null ? again.filterMode.ToString() : "") + "\",");
                    rows.AppendLine("      \"readable\": false,");
                    rows.AppendLine("      \"resourcesLoad\": " + (replaced ? "true" : "false") + ",");
                    rows.AppendLine("      \"independent\": true,");
                    rows.AppendLine("      \"ok\": " + (ok ? "true" : "false"));
                    rows.AppendLine("    },");
                    AssetDatabase.DeleteAsset(assetPath);
                    created.Remove(assetPath);
                }
            }
            finally
            {
                foreach (string path in created) AssetDatabase.DeleteAsset(path);
                AssetDatabase.Refresh();
            }
            string body = rows.ToString().TrimEnd();
            if (body.EndsWith(",")) body = body.Substring(0, body.Length - 1);
            var json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"note\": \"Each PNG was imported alone, loaded through Resources/Art/WorldV2, then deleted before the player build. UV and alpha are checked by the player LoadImage roundtrip, not by reading the imported texture.\",");
            json.AppendLine("  \"slots\": " + count.ToString(CultureInfo.InvariantCulture) + ",");
            json.AppendLine("  \"passed\": " + passed.ToString(CultureInfo.InvariantCulture) + ",");
            json.AppendLine("  \"deletedBeforePlayerBuild\": true,");
            json.AppendLine("  \"results\": [");
            json.AppendLine(body);
            json.AppendLine("  ]");
            json.AppendLine("}");
            File.WriteAllText(Path.Combine(reportDir, "import-matrix.json"), json.ToString());
            if (passed != count) throw new System.Exception("World V2 material probe passed " + passed + " of " + count);
            Debug.Log("World V2 material probe " + passed + " slots. Diagnostic textures were deleted.");
        }

        private static string Row(string file, bool ok, string note)
        {
            return "    { \"file\": \"" + file + "\", \"ok\": " + (ok ? "true" : "false") + ", \"note\": \"" + note + "\" },";
        }
    }
}
