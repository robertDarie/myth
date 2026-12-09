using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth.Editor
{
    // Runtime candidates create their Standard materials in code. This small
    // Resources material preserves their mapped shader_feature states at build
    // time; it is never assigned to gameplay geometry or warmed globally.
    public static class MythPbrVariantAssets
    {
        public const string AssetPath = "Assets/ThronesOfMyth/Resources/Art/WorldPbrVariants.mat";
        public const string NormalAssetPath = "Assets/ThronesOfMyth/Resources/Art/WorldNormalVariants.mat";
        private const string Candidate = "Assets/ThronesOfMyth/Resources/Art/Candidates/StoneResourceNode/StoneResourceNode";
        private static readonly string[] Keywords = { "_METALLICGLOSSMAP", "_NORMALMAP" };

        public static Material Ensure()
        {
            var shader = Shader.Find("Standard");
            if (shader == null || Keywords.Any(keyword => !shader.keywordSpace.FindKeyword(keyword).isValid))
                throw new InvalidOperationException("Standard mapped PBR shader keywords are unavailable.");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(Candidate + "_Normal.png");
            var metal = AssetDatabase.LoadAssetAtPath<Texture2D>(Candidate + "_MetallicSmoothness.png");
            if (normal == null || metal == null) throw new InvalidOperationException("World PBR variant anchor requires the existing StoneResourceNode maps.");
            var mapped = EnsureMaterial(AssetPath, shader, normal, metal);
            EnsureMaterial(NormalAssetPath, shader, normal, null);
            return mapped;
        }

        private static Material EnsureMaterial(string path, Shader shader, Texture2D normal, Texture2D metal)
        {
            var required = metal != null ? Keywords : new[] { "_NORMALMAP" };
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool created = material == null;
            if (created)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) throw new InvalidOperationException(path + " already contains another asset type.");
                material = new Material(shader) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            }
            bool changed = created;
            if (material.shader != shader) { material.shader = shader; changed = true; }
            if (material.GetTexture("_BumpMap") != normal) { material.SetTexture("_BumpMap", normal); changed = true; }
            if (material.GetTexture("_MetallicGlossMap") != metal) { material.SetTexture("_MetallicGlossMap", metal); changed = true; }
            // These fallback scalars do not multiply metallic-map values in Standard.
            if (material.GetFloat("_Metallic") != 0f) { material.SetFloat("_Metallic", 0f); changed = true; }
            if (material.GetFloat("_Glossiness") != .10f) { material.SetFloat("_Glossiness", .10f); changed = true; }
            // Assign local keyword handles after texture/property setup, then validate
            // both the in-memory state and the asset reloaded through its importer.
            var localKeywords = required.Select(name => new LocalKeyword(shader, name)).ToArray();
            if (!material.enabledKeywords.Select(keyword => keyword.name).OrderBy(name => name, StringComparer.Ordinal).SequenceEqual(required))
            { material.enabledKeywords = localKeywords; changed = true; }
            foreach (var keyword in localKeywords) material.SetKeyword(keyword, true);
            AssertState(material, path, normal, metal, required, "before asset save");
            if (created) AssetDatabase.CreateAsset(material, path);
            if (changed)
            {
                EditorUtility.SetDirty(material); AssetDatabase.SaveAssetIfDirty(material);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                material = AssetDatabase.LoadAssetAtPath<Material>(path);
            }
            AssertState(material, path, normal, metal, required, "after asset reload");
            return material;
        }

        private static void AssertState(Material material, string path, Texture2D normal, Texture2D metal, string[] required, string phase)
        {
            bool valid = material != null && material.shader.name == "Standard"
                && required.All(name => material.IsKeywordEnabled(new LocalKeyword(material.shader, name)))
                && material.enabledKeywords.Select(keyword => keyword.name).OrderBy(name => name, StringComparer.Ordinal).SequenceEqual(required)
                && material.GetTexture("_BumpMap") == normal && material.GetTexture("_MetallicGlossMap") == metal;
            if (valid) return;
            string state = material == null ? "material=null" : "shader=" + material.shader.name
                + "; enabledKeywords=" + string.Join(",", material.enabledKeywords.Select(keyword => keyword.name))
                + "; requiredEnabled=" + string.Join(",", required.Select(name => name + ":" + material.IsKeywordEnabled(new LocalKeyword(material.shader, name))))
                + "; normal=" + AssetDatabase.GetAssetPath(material.GetTexture("_BumpMap"))
                + "; metallic=" + AssetDatabase.GetAssetPath(material.GetTexture("_MetallicGlossMap"));
            throw new InvalidOperationException("World PBR anchor state failed " + phase + " at " + path + ": " + state);
        }
    }
}
