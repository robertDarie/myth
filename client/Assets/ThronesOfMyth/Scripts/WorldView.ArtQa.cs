using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

namespace ThronesOfMyth
{
    // Opt-in native QA instrumentation; normal products never create this component.
    public sealed partial class WorldView
    {
        internal void RebuildArtForQa()
        {
            foreach (var piece in pieces.Values) piece.visualKey = null;
        }
    }

    internal sealed class ArtQaCapture : MonoBehaviour
    {
        private string folder;
        private bool recording;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (Application.productName != "Thrones of Myth B2 QA") return;
            new GameObject("Native art QA capture").AddComponent<ArtQaCapture>();
        }
        private void Awake()
        {
            folder = Path.Combine(Application.persistentDataPath, "ArtQA");
            Directory.CreateDirectory(folder);
            Debug.Log("ART_QA F8 toggle landmarks; F9 capture + renderer audit; F10 frame sequence: " + folder);
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                QualitySettings.shadows = QualitySettings.shadows == ShadowQuality.Disable ? ShadowQuality.All : ShadowQuality.Disable;
                Debug.Log("ART_QA shadows=" + QualitySettings.shadows);
            }
            if (Input.GetKeyDown(KeyCode.F7))
            {
                WorldArtFactory.UseMeshyResourceNodes = !WorldArtFactory.UseMeshyResourceNodes;
                foreach (var world in FindObjectsByType<WorldView>(FindObjectsSortMode.None)) world.RebuildArtForQa();
                Debug.Log("ART_QA Meshy resources=" + WorldArtFactory.UseMeshyResourceNodes);
            }
            if (Input.GetKeyDown(KeyCode.F8))
            {
                WorldArtFactory.UseMeshyMapLandmarks = !WorldArtFactory.UseMeshyMapLandmarks;
                foreach (var world in FindObjectsByType<WorldView>(FindObjectsSortMode.None)) world.RebuildArtForQa();
                Debug.Log("ART_QA Meshy landmarks=" + WorldArtFactory.UseMeshyMapLandmarks);
            }
            if (Input.GetKeyDown(KeyCode.F9)) Capture();
            if (Input.GetKeyDown(KeyCode.F10) && !recording) StartCoroutine(Sequence());
        }
        private IEnumerator Sequence()
        {
            recording = true;
            for (int i = 0; i < 16; i++) { Capture(); yield return new WaitForSecondsRealtime(.2f); }
            recording = false;
        }
        private void Capture()
        {
            string stem = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + (WorldArtFactory.UseMeshyMapLandmarks ? "-meshy" : "-fallback");
            var log = new StringBuilder();
            var camera = Camera.main;
            log.AppendLine("meshy=" + WorldArtFactory.UseMeshyMapLandmarks + " frame=" + Time.frameCount);
            if (camera != null) log.AppendLine("camera=" + camera.transform.position.ToString("R") + " rotation=" + camera.transform.rotation.ToString("R") + " zoom=" + camera.orthographicSize);
            foreach (var world in FindObjectsByType<WorldView>(FindObjectsSortMode.None)) log.AppendLine("selected=" + world.selectedId);
            foreach (var marker in FindObjectsByType<MapMarker>(FindObjectsSortMode.None))
            {
                if (marker.kind != "camp" && marker.kind != "flag" && marker.kind != "stronghold" && marker.kind != "node") continue;
                log.AppendLine("MARKER " + marker.kind + " " + marker.id + " at=" + marker.transform.position.ToString("R"));
                foreach (var renderer in marker.GetComponentsInChildren<MeshRenderer>())
                {
                    log.AppendLine("renderer=" + renderer.name + " id=" + renderer.GetInstanceID() + " bounds=" + renderer.bounds + " matrix=" + renderer.localToWorldMatrix);
                    var filter = renderer.GetComponent<MeshFilter>();
                    var mesh = filter == null ? null : filter.sharedMesh;
                    if (mesh != null)
                    {
                        log.AppendLine("mesh=" + mesh.name + " id=" + mesh.GetInstanceID() + " vertices=" + mesh.vertexCount + " submeshes=" + mesh.subMeshCount + " readable=" + mesh.isReadable);
                        if (mesh.isReadable)
                        {
                            var uv = mesh.uv; var min = Vector2.positiveInfinity; var max = Vector2.negativeInfinity;
                            foreach (var point in uv) { min = Vector2.Min(min, point); max = Vector2.Max(max, point); }
                            log.AppendLine("uv0=" + uv.Length + " min=" + min.ToString("R") + " max=" + max.ToString("R"));
                        }
                    }
                    foreach (var material in renderer.sharedMaterials)
                    {
                        if (material == null) continue;
                        log.AppendLine("material=" + material.name + " id=" + material.GetInstanceID() + " shader=" + material.shader.name + " keywords=" + string.Join(",", material.shaderKeywords));
                        foreach (string property in new[] { "_MainTex", "_BumpMap", "_MetallicGlossMap", "_DetailAlbedoMap" })
                            if (material.HasProperty(property)) { var texture = material.GetTexture(property); log.AppendLine(property + "=" + (texture == null ? "null" : texture.name + " id=" + texture.GetInstanceID()) + " offset=" + material.GetTextureOffset(property).ToString("R") + " scale=" + material.GetTextureScale(property).ToString("R")); }
                        var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block);
                        log.AppendLine("rendererPropertyBlockEmpty=" + block.isEmpty);
                    }
                }
            }
            File.WriteAllText(Path.Combine(folder, stem + ".txt"), log.ToString());
        }
    }
}
