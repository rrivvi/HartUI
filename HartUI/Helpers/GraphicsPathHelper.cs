using HartUI.Misc.Internal;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using static HartUI.Helpers.GeometryHelper;

namespace HartUI.Helpers
{
    public static class GraphicsPathHelper
    {
        static GraphicsPathHelper()
        {
            PreloadedForms.TryPreloadForms();
            HandCursorFix.TryEnableModernCursor();
            InputManager.TryInstallInputModalityFilter();
        }

        public static GraphicsPath RoundHexagon(Rectangle bounds, float rounding)
        {
            GraphicsPath path = new GraphicsPath();

            // so it doesnt crash (negative values also dont crash so thats cool)
            rounding = Math.Min(rounding, Math.Min(bounds.Width, bounds.Height) / 4f);

            PointF[] points = new PointF[6];
            float width = bounds.Width;
            float height = bounds.Height;

            points[0] = new PointF(bounds.X + width / 2, bounds.Y); // t
            points[1] = new PointF(bounds.X + width, bounds.Y + height / 4); // tr
            points[2] = new PointF(bounds.X + width, bounds.Y + 3 * height / 4); // br
            points[3] = new PointF(bounds.X + width / 2, bounds.Y + height); // b
            points[4] = new PointF(bounds.X, bounds.Y + 3 * height / 4); // bl
            points[5] = new PointF(bounds.X, bounds.Y + height / 4); // tl

            for (int i = 0; i < points.Length; i++)
            {
                // i did Beziers becuase Arcs are PAINN

                PointF current = points[i];
                PointF previous = points[(i - 1 + points.Length) % points.Length];
                PointF next = points[(i + 1) % points.Length];

                PointF dirToPrev = Normalize(new PointF(previous.X - current.X, previous.Y - current.Y));
                PointF dirToNext = Normalize(new PointF(next.X - current.X, next.Y - current.Y));

                PointF arcStart = new PointF(current.X + dirToPrev.X * rounding, current.Y + dirToPrev.Y * rounding);
                PointF arcEnd = new PointF(current.X + dirToNext.X * rounding, current.Y + dirToNext.Y * rounding);

                PointF control1 = new PointF(current.X + dirToPrev.X * (rounding / 2), current.Y + dirToPrev.Y * (rounding / 2));
                PointF control2 = new PointF(current.X + dirToNext.X * (rounding / 2), current.Y + dirToNext.Y * (rounding / 2));

                if (i == 0)
                {
                    path.StartFigure();
                }

                path.AddBezier(arcStart, control1, control2, arcEnd);
            }

            path.CloseFigure();
            return path;
        }

        public static GraphicsPath RoundRect(Rectangle rectangle, int borderRadius)
        {
            return RoundRect(rectangle, new Padding(borderRadius));
        }

        public static GraphicsPath RoundRect(RectangleF rectangle, int borderRadius)
        {
            return RoundRect(rectangle, new Padding(borderRadius));
        }

        public static GraphicsPath RoundRect(RectangleF rectangle, Padding borderRadius)
        {
            GraphicsPath path = new GraphicsPath();

            float diameter1 = checked(borderRadius.Top * 2);
            AddArc(rectangle.X, rectangle.Y, diameter1, 180f, 90f);

            float diameter2 = checked(borderRadius.Left * 2);
            AddArc(rectangle.Right - diameter2, rectangle.Y, diameter2, 270f, 90f);

            float diameter3 = checked(borderRadius.Bottom * 2);
            AddArc(rectangle.Right - diameter3, rectangle.Bottom - diameter3, diameter3, 0.0f, 90f);

            float diameter4 = checked(borderRadius.Right * 2);
            AddArc(rectangle.X, rectangle.Bottom - diameter4, diameter4, 90f, 90f);

            path.CloseFigure();
            return path;

            void AddArc(float x, float y, float diameter, float startAngle, float sweepAngle)
            {
                if (diameter > 0.0f)
                {
                    RectangleF rect = new RectangleF(x, y, diameter, diameter);
                    path.AddArc(rect, startAngle, sweepAngle);
                }
                else
                    path.AddLine(x, y, x + 0.01f, y);
            }
        }

