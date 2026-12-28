using DrawingHelper = HartUI.Helpers.DrawingHelper;

namespace Tests.Helpers
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class DrawingHelperTests
    {
        [TestCase(255, 0, 0, 0, 0, 0, 0)]
        [TestCase(128, 128, 128, 128, 0, 0, 128 / 255.0)]
        [TestCase(255, 255, 0, 0, 0, 1, 1)]
        [TestCase(255, 0, 255, 0, 120, 1, 1)]
        [TestCase(255, 0, 0, 255, 240, 1, 1)]
        [TestCase(128, 200, 50, 199, 300.4, 0.75, 200 / 255.0)]
        public void ColorToHSV(int a, int r, int g, int b, double expectedHue, double expectedSaturation, double expectedValue)
        {
            Color original = Color.FromArgb(a, r, g, b);

            DrawingHelper.ColorToHSV(original, out double hue, out double saturation, out double value);

            Assert.Multiple(() =>
            {
                Assert.That(hue, Is.EqualTo(expectedHue).Within(1e-9));
                Assert.That(saturation, Is.EqualTo(expectedSaturation).Within(1e-9));
                Assert.That(value, Is.EqualTo(expectedValue).Within(1e-9));

                Color result = DrawingHelper.ColorFromHSV(hue, saturation, value, original.A);
                Assert.That(result.ToArgb(), Is.EqualTo(original.ToArgb()));
            });
        }

        [TestCase(0, 255, 0, 0)]
        [TestCase(60, 255, 255, 0)]
        [TestCase(120, 0, 255, 0)]
        [TestCase(180, 0, 255, 255)]
        [TestCase(240, 0, 0, 255)]
        [TestCase(300, 255, 0, 255)]
        [TestCase(-120, 0, 0, 255)] // negative hue and hue above 360 should wrap
        [TestCase(480, 0, 255, 0)]
        public void ColorFromHSV(double hue, int r, int g, int b)
        {
            Color result = DrawingHelper.ColorFromHSV(hue, 1, 1);

            Assert.That(result.ToArgb(), Is.EqualTo(Color.FromArgb(r, g, b).ToArgb()));
        }

        [TestCase(0.5, 128)]
        [TestCase(2.0, 255)]
        [TestCase(-1.0, 0)]
        public void HsvToArgb(double value, int gray)
        {
            int result = DrawingHelper.HsvToArgb(200, 0, value, 255);

            Assert.That(result, Is.EqualTo(Color.FromArgb(gray, gray, gray).ToArgb()));
        }

        [TestCase(0.0, 10, 20, 30)]
        [TestCase(0.5, 60, 65, 70)]
        [TestCase(1.0, 110, 110, 110)]
        public void BlendColor(double fraction, int r, int g, int b)
        {
            Color result = DrawingHelper.BlendColor(Color.FromArgb(100, 10, 20, 30), 110, fraction);

            Assert.That(result.ToArgb(), Is.EqualTo(Color.FromArgb(100, r, g, b).ToArgb()));
        }

        [TestCase(0, 0)]
        [TestCase(255, 255)]
        [TestCase(100, 100)]
        public void PerceivedColorBrightness(int channel, double expected)
        {
            double result = DrawingHelper.PerceivedColorBrightness(Color.FromArgb(channel, channel, channel));

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(expected).Within(0.001f));
                Assert.That(DrawingHelper.PerceivedColorBrightness(Color.Yellow), Is.GreaterThan(DrawingHelper.PerceivedColorBrightness(Color.Blue)));
            });
        }

        [TestCase(0.0, 255, 0, 0)]
        [TestCase(-0.5, 128, 0, 0)]
        [TestCase(-2.0, 0, 0, 0)]
        [TestCase(0.5, 255, 128, 128)]
        [TestCase(2.0, 255, 255, 255)]
        public void ShiftColor(double delta, int r, int g, int b)
        {
            Color result = DrawingHelper.ShiftColor(Color.FromArgb(100, 255, 0, 0), delta);

            Assert.That(result.ToArgb(), Is.EqualTo(Color.FromArgb(100, r, g, b).ToArgb()));
        }

        [Test]
        public void FurthestColor()
        {
            Color near = Color.FromArgb(200, 200, 200);
            Color far = Color.FromArgb(0, 0, 0);

            Color red = Color.FromArgb(100, 0, 0);
            Color green = Color.FromArgb(0, 100, 0);

            Assert.Multiple(() =>
            {
                Assert.That(DrawingHelper.FurthestNonTransparentColor(near, far, Color.White), Is.EqualTo(far));
                Assert.That(DrawingHelper.FurthestNonTransparentColor(far, near, Color.White), Is.EqualTo(far));
                Assert.That(DrawingHelper.FurthestNonTransparentColor(red, green, Color.Black), Is.EqualTo(green));
            });
        }

        // Imaging

        [TestFixture]
        public class ImagingTests
        {
            [TestCase(KnownColor.Red)]
            [TestCase(KnownColor.Transparent)]
            public void CreateImageTint(KnownColor knownTargetTint)
            {
                Color targetTint = Color.FromKnownColor(knownTargetTint); // Color isn't a constant at compile time

                using var whiteBitmap = new Bitmap(1, 1);
                whiteBitmap.SetPixel(0, 0, Color.White);

                using var resultBitmap = new Bitmap(1, 1);
                using var g = Graphics.FromImage(resultBitmap);
                using var tintAttributes = DrawingHelper.Imaging.CreateTintImageAttributes(targetTint);

                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                g.DrawImage(whiteBitmap, new Rectangle(0, 0, 1, 1), 0, 0, 1, 1, GraphicsUnit.Pixel, tintAttributes);

                Color actual = resultBitmap.GetPixel(0, 0);
                Assert.That(actual.A, Is.EqualTo(targetTint.A));

                if (targetTint.A != 0) // drawing a fully transparent color loses its rgb values when read back
                {
                    Assert.That(actual.ToArgb(), Is.EqualTo(targetTint.ToArgb()));
                }
            }
        }
    }
}