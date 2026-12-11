using UnityEngine;
using UnityEngine.Rendering;

namespace ThronesOfMyth
{
    /// <summary>
    /// Soft canopy/cloud shade modulation and mill/gate surface chips (Atlas 10).
    /// Presentation only — polarity checked as darkening multiply overlays.
    /// </summary>
    public sealed class TimberRoadGrades : MonoBehaviour
    {
        private Material cloudMaterial;
        private float drift;

        public static TimberRoadGrades Place(Transform scenery, WorldArtFactory art)
        {
            if (!TimberRoadPresentation.Enabled || scenery == null || art == null) return null;
            var host = new GameObject("Timber Road grades").transform;
            host.SetParent(scenery, false);
            var grades = host.gameObject.AddComponent<TimberRoadGrades>();
            grades.Build(art);
            return grades;
        }

        private void Build(WorldArtFactory art)
        {
            var canopy = Resources.Load<Texture2D>("Art/TimberRoad/Grades/CanopyShade");
            var cloud = Resources.Load<Texture2D>("Art/TimberRoad/Grades/CloudShade");
            var mill = Resources.Load<Texture2D>("Art/TimberRoad/Grades/MillChips");
            var gravel = Resources.Load<Texture2D>("Art/TimberRoad/Grades/GateGravel");

            // Slow cloud shade — large soft quad above the scenic valley.
            if (cloud != null)
            {
                var plate = art.Shape(transform, PrimitiveType.Quad,
                    new Vector3(36f, 0.06f, 36f), new Vector3(48f, 36f, 1f), new Color(1f, 1f, 1f, 0.14f));
                plate.localRotation = Quaternion.Euler(90f, 0f, 0f);
                cloudMaterial = ApplyMultiply(plate, cloud, new Color(0.55f, 0.58f, 0.52f, 0.22f), new Vector2(1.6f, 1.2f));
            }

            // Canopy dapples confined near grove/forest band (north of river mid).
            if (canopy != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    float x = 14f + i * 7f;
                    float z = 44f + (i % 3) * 2.2f;
                    var plate = art.Shape(transform, PrimitiveType.Quad,
                        new Vector3(x, 0.05f, z), new Vector3(5.5f, 4.2f, 1f), Color.white);
                    plate.localRotation = Quaternion.Euler(90f, i * 17f, 0f);
                    ApplyMultiply(plate, canopy, new Color(0.45f, 0.5f, 0.4f, 0.28f), new Vector2(1.1f, 1.1f));
                }
            }

            // Mill apron chips — only near timber yard clearings used by wood nodes when present.
            if (mill != null)
            {
                foreach (var at in new[] { new Vector3(21.5f, 0.04f, 21.2f), new Vector3(28.4f, 0.04f, 18.6f) })
                {
                    var plate = art.Shape(transform, PrimitiveType.Quad, at, new Vector3(3.2f, 2.4f, 1f), Color.white);
                    plate.localRotation = Quaternion.Euler(90f, 12f, 0f);
                    ApplyMultiply(plate, mill, new Color(0.92f, 0.78f, 0.52f, 0.55f), new Vector2(1.4f, 1.2f));
                }
            }

            // Pale gravel near gate / home apron — feathered, no hard square.
            if (gravel != null)
            {
                var plate = art.Shape(transform, PrimitiveType.Quad,
                    new Vector3(20f, 0.04f, 18f), new Vector3(4.5f, 3.2f, 1f), Color.white);
                plate.localRotation = Quaternion.Euler(90f, -8f, 0f);
                ApplyMultiply(plate, gravel, new Color(0.88f, 0.86f, 0.78f, 0.42f), new Vector2(1.3f, 1.1f));
            }
        }

        private static Material ApplyMultiply(Transform plate, Texture2D map, Color tint, Vector2 scale)
        {
            var renderer = plate.GetComponent<Renderer>();
            if (renderer == null) return null;
            var material = new Material(Shader.Find("Standard"))
            {
                name = "Timber Road grade",
                mainTexture = map,
                color = tint,
                mainTextureScale = scale
            };
            material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 2900;
            material.SetFloat("_Glossiness", 0f);
            material.SetFloat("_Metallic", 0f);
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Object.Destroy(plate.GetComponent<Collider>());
            return material;
        }

        private void Update()
        {
            if (!TimberRoadPresentation.Enabled || cloudMaterial == null) return;
            drift += Time.deltaTime * 0.008f;
            cloudMaterial.mainTextureOffset = new Vector2(drift, drift * 0.35f);
        }
    }
}
