using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ThronesOfMyth.Editor
{
    /// <summary>
    /// PBR import settings for Meshy review candidates. Scoped to ArtCandidates and
    /// Resources/Art/Candidates so live role-tint civic meshes stay unchanged.
    /// </summary>
    public sealed class MeshyCandidateImport : AssetPostprocessor
    {
        private static bool IsCandidate(string path) =>
            path.IndexOf("/ArtCandidates/", StringComparison.OrdinalIgnoreCase) >= 0
            || path.IndexOf("/Resources/Art/Candidates/", StringComparison.OrdinalIgnoreCase) >= 0;

        // Run after MythArtImporter so candidate Normal/MS settings are not wiped by the
        // Resources/Art Default-texture rule.
        public override int GetPostprocessOrder() => 50;

        void OnPreprocessTexture()
        {
            if (!IsCandidate(assetPath)) return;
            var importer = (TextureImporter)assetImporter;
            importer.maxTextureSize = 2048;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.npotScale = TextureImporterNPOTScale.ToNearest;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureShape = TextureImporterShape.Texture2D;
            if (assetPath.IndexOf("Albedo", StringComparison.Ordinal) >= 0)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.alphaSource = TextureImporterAlphaSource.None;
            }
            else if (assetPath.IndexOf("Normal", StringComparison.Ordinal) >= 0)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.sRGBTexture = false;
            }
            else if (assetPath.IndexOf("MetallicSmoothness", StringComparison.Ordinal) >= 0)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = false;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
            }
            else
            {
                // Ignore FBX sidecar .fbm maps under Candidates; packed PBR maps are authoritative.
                return;
            }
        }

        void OnPreprocessModel()
        {
            if (!IsCandidate(assetPath) || !assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return;
            var importer = (ModelImporter)assetImporter;
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.addCollider = false;
            importer.isReadable = true;
        }

        void OnPostprocessModel(GameObject _)
        {
            if (!IsCandidate(assetPath) || !assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return;
            // Packed PBR maps are authoritative; drop Meshy FBX sidecar texture folders.
            string fbm = Path.ChangeExtension(assetPath, ".fbm");
            if (AssetDatabase.IsValidFolder(fbm) || File.Exists(fbm) || Directory.Exists(fbm))
                AssetDatabase.DeleteAsset(fbm);
        }
    }
}
