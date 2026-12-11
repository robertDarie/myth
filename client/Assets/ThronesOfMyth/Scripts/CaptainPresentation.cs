using System;
using UnityEngine;

namespace ThronesOfMyth
{
    // The Frontier Captain's skeletal presentation. Pose buttons are inspection only.
    public sealed class CaptainPresentation : System.IDisposable
    {
        // Keep commander portraits independent from the city diorama on layer 30.
        private const int Layer = 29;
        private readonly GameObject stage;
        private readonly Camera camera;
        private readonly RenderTexture texture;
        private readonly Animator animator;
        private readonly Transform figure;
        private float yaw;
        private string pose = "Idle";
        private float renderedAt = -1;
        private bool reviewLock;
        private float reviewYaw, reviewTime;
        private string reviewPose = "Idle";
        private bool ionePreview;

        public static bool Available => Resources.Load<GameObject>("Commanders/FrontierCaptain/FrontierCaptainPresentation") != null;

        /// <summary>Local reversible Ione materials on the Frontier Captain rig. Opt-in CLI only; never a roster replace.</summary>
        public static bool IonePreviewRequested =>
            Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-ione-preview") >= 0;

        public CaptainPresentation() : this(IonePreviewRequested) { }

        public CaptainPresentation(bool ionePreviewMaterials) : this(ionePreviewMaterials, Vector3.zero) { }

        public CaptainPresentation(bool ionePreviewMaterials, Vector3 stageWorldOffset)
        {
            var source = Resources.Load<GameObject>("Commanders/FrontierCaptain/FrontierCaptainPresentation");
            stage = new GameObject("Frontier Captain stage") { hideFlags = HideFlags.HideAndDontSave, layer = Layer };
            // Offset parallel review stages so both layer-29 cameras do not see each other.
            stage.transform.position = new Vector3(4200f, 0f, 4200f) + stageWorldOffset;
            figure = UnityEngine.Object.Instantiate(source, stage.transform).transform;
            figure.localPosition = Vector3.zero;
            figure.localRotation = Quaternion.identity;
            figure.localScale = Vector3.one;
            ionePreview = ionePreviewMaterials;
            if (ionePreview) DressIone(figure);
            else Dress(figure);
            SetLayer(figure);
            animator = figure.GetComponentInChildren<Animator>();
            if (animator == null) animator = figure.gameObject.AddComponent<Animator>();
            var controller = Resources.Load<RuntimeAnimatorController>("Commanders/FrontierCaptain/FrontierCaptain");
            if (controller != null) animator.runtimeAnimatorController = controller;
            var avatar = Resources.Load<Avatar>("Commanders/FrontierCaptain/FrontierCaptainPresentation");
            if (avatar == null)
            {
                var assets = Resources.LoadAll<Avatar>("Commanders/FrontierCaptain");
                if (assets.Length > 0) avatar = assets[0];
            }
            if (avatar != null) animator.avatar = avatar;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (var skin in figure.GetComponentsInChildren<SkinnedMeshRenderer>()) skin.updateWhenOffscreen = true;

            var cameraObject = new GameObject("Frontier Captain camera");
            cameraObject.layer = Layer;
            cameraObject.transform.SetParent(stage.transform, false);
            camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            camera.cullingMask = 1 << Layer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.56f, 0.67f, 0.78f, 1f);
            camera.fieldOfView = 30f;
            camera.transform.localPosition = new Vector3(0f, 1.22f, 4.55f);
            camera.transform.LookAt(stage.transform.position + new Vector3(0f, 1.02f, 0f));
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 20f;
            camera.allowHDR = false;
            texture = new RenderTexture(900, 1200, 24, RenderTextureFormat.ARGB32) { name = "Frontier Captain presentation", hideFlags = HideFlags.HideAndDontSave, antiAliasing = 2 };
            texture.Create();
            camera.targetTexture = texture;
            var main = Camera.main;
            if (main != null) main.cullingMask &= ~(1 << Layer);

