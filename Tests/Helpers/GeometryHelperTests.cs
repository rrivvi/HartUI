using GeometryHelper = HartUI.Helpers.GeometryHelper;

namespace Tests.Helpers
{
    [TestFixture]
    public class GeometryHelperTests
    {
        private static readonly PointF A = new(0, 0);
        private static readonly PointF B = new(4, 0);
        private static readonly PointF C = new(0, 4);

        private static void AssertPoint(PointF actual, PointF expected)
        {
            Assert.That(actual.X, Is.EqualTo(expected.X).Within(0.001f));
            Assert.That(actual.Y, Is.EqualTo(expected.Y).Within(0.001f));
        }

        [TestCase(0f, 0, 0)]
        [TestCase(0.5f, 5, 10)]
        [TestCase(1f, 10, 20)]
        public void Lerp(float t, float expectedX, float expectedY)
        {
            var result = GeometryHelper.Lerp(new PointF(0, 0), new PointF(10, 20), t);

            AssertPoint(result, new PointF(expectedX, expectedY));
        }

        [TestCase(3, 4, 0.6f, 0.8f)]
        [TestCase(-5, 0, -1, 0)]
        [TestCase(0, 2, 0, 1)]
        public void Normalize(float x, float y, float expectedX, float expectedY)
        {
            var result = GeometryHelper.Normalize(new PointF(x, y));

            AssertPoint(result, new PointF(expectedX, expectedY));
        }

        [TestCase(0, 0, 3, 4, 5)]
        [TestCase(-1, -1, 2, 3, 5)]
        [TestCase(2, 2, 2, 2, 0)]
        public void Distance(float x1, float y1, float x2, float y2, float expected)
        {
            float result = GeometryHelper.Distance(new PointF(x1, y1), new PointF(x2, y2));

            Assert.That(result, Is.EqualTo(expected).Within(0.001f));
        }

        [TestCase(0, 0, 3, 4, 25)]
        [TestCase(-1, -1, 2, 3, 25)]
        [TestCase(2, 2, 2, 2, 0)]
        public void DistanceSquared(float x1, float y1, float x2, float y2, float expected)
        {
            float result = GeometryHelper.DistanceSquared(new PointF(x1, y1), new PointF(x2, y2));

            Assert.That(result, Is.EqualTo(expected).Within(0.001f));
        }

        [TestCase(256, 0, 255, 255)]
        [TestCase(-1, 0, 255, 0)]
        [TestCase(128, 0, 255, 128)]
        public void Clamp(int value, int min, int max, int expected)
        {
            Assert.That(GeometryHelper.Clamp(value, min, max), Is.EqualTo(expected));
        }

        [TestCase(0, 15, 20)]
        [TestCase(90, 10, 25)]
        [TestCase(180, 5, 20)]
        public void PointOnCircle(float angle, float expectedX, float expectedY)
        {
            var result = GeometryHelper.PointOnCircle(10, 20, 5, angle);

            AssertPoint(result, new PointF(expectedX, expectedY));
        }

        [TestCase(0, 0, 1, 0, 90, 0, 1)]
        [TestCase(0, 0, 1, 0, 180, -1, 0)]
        [TestCase(1, 1, 2, 1, 90, 1, 2)]
        public void RotatePoint(float centerX, float centerY, float x, float y, float angle, float expectedX, float expectedY)
        {
            var result = GeometryHelper.RotatePoint(new PointF(centerX, centerY), new PointF(x, y), angle);

            AssertPoint(result, new PointF(expectedX, expectedY));
        }

        [TestCase(2, 3, 2, 0, 9)]
        [TestCase(-3, 4, 0, 0, 25)]
        [TestCase(7, 4, 4, 0, 25)]
        public void ClosestPointOnSegment(float x, float y, float expectedX, float expectedY, float expectedDistanceSquared)
        {
            var result = GeometryHelper.ClosestPointOnSegment(new PointF(x, y), A, B, out float distanceSquared);

            Assert.Multiple(() =>
            {
                AssertPoint(result, new PointF(expectedX, expectedY));
                Assert.That(distanceSquared, Is.EqualTo(expectedDistanceSquared).Within(0.001f));
            });
        }

        [TestCase(3, 3, 2, 2)]
        [TestCase(-3, -4, 0, 0)]
        public void ClosestPointOnTriangle(float x, float y, float expectedX, float expectedY)
        {
            var result = GeometryHelper.ClosestPointOnTriangle(new PointF(x, y), A, B, C);

            AssertPoint(result, new PointF(expectedX, expectedY));
        }

        [TestCase(1, 1, true)]
        [TestCase(5, 5, false)]
        [TestCase(-1, 1, false)]
        public void PointInTriangle(float x, float y, bool expected)
        {
            bool result = GeometryHelper.PointInTriangle(new PointF(x, y), A, B, C);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1, 1, 0.5f, 0.25f, 0.25f)]
        [TestCase(2, 1, 0.25f, 0.5f, 0.25f)]
        [TestCase(1, 2, 0.25f, 0.25f, 0.5f)]
        public void BarycentricCoords(float x, float y, float expected1, float expected2, float expected3)
        {
            GeometryHelper.BarycentricCoords(new PointF(x, y), A, B, C, out float w1, out float w2, out float w3);

            Assert.Multiple(() =>
            {
                Assert.That(w1, Is.EqualTo(expected1).Within(0.001f));
                Assert.That(w2, Is.EqualTo(expected2).Within(0.001f));
                Assert.That(w3, Is.EqualTo(expected3).Within(0.001f));
            });
        }

        [TestCase(1, 1, true)]
        [TestCase(5, 5, false)]
        [TestCase(-1, 1, false)]
        public void TryBarycentricCoords(float x, float y, bool expected)
        {
            // weights are tested by the BarycentricCoords test
            bool result = GeometryHelper.TryBarycentricCoords(new PointF(x, y), A, B, C, out _, out _, out _);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}