        public static GraphicsPath Checkmark(Rectangle area)
        {
            GraphicsPath path = new GraphicsPath();

            Point[] points = new Point[]
            {
            new Point(area.Left + (int)(area.Width * 0.25), area.Top + (int)(area.Height * 0.5)),
            new Point(area.Left + (int)(area.Width * 0.45), area.Top + (int)(area.Height * 0.7)),
            new Point(area.Right - (int)(area.Width * 0.3), area.Top + (int)(area.Height * 0.3))
            };

            path.AddLines(points);

            return path;
        }

        public static GraphicsPath Checkmark(RectangleF area, Point symbolsOffset)
        {
            GraphicsPath path = new GraphicsPath();

            area.Offset(symbolsOffset);

            PointF[] points = new PointF[]
            {
            new PointF(area.Left + (int)(area.Width * 0.25), area.Top + (int)(area.Height * 0.5)),
            new PointF(area.Left + (int)(area.Width * 0.45), area.Top + (int)(area.Height * 0.7)),
            new PointF(area.Right - (int)(area.Width * 0.3), area.Top + (int)(area.Height * 0.3))
            };

            path.AddLines(points);

            return path;
        }

        public static GraphicsPath Crossmark(Rectangle rect)
        {
            Rectangle area = rect;
            int WidthBeforeScale = area.Width;
            area.Width = (int)Math.Round(area.Width * 0.7f, 0);
            area.Height = area.Width;

            int WidthAfterScale = area.Width;
            int WidthDifference = WidthBeforeScale - WidthAfterScale;

            area.Offset(WidthDifference / 2, 1 + WidthDifference / 2);

            GraphicsPath path = new GraphicsPath();

            Point[] points = new Point[]
            {
            new Point(area.Left, area.Top),
            new Point(area.Right, area.Bottom)
            };

            path.AddLines(points);

            GraphicsPath path2 = new GraphicsPath();

            Point[] points2 = new Point[]
            {
            new Point(area.Left, area.Bottom),
            new Point(area.Right, area.Top)
            };

            path2.AddLines(points2);

            path.AddPath(path2, false);

            return path;
        }

        public static GraphicsPath Crossmark(RectangleF rect, Point symbolsOffset)
        {
            RectangleF area = rect;
            area.Offset(symbolsOffset);
            float WidthBeforeScale = area.Width;
            area.Width = (int)Math.Round(area.Width * 0.7f, 0);
            area.Height = area.Width;

            float WidthAfterScale = area.Width;
            float WidthDifference = WidthBeforeScale - WidthAfterScale;

            area.Offset(WidthDifference / 2, 1 + WidthDifference / 2);

            GraphicsPath path = new GraphicsPath();

            PointF[] points = new PointF[]
            {
            new PointF(area.Left, area.Top),
            new PointF(area.Right, area.Bottom)
            };

            path.AddLines(points);

            GraphicsPath path2 = new GraphicsPath();

            PointF[] points2 = new PointF[]
            {
            new PointF(area.Left, area.Bottom),
            new PointF(area.Right, area.Top)
            };

            path2.AddLines(points2);

            path.AddPath(path2, false);

            return path;
        }

        public static GraphicsPath Plus(Rectangle rect)
        {
            Rectangle area = rect;
            int widthBeforeScale = area.Width;
            area.Width = (int)Math.Round(area.Width * 0.7f, 0);
            area.Height = area.Width;

            int widthAfterScale = area.Width;
            int widthDifference = widthBeforeScale - widthAfterScale;

            area.Offset(widthDifference / 2, 1 + widthDifference / 2);

            GraphicsPath path = new GraphicsPath();

            Point[] horizontalPoints = new Point[]
{
        new Point(area.Left, area.Top + area.Height / 2),
        new Point(area.Right, area.Top + area.Height / 2)
};

            path.AddLines(horizontalPoints);

            GraphicsPath path2 = new GraphicsPath();

            Point[] verticalPoints = new Point[]
{
        new Point(area.Left + area.Width / 2, area.Top),
        new Point(area.Left + area.Width / 2, area.Bottom)
};

            path2.AddLines(verticalPoints);
            path.AddPath(path2, false);

            return path;
        }