            AddLight("Key", new Color(1f, 0.84f, 0.64f), 1.35f, new Vector3(38f, -28f, 0f), true);
            AddLight("Fill", new Color(0.55f, 0.66f, 0.82f), 0.42f, new Vector3(12f, 150f, 0f), false);
            AddLight("Rim", new Color(0.95f, 0.7f, 0.4f), 0.7f, new Vector3(8f, 168f, 0f), false);
            BuildCourt();
        }

        public void LockReview(float yawDegrees, string clip, float normalizedTime)
        {
            reviewLock = true;
            reviewYaw = yawDegrees;
            reviewPose = string.IsNullOrEmpty(clip) ? "Idle" : clip;
            reviewTime = normalizedTime;
        }

        public void Draw(Rect rect, MythInterfaceTheme theme, bool reducedMotion)
        {
            SetVisible(true);
            float shownYaw = reviewLock ? reviewYaw : yaw;
            figure.localRotation = Quaternion.Euler(0f, shownYaw, 0f);
            camera.transform.localPosition = new Vector3(0f, 1.22f, 4.55f);
            camera.transform.LookAt(stage.transform.position + new Vector3(0f, 1.02f, 0f));
            if (animator != null)
            {
                if (reviewLock)
                {
                    animator.speed = 0f;
                    animator.Play(reviewPose, 0, Mathf.Repeat(reviewTime, 1f));
                    animator.Update(0f);
                }
                else animator.speed = reducedMotion ? 0f : 1f;
            }
            var view = new Rect(rect.x, rect.y, rect.width, rect.height - 34f);
            if (Event.current.type == EventType.Repaint && (renderedAt < 0f || Time.unscaledTime - renderedAt >= 1f / 30f))
            {
                camera.Render();
                renderedAt = Time.unscaledTime;
            }
            GUI.DrawTexture(view, texture, ScaleMode.ScaleToFit, false);
            if (!reviewLock && Event.current.type == EventType.MouseDrag && Event.current.button == 0 && view.Contains(Event.current.mousePosition))
            {
                yaw += Event.current.delta.x * 0.45f;
                Event.current.Use();
            }
            string[] labels = { "Idle", "Ready", "Strike", "Victory" };
            string[] clips = { "Idle", "Ready", "Attack", "Victory" };
            float width = (rect.width - 12f) / labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                if (theme.Button(new Rect(rect.x + i * (width + 4f), rect.yMax - 30f, width, 26f), labels[i]) && !reviewLock)
                {
                    pose = clips[i];
                    if (animator != null) animator.CrossFade(pose, 0.18f, 0);
                }
            }
        }

        public void Dispose()
        {
            stage.SetActive(false);
            camera.targetTexture = null;
            texture.Release();
            DestroyPreviewObject(texture);
            DestroyPreviewObject(stage);
        }

        public void SetVisible(bool visible)
        {
            if(stage.activeSelf==visible)return;
            stage.SetActive(visible);
            if(visible)renderedAt=-1;
        }

        private static void DestroyPreviewObject(UnityEngine.Object value)
        {
            if(Application.isPlaying)UnityEngine.Object.Destroy(value);
            else UnityEngine.Object.DestroyImmediate(value);
        }

        private void BuildCourt()
        {
            var marble = Stone(new Color(0.78f, 0.74f, 0.66f), 0.22f, 0.02f);
            var step = Stone(new Color(0.62f, 0.58f, 0.5f), 0.16f, 0.03f);
            var bronze = Stone(new Color(0.62f, 0.44f, 0.18f), 0.48f, 0.62f);
            Disc("Court", new Vector3(0f, -0.04f, 0.2f), 4.2f, 0.04f, marble);
            Disc("Pedestal", new Vector3(0f, 0.02f, 0f), 1.15f, 0.06f, marble);
            Disc("Bronze ring", new Vector3(0f, 0.09f, 0f), 0.92f, 0.012f, bronze);
            for (int side = -1; side <= 1; side += 2)
            {
                Column(side * 1.55f, -1.15f, marble, bronze);
                Column(side * 1.15f, -2.35f, step, bronze);
            }
            var lintel = Block("Lintel", new Vector3(0f, 3.15f, -1.15f), new Vector3(3.5f, 0.22f, 0.42f), marble);
            lintel.transform.localRotation = Quaternion.identity;
            Block("Rear step", new Vector3(0f, 0.08f, -2.2f), new Vector3(3.4f, 0.16f, 1.1f), step);
        }

        private void Column(float x, float z, Material shaft, Material capital)
        {
            Block("Column", new Vector3(x, 1.55f, z), new Vector3(0.28f, 3.1f, 0.28f), shaft);
            Block("Capital", new Vector3(x, 3.05f, z), new Vector3(0.46f, 0.16f, 0.46f), capital);
            Block("Base", new Vector3(x, 0.12f, z), new Vector3(0.4f, 0.12f, 0.4f), capital);
        }

        private void Disc(string name, Vector3 position, float diameter, float height, Material material)
        {
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = name;
            disc.transform.SetParent(stage.transform, false);
            disc.transform.localPosition = position;
            disc.transform.localScale = new Vector3(diameter, height, diameter);
            disc.layer = Layer;
            disc.GetComponent<MeshRenderer>().sharedMaterial = material;
            DestroyPreviewObject(disc.GetComponent<Collider>());
        }

        private GameObject Block(string name, Vector3 position, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(stage.transform, false);
            block.transform.localPosition = position;
            block.transform.localScale = scale;
            block.layer = Layer;
            block.GetComponent<MeshRenderer>().sharedMaterial = material;
            DestroyPreviewObject(block.GetComponent<Collider>());
            return block;
        }

        private static Material Stone(Color color, float gloss, float metal)
        {
            var material = new Material(Shader.Find("Standard"));
            material.color = color;
            material.SetFloat("_Glossiness", gloss);
            material.SetFloat("_Metallic", metal);
            return material;
        }

        private void AddLight(string name, Color color, float intensity, Vector3 euler, bool shadows)
        {
            var lightObject = new GameObject(name);
            lightObject.transform.SetParent(stage.transform, false);
            lightObject.transform.localRotation = Quaternion.Euler(euler);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.cullingMask = 1 << Layer;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            light.shadowStrength = 0.62f;
            light.shadowBias = 0.035f;
            lightObject.layer = Layer;
        }

        private static Material Gear(string prefix, float gloss)
        {
            var material = new Material(Shader.Find("Standard"));
            material.SetTexture("_MainTex", Resources.Load<Texture2D>("Commanders/FrontierCaptain/" + prefix + "_Albedo"));
            var normal = Resources.Load<Texture2D>("Commanders/FrontierCaptain/" + prefix + "_Normal");
            var metal = Resources.Load<Texture2D>("Commanders/FrontierCaptain/" + prefix + "_MetallicSmoothness");
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                material.EnableKeyword("_NORMALMAP");
            }
            if (metal != null)
            {
                material.SetTexture("_MetallicGlossMap", metal);
                material.EnableKeyword("_METALLICGLOSSMAP");
                material.SetFloat("_Metallic", 1f);
                material.SetFloat("_GlossMapScale", gloss);
            }
            return material;
        }

        private static void Dress(Transform root)
        {
            var body = Gear("FrontierCaptain", 0.42f);
            var shield = Gear("SuncrestAegis", 0.92f);
            var spear = Gear("SunforgedSpear", 0.72f);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                string name = renderer.gameObject.name;
                if (name.IndexOf("Aegis", System.StringComparison.OrdinalIgnoreCase) >= 0) renderer.sharedMaterial = shield;
                else if (name.IndexOf("Spear", System.StringComparison.OrdinalIgnoreCase) >= 0) renderer.sharedMaterial = spear;
                else renderer.sharedMaterial = body;
            }
        }

        /// <summary>
        /// Local Ione art-direction trial on the existing Frontier Captain mesh/materials only.
        /// Soft painterly albedo tint, warmer skin multiply, teal cloth lean, reduced metal sheen.
        /// Does not add hair, cloak geometry, brows, or a new roster entry.
        /// </summary>
        private static void DressIone(Transform root)
        {
            var body = Gear("FrontierCaptain", 0.18f);
            body.color = new Color(1.02f, 0.94f, 0.86f, 1f);
            body.SetColor("_Color", new Color(1.02f, 0.94f, 0.86f, 1f));
            body.SetFloat("_Metallic", 0.08f);
            body.SetFloat("_Glossiness", 0.16f);
            body.SetFloat("_GlossMapScale", 0.18f);
            var shield = Gear("SuncrestAegis", 0.55f);
            shield.color = new Color(0.95f, 0.88f, 0.62f, 1f);
            var spear = Gear("SunforgedSpear", 0.4f);
            spear.color = new Color(0.92f, 0.86f, 0.7f, 1f);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                string name = renderer.gameObject.name;
                if (name.IndexOf("Aegis", StringComparison.OrdinalIgnoreCase) >= 0) renderer.sharedMaterial = shield;
                else if (name.IndexOf("Spear", StringComparison.OrdinalIgnoreCase) >= 0) renderer.sharedMaterial = spear;
                else
                {
                    // Soft teal lean on cloth-facing body parts by name when present; else warm body.
                    if (name.IndexOf("Cloak", StringComparison.OrdinalIgnoreCase) >= 0
                        || name.IndexOf("Cape", StringComparison.OrdinalIgnoreCase) >= 0
                        || name.IndexOf("Cloth", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var cloth = new Material(body) { name = "Ione cloth trial" };
                        cloth.color = new Color(0.55f, 0.78f, 0.76f, 1f);
                        renderer.sharedMaterial = cloth;
                    }
                    else renderer.sharedMaterial = body;
                }
            }
        }

        public void ApplyIonePreview(bool enabled)
        {
            ionePreview = enabled;
            if (enabled) DressIone(figure);
            else Dress(figure);
            renderedAt = -1f;
        }

        public void SetReviewYaw(float yawDegrees)
        {
            yaw = yawDegrees;
            figure.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
        }

        public void PlayReviewPose(string clip, float normalizedTime = 0f, bool freeze = false)
        {
            pose = string.IsNullOrEmpty(clip) ? "Idle" : clip;
            if (animator == null) return;
            if (freeze)
            {
                animator.speed = 0f;
                animator.Play(pose, 0, Mathf.Repeat(normalizedTime, 1f));
                animator.Update(0f);
            }
            else
            {
                animator.speed = 1f;
                animator.CrossFade(pose, 0.12f, 0);
            }
        }

        public Texture2D CaptureStill(int width, int height, float yawDegrees, string clip, float distance, float heightBias)
        {
            figure.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            camera.transform.localPosition = new Vector3(0f, 1.22f + heightBias, distance);
            camera.transform.LookAt(stage.transform.position + new Vector3(0f, 1.02f, 0f));
            if (animator != null)
            {
                animator.speed = 0f;
                animator.Play(string.IsNullOrEmpty(clip) ? "Idle" : clip, 0, 0.08f);
                animator.Update(0f);
            }
            return RenderToTexture(width, height);
        }

        public Texture2D CaptureLiveFrame(int width, int height)
        {
            camera.transform.localPosition = new Vector3(0f, 1.22f, 4.55f);
            camera.transform.LookAt(stage.transform.position + new Vector3(0f, 1.02f, 0f));
            return RenderToTexture(width, height);
        }

        private Texture2D RenderToTexture(int width, int height)
        {
            // Soft shadows crash NullGfxDevice / headless batch; keep lighting identical without maps.
            var lights = stage.GetComponentsInChildren<Light>(true);
            var prior = new LightShadows[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                prior[i] = lights[i].shadows;
                lights[i].shadows = LightShadows.None;
            }
            var previous = camera.targetTexture;
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 1 };
            rt.Create();
            camera.targetTexture = rt;
            camera.Render();
            var previousActive = RenderTexture.active;
            RenderTexture.active = rt;
            var shot = new Texture2D(width, height, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            shot.Apply(false, false);
            RenderTexture.active = previousActive;
            camera.targetTexture = previous;
            rt.Release();
            DestroyPreviewObject(rt);
            for (int i = 0; i < lights.Length; i++) lights[i].shadows = prior[i];
            return shot;
        }

        public void StepAnimator(float delta)
        {
            if (animator == null) return;
            animator.speed = 1f;
            animator.Update(delta);
        }

        private static void SetLayer(Transform root)
        {
            root.gameObject.layer = Layer;
            foreach (Transform child in root) SetLayer(child);
        }
    }
}
