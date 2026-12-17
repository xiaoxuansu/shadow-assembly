using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ShadowAssembly
{
    public sealed class ShadowCaptureRig : MonoBehaviour
    {
        public const string DefaultShadowPartsLayerName = "ShadowParts";

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Transform lamp;
        [SerializeField] private Camera captureCamera;
        [SerializeField] private string shadowPartsLayerName = DefaultShadowPartsLayerName;
        [SerializeField] private Vector2Int resolution = new Vector2Int(256, 256);
        [SerializeField, Min(0.01f)] private float orthographicSize = 0.75f;
        [SerializeField, Min(0.001f)] private float nearClipPlane = 0.05f;
        [SerializeField, Min(0.01f)] private float farClipPlane = 10f;
        [SerializeField] private Material silhouetteMaterial;
        [SerializeField] private Renderer silhouetteDisplay;

        private readonly List<Renderer> silhouetteRenderers = new List<Renderer>();
        private readonly List<Material[]> originalMaterials = new List<Material[]>();
        private RenderTexture captureTexture;
        private Material ownedSilhouetteMaterial;
        private bool missingLayerReported;

        public Transform Lamp => lamp;
        public RenderTexture CaptureTexture => captureTexture;
        public int ShadowPartsLayer => LayerMask.NameToLayer(shadowPartsLayerName);

        public void SetSilhouetteRenderers(IEnumerable<Renderer> renderers)
        {
            silhouetteRenderers.Clear();
            if (renderers == null) return;
            foreach (var candidate in renderers)
            {
                if (candidate != null) silhouetteRenderers.Add(candidate);
            }
        }

        public void SetResolution(int width, int height)
        {
            if (width <= 0 || height <= 0) return;
            if (resolution.x == width && resolution.y == height && captureTexture != null) return;
            resolution = new Vector2Int(width, height);
            ReleaseCaptureTexture();
        }

        public Texture2D Capture()
        {
            if (!EnsureReady()) return null;

            SwapToSilhouetteMaterial();
            try
            {
                captureCamera.Render();
            }
            finally
            {
                RestoreOriginalMaterials();
            }

            return SilhouetteMatcher.ReadBack(captureTexture);
        }

        public float MeasureMatch(Texture2D targetMask)
        {
            if (targetMask == null) return 0f;
            if (!targetMask.isReadable)
            {
                Debug.LogWarning($"[ShadowAssembly] Target mask '{targetMask.name}' needs Read/Write enabled in its import settings.");
                return 0f;
            }

            SetResolution(targetMask.width, targetMask.height);
            var shadow = Capture();
            if (shadow == null) return 0f;
            try
            {
                return SilhouetteMatcher.IntersectionOverUnion(shadow, targetMask);
            }
            finally
            {
                DestroyOwnedObject(shadow);
            }
        }

        private bool EnsureReady()
        {
            var silhouette = ResolveSilhouetteMaterial();
            if (silhouette == null)
            {
                Debug.LogError("[ShadowAssembly] No unlit shader found for the silhouette material; assign one on ShadowCaptureRig.");
                return false;
            }

            EnsureCamera();
            EnsureCaptureTexture();
            return true;
        }

        private void EnsureCamera()
        {
            if (captureCamera == null)
            {
                var cameraObject = new GameObject("ShadowCaptureCamera");
                cameraObject.transform.SetParent(lamp != null ? lamp : transform, false);
                captureCamera = cameraObject.AddComponent<Camera>();
            }

            int layer = ShadowPartsLayer;
            if (layer < 0 && !missingLayerReported)
            {
                missingLayerReported = true;
                Debug.LogWarning($"[ShadowAssembly] Layer '{shadowPartsLayerName}' is not defined in Tags and Layers; the capture will be empty.");
            }

            captureCamera.enabled = false;
            captureCamera.orthographic = true;
            captureCamera.orthographicSize = orthographicSize;
            captureCamera.nearClipPlane = nearClipPlane;
            captureCamera.farClipPlane = farClipPlane;
            captureCamera.clearFlags = CameraClearFlags.SolidColor;
            captureCamera.backgroundColor = Color.white;
            captureCamera.cullingMask = layer >= 0 ? 1 << layer : 0;
            captureCamera.allowHDR = false;
            captureCamera.allowMSAA = false;
            captureCamera.stereoTargetEye = StereoTargetEyeMask.None;

            var cameraData = captureCamera.GetUniversalAdditionalCameraData();
            cameraData.renderShadows = false;
            cameraData.renderPostProcessing = false;
        }

        private void EnsureCaptureTexture()
        {
            if (captureTexture == null)
            {
                captureTexture = new RenderTexture(resolution.x, resolution.y, 16, RenderTextureFormat.ARGB32)
                {
                    name = "ShadowCapture",
                    antiAliasing = 1,
                    filterMode = FilterMode.Point
                };
                captureTexture.Create();

                if (silhouetteDisplay != null) silhouetteDisplay.material.mainTexture = captureTexture;
            }

            captureCamera.targetTexture = captureTexture;
        }

        private Material ResolveSilhouetteMaterial()
        {
            if (silhouetteMaterial != null) return silhouetteMaterial;
            if (ownedSilhouetteMaterial != null) return ownedSilhouetteMaterial;

            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) return null;

            ownedSilhouetteMaterial = new Material(shader) { name = "ShadowSilhouette" };
            if (ownedSilhouetteMaterial.HasProperty(BaseColorId)) ownedSilhouetteMaterial.SetColor(BaseColorId, Color.black);
            if (ownedSilhouetteMaterial.HasProperty(ColorId)) ownedSilhouetteMaterial.SetColor(ColorId, Color.black);
            return ownedSilhouetteMaterial;
        }

        private void SwapToSilhouetteMaterial()
        {
            var silhouette = ResolveSilhouetteMaterial();
            originalMaterials.Clear();
            foreach (var target in silhouetteRenderers)
            {
                if (target == null)
                {
                    originalMaterials.Add(null);
                    continue;
                }

                var originals = target.sharedMaterials;
                originalMaterials.Add(originals);
                var replacements = new Material[Mathf.Max(1, originals.Length)];
                for (int i = 0; i < replacements.Length; i++) replacements[i] = silhouette;
                target.sharedMaterials = replacements;
            }
        }

        private void RestoreOriginalMaterials()
        {
            for (int i = 0; i < silhouetteRenderers.Count && i < originalMaterials.Count; i++)
            {
                var target = silhouetteRenderers[i];
                var originals = originalMaterials[i];
                if (target != null && originals != null) target.sharedMaterials = originals;
            }
            originalMaterials.Clear();
        }

        private void ReleaseCaptureTexture()
        {
            if (captureTexture == null) return;
            if (captureCamera != null && captureCamera.targetTexture == captureTexture) captureCamera.targetTexture = null;
            captureTexture.Release();
            DestroyOwnedObject(captureTexture);
            captureTexture = null;
        }

        private void OnDestroy()
        {
            ReleaseCaptureTexture();
            if (ownedSilhouetteMaterial != null) DestroyOwnedObject(ownedSilhouetteMaterial);
            ownedSilhouetteMaterial = null;
        }

        private static void DestroyOwnedObject(Object owned)
        {
            if (owned == null) return;
            if (Application.isPlaying) Destroy(owned);
            else DestroyImmediate(owned);
        }
    }
}
