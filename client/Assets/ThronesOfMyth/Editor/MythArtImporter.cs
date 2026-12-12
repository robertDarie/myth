using UnityEditor;

namespace ThronesOfMyth.Editor
{
    public sealed class MythArtImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            // Meshy review candidates keep their own PBR import rules (see MeshyCandidateImport).
            if (!assetPath.Contains("ThronesOfMyth/Resources/Art/") || assetPath.Contains("/Art/Candidates/")) return;
            var importer = (TextureImporter)assetImporter;
            if (assetPath.Contains("/Art/WorldV2/"))
            {
                ApplyWorldV2(importer, assetPath);
                return;
            }
            // World material maps are sampled at changing distances; interface art is not.
            // Keep this allowlist explicit so portraits, emblems and candidate PBR rules stay intact.
            bool worldMaterialMap=assetPath=="Assets/ThronesOfMyth/Resources/Art/MythBrushwork.png"
                ||assetPath=="Assets/ThronesOfMyth/Resources/Art/RoofTiles.png"
                ||assetPath=="Assets/ThronesOfMyth/Resources/Art/MeadowDetail.png";
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = assetPath.EndsWith("CommanderAtlas.png");
            importer.mipmapEnabled = worldMaterialMap;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = worldMaterialMap?UnityEngine.TextureWrapMode.Repeat:UnityEngine.TextureWrapMode.Clamp;
            importer.filterMode = worldMaterialMap?UnityEngine.FilterMode.Trilinear:UnityEngine.FilterMode.Bilinear;
            if(worldMaterialMap)importer.anisoLevel=4;
            if (assetPath.Contains("/Art/TimberRoad/Terrain/") || assetPath.Contains("/Art/TimberRoad/River/"))
            {
                // Tiling meadow/road/water maps need Repeat + mips for distance sampling.
                importer.wrapMode = UnityEngine.TextureWrapMode.Repeat;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 4;
                importer.alphaIsTransparency = false;
            }
            else if (assetPath.Contains("/Art/TimberRoad/"))
            {
                // Illustrated cutouts: alpha as transparency so alphatest discards atlas pads.
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = true;
                importer.mipMapsPreserveCoverage = true;
                importer.anisoLevel = 4;
                importer.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            }
        }

        private static void ApplyWorldV2(TextureImporter importer, string assetPath)
        {
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            WorldV2Art.SlotSpec spec = null;
            foreach (var item in WorldV2Art.Catalog())
                if (item.File == file || item.Alias == file) spec = item;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.isReadable = false;
            importer.mipmapEnabled = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = UnityEngine.FilterMode.Bilinear;
            importer.anisoLevel = 8;
            bool repeat = spec == null || spec.Repeat;
            importer.wrapMode = repeat ? UnityEngine.TextureWrapMode.Repeat : UnityEngine.TextureWrapMode.Clamp;
            importer.alphaIsTransparency = spec != null && spec.UsesAlpha;
        }

        [MenuItem("Thrones of Myth/Refresh Art Imports")]
        public static void Refresh()
        {
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/CommanderAtlas.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/SanctuaryDawn.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/LoadingMarch.png", ImportAssetOptions.ForceUpdate);
        }
    }
}