        public static GraphicsPath LeftArrow(Rectangle rectangle)
        {
            GraphicsPath path = new GraphicsPath();

            Point[] points =
            {
            new Point(rectangle.Right, rectangle.Top),
            new Point(rectangle.Left, rectangle.Top + rectangle.Height / 2),
            new Point(rectangle.Right, rectangle.Bottom)
        };

            path.AddPolygon(points);

            return path;
        }

        public static GraphicsPath RoundTriangle(Rectangle rect, int rounding, bool pointingDown = false)
        {
            GraphicsPath gp = new GraphicsPath();
            rounding *= 3;

            // all sides even
            rect.Width = Math.Min(rect.Height, rect.Width);
            rect.Height = rect.Width;
            int oneEighthWidth = rect.Width / 8;
            if (pointingDown)
            {
                rect.Height = rect.Height - oneEighthWidth;
                rect.Y += oneEighthWidth + 1;
                rect.X += 1;
            }
            else
            {
                rect.Width = rect.Width - oneEighthWidth;
                rect.Y += oneEighthWidth;
            }

            // note: if `pointingDown == true`, middleLeft is actually the topLeft (and rightTop doesn't change)Z
            PointF middleLeft = pointingDown ? new PointF(rect.X, rect.Y) : new PointF(rect.X, rect.Y + rect.Height / 2f);
            PointF rightTop = new PointF(rect.X + rect.Width, rect.Y);
            PointF rightBottom = pointingDown ? new PointF(rect.X + (rect.Width / 2), rect.Y + rect.Height) : new PointF(rect.X + rect.Width, rect.Y + rect.Height);

            // false
            //    X
            //  X X
            //    X

            // true
            // XXXXX
            //  X X
            //   X


            // all sides even = only one distance to calc
            // ^ operator cant be used on floats so:
            float d1 = (rightBottom.X - middleLeft.X);
            d1 *= d1;
            float d2 = (rightBottom.Y - middleLeft.Y);
            d2 *= d2;
            var sideLength = (float)Math.Sqrt(d1 + d2); // distance between 2 points

            // start / end
            PointF topRight = Lerp(middleLeft, rightBottom, rounding / sideLength);
            PointF rightToTop = Lerp(rightBottom, middleLeft, rounding / sideLength);

            PointF rightToLeft = Lerp(rightBottom, rightTop, rounding / sideLength);
            PointF leftToRight = Lerp(rightTop, rightBottom, rounding / sideLength);

            PointF leftToTop = Lerp(rightTop, middleLeft, rounding / sideLength);
            PointF topToLeft = Lerp(middleLeft, rightTop, rounding / sideLength);


            // similar to hexagon, arcs are pain.. beziers to the rescue
            gp.AddLine(topRight, rightToTop);
            gp.AddBezier(rightToTop, rightBottom, rightBottom, rightToLeft);

            gp.AddLine(rightToLeft, leftToRight);
            gp.AddBezier(leftToRight, rightTop, rightTop, leftToTop);

            gp.AddLine(leftToTop, topToLeft);
            gp.AddBezier(topToLeft, middleLeft, middleLeft, topRight);

            gp.CloseFigure();
            return gp;
        }

