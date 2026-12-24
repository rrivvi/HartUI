using System;
using System.ComponentModel;
using System.Drawing;
using static HartUI.Helpers.DrawingHelper;

namespace HartUI.Controls
{
    public class cuiButtonSimple : cuiButton
    {
        // [ 0-255 ]
        const double HoverStep = 18;
        const double PressedStep = 36;
        const double DarkThreshold = 110;

        // [ 0-1 ]
        const double HoverShift = 0.06;
        const double PressedShift = 0.12;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color HoverBackground { get => DeriveBackground(HoverStep); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color PressedBackground { get => DeriveBackground(PressedStep); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color HoverOutline { get => DeriveOutline(HoverStep); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color PressedOutline { get => DeriveOutline(PressedStep); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color HoverForeColor { get => DeriveContent(NormalForeColor, HoverShift); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color PressedForeColor { get => DeriveContent(NormalForeColor, PressedShift); set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color HoverImageTint
        {
            get =>
                useForecolorAsImageTint ?
                HoverForeColor :
                DeriveTint(HoverShift); set { }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color PressedImageTint
        {
            get =>
                useForecolorAsImageTint ?
                PressedForeColor :
                DeriveTint(PressedShift); set { }
        }

        public override Color NormalImageTint
        {
            get => useForecolorAsImageTint ? NormalForeColor : base.NormalImageTint;
            set => base.NormalImageTint = value;
        }

        private bool useForecolorAsImageTint = true;

        [Category("HartUI")]
        [Description("If true, the image tint is the same as the text color")]
        public bool UseForecolorAsImageTint
        {
            get
            {
                return useForecolorAsImageTint;
            }
            set
            {
                if (useForecolorAsImageTint != value)
                {
                    useForecolorAsImageTint = value;
                    Invalidate();
                }
            }
        }

        private Color DeriveBackground(double step)
        {
            GetBlend(step, out int target, out double fraction);
            return BlendColor(VisibleBackground(), target, fraction);
        }

        private Color DeriveOutline(double step)
        {
            if (NormalOutline.A == 0)
            {
                return NormalOutline;
            }

            // Blends the same way as the background, so a matching outline stays matching.
            GetBlend(step, out int target, out double fraction);
            return BlendColor(NormalOutline, target, fraction);
        }

        private Color DeriveContent(Color content, double amount)
        {
            return ShiftColor(content, amount * PerceivedColorBrightness(content) >= PerceivedColorBrightness(VisibleBackground()) ? 1 : -1);
        }

        private Color DeriveTint(double amount)
        {
            // original colour
            if (NormalImageTint.ToArgb() == Color.White.ToArgb())
            {
                return NormalImageTint;
            }

            return DeriveContent(NormalImageTint, amount);
        }

        // how much to blend towards black or white
        private void GetBlend(double step, out int target, out double fraction)
        {
            Color background = VisibleBackground();
            double brightness = PerceivedColorBrightness(background);

            bool isTextDark = PerceivedColorBrightness(NormalForeColor) < brightness;
            bool shouldLighten = brightness < (isTextDark ? DarkThreshold + PressedStep : DarkThreshold);

            target = shouldLighten ? 255 : 0;

            // find blend that changes the perceived brightness by one step
            double low = 0d, high = 1d;
            for (int i = 0; i < 12; i++)
            {
                double middle = (low + high) / 2;
                double change = Math.Abs(PerceivedColorBrightness(BlendColor(background, target, middle)) - brightness);

                if (change < step)
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }
            fraction = high;
        }

        // converts transparent backgrounds to an opaque blend of NormalBackground and its BackColor
        private Color VisibleBackground()
        {
            Color top = NormalBackground;
            if (top.A == 255)
            {
                return top;
            }

            Color under = BackColor.A == 255 ? BackColor : Parent?.BackColor ?? SystemColors.Control;
            double a = top.A / 255d;

            return Color.FromArgb(
                (int)Math.Round(top.R * a + under.R * (1 - a)),
                (int)Math.Round(top.G * a + under.G * (1 - a)),
                (int)Math.Round(top.B * a + under.B * (1 - a)));
        }
    }
}