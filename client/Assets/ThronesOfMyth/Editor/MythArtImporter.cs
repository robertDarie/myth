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
        [MenuItem("Thrones of Myth/Refresh Art Imports")]
        public static void Refresh()
        {
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/CommanderAtlas.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/SanctuaryDawn.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/ThronesOfMyth/Resources/Art/LoadingMarch.png", ImportAssetOptions.ForceUpdate);
        }
    }
}
