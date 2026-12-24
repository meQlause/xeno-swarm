using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Tests.EditMode
{
    public class WeaponPortraitTests
    {
        private const int Width = 96;
        private const int Height = 60;
        private const byte Covered = 128;
        private const int LeastFilled = 290;

        [TestCase(WeaponIds.Pistol)]
        [TestCase("rifle")]
        [TestCase("shotgun")]
        [TestCase("launcher")]
        [TestCase("railgun")]
        [TestCase("flamer")]
        [TestCase("arcgun")]
        [TestCase("cryo")]
        [TestCase("sawlauncher")]
        [TestCase("minigun")]
        [TestCase("minelayer")]
        [TestCase("blackhole")]
        [TestCase("drone")]
        public void EveryWeaponFillsItsPictureWithoutTouchingTheEdge(string weaponId)
        {
            var pixels = Photograph(weaponId);
            var filled = 0;
            for (var index = 0; index < pixels.Length; index++)
            {
                var column = index % Width;
                var row = index / Width;
                var isEdge = column == 0 || row == 0 || column == Width - 1 || row == Height - 1;
                var isFilled = pixels[index].a > Covered;
                Assert.IsFalse(isEdge && isFilled, $"{weaponId} is cut off at {column}, {row}");
                filled += isFilled ? 1 : 0;
            }

            Assert.Greater(filled, LeastFilled);
        }

        [Test]
        public void PistolPointsRightWithItsGripDown()
        {
            var pixels = Photograph(WeaponIds.Pistol);
            var whole = MeanRow(pixels, 0);
            Assert.Greater(MeanRow(pixels, Width * 3 / 5), whole);
        }

        private static float MeanRow(Color32[] pixels, int firstColumn)
        {
            var total = 0;
            var count = 0;
            for (var index = 0; index < pixels.Length; index++)
            {
                if (index % Width >= firstColumn && pixels[index].a > Covered)
                {
                    total += index / Width;
                    count++;
                }
            }

            return (float)total / count;
        }

        private static Color32[] Photograph(string weaponId)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore("Needs a graphics device.");
            }

            var set = WeaponPortraitSet.Load();
            var portrait = new WeaponPortrait(set.Shading, Width, Height);
            portrait.Show(new WeaponShape(set.ModelOf(weaponId)));
            portrait.Draw(Vector3.zero, Color.cyan);
            var copy = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            RenderTexture.active = (RenderTexture)portrait.Texture;
            copy.ReadPixels(new Rect(0f, 0f, Width, Height), 0, 0);
            RenderTexture.active = null;
            var pixels = copy.GetPixels32();
            Object.DestroyImmediate(copy);
            portrait.Release();
            return pixels;
        }
    }
}
