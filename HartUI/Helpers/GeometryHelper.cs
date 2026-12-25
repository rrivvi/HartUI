using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace HartUI.Helpers
{
    public static class GeometryHelper
    {
        public static PointF Lerp(PointF a, PointF b, float t)
        {
            return new PointF(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        }

        public static PointF Normalize(PointF point)
        {
            float length = (float)Math.Sqrt(point.X * point.X + point.Y * point.Y);
            return new PointF(point.X / length, point.Y / length);
        }

        public static float Distance(PointF a, PointF b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public static double Clamp(double value, double min, double max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        private const float DegToRadF = 0.017453292519943295769236907684886f;
        private const double DegToRadD = 0.017453292519943295769236907684886d;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PointF PointOnCircle(float centerX, float centerY, float radius, float angleInDegrees)
        {
            float angleInRadians = angleInDegrees * DegToRadF;
            float cos = (float)Math.Cos(angleInRadians);
            float sin = (float)Math.Sin(angleInRadians);

            return new PointF(centerX + radius * cos, centerY + radius * sin);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PointF RotatePoint(PointF origin, PointF point, float angleDegrees)
        {
            double angleRadians = angleDegrees * DegToRadD;
            float cosA = (float)Math.Cos(angleRadians);
            float sinA = (float)Math.Sin(angleRadians);

            float dx = point.X - origin.X;
            float dy = point.Y - origin.Y;

            return new PointF(
                dx * cosA - dy * sinA + origin.X,
                dx * sinA + dy * cosA + origin.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float DistanceSquared(PointF p1, PointF p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            return dx * dx + dy * dy;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PointF ClosestPointOnSegment(PointF p, PointF a, PointF b, out float distanceSquared)
        {
            float abx = b.X - a.X;
            float aby = b.Y - a.Y;
            float apx = p.X - a.X;
            float apy = p.Y - a.Y;

            float ab2 = abx * abx + aby * aby;
            if (ab2 <= 0f)
            {
                distanceSquared = DistanceSquared(p, a);
                return a;
            }

            float t = (apx * abx + apy * aby) / ab2;
            if (t <= 0f)
            {
                distanceSquared = DistanceSquared(p, a);
                return a;
            }

            if (t >= 1f)
            {
                distanceSquared = DistanceSquared(p, b);
                return b;
            }

            float x = a.X + abx * t;
            float y = a.Y + aby * t;

            float dx = p.X - x;
            float dy = p.Y - y;
            distanceSquared = dx * dx + dy * dy;

            return new PointF(x, y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PointF ClosestPointOnTriangle(PointF p, PointF a, PointF b, PointF c)
        {
            PointF best = ClosestPointOnSegment(p, a, b, out float bestD);

            PointF q = ClosestPointOnSegment(p, b, c, out float d);
            if (d < bestD)
            {
                best = q;
                bestD = d;
            }

            q = ClosestPointOnSegment(p, c, a, out d);
            if (d < bestD)
            {
                best = q;
            }

            return best;
        }

        public static bool PointInTriangle(PointF p, PointF p0, PointF p1, PointF p2)
        {
            float s = p0.Y * p2.X - p0.X * p2.Y + (p2.Y - p0.Y) * p.X + (p0.X - p2.X) * p.Y;
            float t = p0.X * p1.Y - p0.Y * p1.X + (p0.Y - p1.Y) * p.X + (p1.X - p0.X) * p.Y;

            if (s < 0 != t < 0)
            {
                return false;
            }

            float A = -p1.Y * p2.X + p0.Y * (p2.X - p1.X) + p0.X * (p1.Y - p2.Y) + p1.X * p2.Y;
            float st = s + t;

            return A < 0
                ? (s <= 0 && st >= A)
                : (s >= 0 && st <= A);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void BarycentricCoords(PointF p, PointF a, PointF b, PointF c,
            out float w1, out float w2, out float w3)
        {
            float denom = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y);
            float invDenom = 1f / denom;

            w1 = ((b.Y - c.Y) * (p.X - c.X) + (c.X - b.X) * (p.Y - c.Y)) * invDenom;
            w2 = ((c.Y - a.Y) * (p.X - c.X) + (a.X - c.X) * (p.Y - c.Y)) * invDenom;
            w3 = 1f - w1 - w2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryBarycentricCoords(PointF p, PointF a, PointF b, PointF c, out float w1, out float w2, out float w3)
        {
            BarycentricCoords(p, a, b, c, out w1, out w2, out w3);
            return w1 >= 0f && w2 >= 0f && w3 >= 0f;
        }
    }
}