        public static GraphicsPath Star(float centerX, float centerY, float outerRadius, float innerRadius, float outerCornerRadius, float scale = 1f)
        {
            if (outerCornerRadius < 0f)
            {
                throw new ArgumentException("Corner radius cannot be negative.", nameof(outerCornerRadius));
            }

            outerRadius *= scale;
            innerRadius *= scale;
            outerCornerRadius *= scale;

            const int numPoints = 5;
            float angleIncrement = 360f / numPoints;
            float currentAngle = -90f;
            var points = new PointF[numPoints * 2];
            var radii = new float[numPoints * 2];

            for (int i = 0; i < numPoints * 2; i += 2)
            {
                // Outer
                points[i] = PointOnCircle(centerX, centerY, outerRadius, currentAngle);
                radii[i] = outerCornerRadius;

                // Inner
                points[i + 1] = PointOnCircle(centerX, centerY, innerRadius, currentAngle + angleIncrement / 2);
                radii[i + 1] = 0f;

                currentAngle += angleIncrement;
            }

            return RoundedPolygon(points, radii);
        }

        public static GraphicsPath RoundedPolygon(PointF[] points, float[] radii)
        {
            if (points == null || points.Length < 3)
            {
                throw new ArgumentException("At least 3 points are required.", nameof(points));
            }
            if (radii == null || radii.Length != points.Length)
            {
                throw new ArgumentException("radii must be the same length as points.", nameof(radii));
            }

            int n = points.Length;
            var path = new GraphicsPath();
            path.StartFigure();

            bool first = true;
            PointF previousEndPoint = PointF.Empty;

            for (int i = 0; i < n; i++)
            {
                PointF prev = points[(i - 1 + n) % n];
                PointF curr = points[i];
                PointF next = points[(i + 1) % n];
                float radius = radii[i];

                float distPrev = Distance(curr, prev);
                float distNext = Distance(curr, next);
                PointF toPrev = Normalize(new PointF(prev.X - curr.X, prev.Y - curr.Y));
                PointF toNext = Normalize(new PointF(next.X - curr.X, next.Y - curr.Y));

                double dot = Clamp(toPrev.X * toNext.X + toPrev.Y * toNext.Y, -1.0, 1.0);
                double theta = Math.Acos(dot);

                if (radius <= 0.0001f || theta < 1e-4)
                {
                    if (first) { first = false; }
                    else { path.AddLine(previousEndPoint, curr); }
                    previousEndPoint = curr;
                    continue;
                }

                double tanHalf = Math.Tan(theta / 2.0);
                float d = (float)(radius / tanHalf);

                float maxD = Math.Min(distPrev, distNext) * 0.999f;
                float effectiveRadius = radius;
                if (d > maxD)
                {
                    d = maxD;
                    effectiveRadius = (float)(d * tanHalf);
                }

                PointF t1 = new PointF(curr.X + toPrev.X * d, curr.Y + toPrev.Y * d);
                PointF t2 = new PointF(curr.X + toNext.X * d, curr.Y + toNext.Y * d);

                PointF bisector = Normalize(new PointF(toPrev.X + toNext.X, toPrev.Y + toNext.Y));
                double sinHalf = Math.Sin(theta / 2.0);
                float centerDist = sinHalf > 1e-6 ? (float)(effectiveRadius / sinHalf) : 0f;
                PointF arcCenter = new PointF(curr.X + bisector.X * centerDist, curr.Y + bisector.Y * centerDist);

                if (first) { first = false; }
                else { path.AddLine(previousEndPoint, t1); }

                float startAngle = (float)(Math.Atan2(t1.Y - arcCenter.Y, t1.X - arcCenter.X) * 180.0 / Math.PI);
                float endAngle = (float)(Math.Atan2(t2.Y - arcCenter.Y, t2.X - arcCenter.X) * 180.0 / Math.PI);

                float sweep = endAngle - startAngle;
                while (sweep <= -180f) sweep += 360f;
                while (sweep > 180f) sweep -= 360f;

                var bounds = new RectangleF(
                    arcCenter.X - effectiveRadius,
                    arcCenter.Y - effectiveRadius,
                    effectiveRadius * 2f,
                    effectiveRadius * 2f);

                path.AddArc(bounds, startAngle, sweep);
                previousEndPoint = t2;
            }

            path.CloseFigure();
            return path;
        }


    }
}

