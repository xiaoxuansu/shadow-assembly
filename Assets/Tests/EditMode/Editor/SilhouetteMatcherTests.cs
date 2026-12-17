using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace ShadowAssembly.Tests
{
    public sealed class SilhouetteMatcherTests
    {
        private const int Size = 16;
        private static readonly Color32 Ink = new Color32(0, 0, 0, 255);
        private static readonly Color32 Paper = new Color32(255, 255, 255, 255);

        private readonly List<Texture2D> createdTextures = new List<Texture2D>();

        [TearDown]
        public void DestroyCreatedTextures()
        {
            foreach (var texture in createdTextures)
            {
                if (texture != null) Object.DestroyImmediate(texture);
            }
            createdTextures.Clear();
        }

        [Test]
        public void IdenticalMasksScoreOne()
        {
            var shadow = CreateMask(Size, new RectInt(2, 3, 6, 9));
            var target = CreateMask(Size, new RectInt(2, 3, 6, 9));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void DisjointMasksScoreZero()
        {
            var shadow = CreateMask(Size, new RectInt(0, 0, 4, 4));
            var target = CreateMask(Size, new RectInt(8, 8, 4, 4));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(0f));
        }

        [Test]
        public void HalfShiftedStripesScoreOneThird()
        {
            var shadow = CreateMask(Size, new RectInt(0, 0, 8, Size));
            var target = CreateMask(Size, new RectInt(4, 0, 8, Size));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(1f / 3f).Within(1e-5f));
        }

        [Test]
        public void ContainedMaskScoresAreaRatio()
        {
            var shadow = CreateMask(Size, new RectInt(0, 0, Size, Size));
            var target = CreateMask(Size, new RectInt(4, 4, 8, 8));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(0.25f).Within(1e-5f));
        }

        [Test]
        public void ScoreIsSymmetric()
        {
            var first = CreateMask(Size, new RectInt(1, 1, 7, 5));
            var second = CreateMask(Size, new RectInt(3, 2, 9, 9));

            Assert.That(
                SilhouetteMatcher.IntersectionOverUnion(first, second),
                Is.EqualTo(SilhouetteMatcher.IntersectionOverUnion(second, first)).Within(1e-6f));
        }

        [Test]
        public void TwoEmptyMasksScoreZero()
        {
            var shadow = CreateMask(Size, new RectInt(0, 0, 0, 0));
            var target = CreateMask(Size, new RectInt(0, 0, 0, 0));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(0f));
        }

        [Test]
        public void MismatchedSizesScoreZero()
        {
            var shadow = CreateMask(Size, new RectInt(0, 0, 8, 8));
            var target = CreateMask(Size * 2, new RectInt(0, 0, 8, 8));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target), Is.EqualTo(0f));
        }

        [Test]
        public void NullMasksScoreZero()
        {
            var mask = CreateMask(Size, new RectInt(0, 0, 8, 8));

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(null, mask), Is.EqualTo(0f));
            Assert.That(SilhouetteMatcher.IntersectionOverUnion(mask, null), Is.EqualTo(0f));
        }

        [Test]
        public void GrayPixelsFollowTheThreshold()
        {
            var gray = new Color32(100, 100, 100, 255);
            var shadow = CreateFilledMask(Size, gray);
            var target = CreateFilledMask(Size, Ink);

            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target, 0.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(SilhouetteMatcher.IntersectionOverUnion(shadow, target, 0.3f), Is.EqualTo(0f));
        }

        private Texture2D CreateMask(int size, RectInt inked)
        {
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = inked.Contains(new Vector2Int(x, y)) ? Ink : Paper;
                }
            }
            return CreateTexture(size, pixels);
        }

        private Texture2D CreateFilledMask(int size, Color32 color)
        {
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            return CreateTexture(size, pixels);
        }

        private Texture2D CreateTexture(int size, Color32[] pixels)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            createdTextures.Add(texture);
            return texture;
        }
    }
}
