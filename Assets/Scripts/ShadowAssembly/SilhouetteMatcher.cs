using UnityEngine;

namespace ShadowAssembly
{
    public static class SilhouetteMatcher
    {
        public static float IntersectionOverUnion(Texture2D shadow, Texture2D target, float threshold = 0.5f)
        {
            if (shadow == null || target == null) return 0f;
            if (shadow.width != target.width || shadow.height != target.height) return 0f;

            var a = shadow.GetPixels32();
            var b = target.GetPixels32();
            var cut = (byte)Mathf.RoundToInt(Mathf.Clamp01(threshold) * 255f);

            int intersection = 0;
            int union = 0;
            for (int i = 0; i < a.Length; i++)
            {
                bool inA = a[i].r < cut;
                bool inB = b[i].r < cut;
                if (inA && inB) intersection++;
                if (inA || inB) union++;
            }
            return union == 0 ? 0f : (float)intersection / union;
        }

        public static Texture2D ReadBack(RenderTexture source)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = source;
            var result = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            result.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            result.Apply();
            RenderTexture.active = previous;
            return result;
        }
    }
}
