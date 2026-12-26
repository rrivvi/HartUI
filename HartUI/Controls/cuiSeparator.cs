using HartUI.Misc.Internal;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HartUI.Controls
{
    [Designer(typeof(DesignerIntegration.HartControlDesigner))]
    [Description("Also called a Divider, separate content from each other")]
    [ToolboxBitmap(typeof(SplitContainer))]
    public class cuiSeparator : Control
    {
        public cuiSeparator()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(604, 41);
            ForeColor = Color.FromArgb(128, 128, 128, 128);
            TabStop = false;
        }

        [Category("HartUI")]
        public override Color ForeColor
        {
            get => base.ForeColor;
            set => base.ForeColor = value;
        }

        private float privateThickness = 0.5f;

        [Category("HartUI")]
        public float Thickness
        {
            get
            {
                return privateThickness;
            }
            set
            {
                privateThickness = value;
                Invalidate();
            }
        }

        private bool privateVertical = false;

        [Category("HartUI")]
        public bool Vertical
        {
            get
            {
                return privateVertical;
            }
            set
            {
                privateVertical = value;
                Invalidate();
            }
        }

        private int privateSeparatorMargin = 8;

        [Category("HartUI")]
        public int SeparatorMargin
        {
            get
            {
                return privateSeparatorMargin;
            }
            set
            {
                privateSeparatorMargin = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (GraphicsPath tempPath = new GraphicsPath())
            using (Pen pen = new Pen(ForeColor, Thickness))
            {
                RectangleF lineRect = RectangleF.Empty;

                if (Vertical)
                {
                    int halfX = Width / 2;
                    lineRect = new RectangleF(halfX, SeparatorMargin, Thickness, Height - (SeparatorMargin * 2));
                }
                else
                {
                    int halfY = Height / 2;
                    lineRect = new RectangleF(SeparatorMargin, halfY, Width - (SeparatorMargin * 2), Thickness);
                }

                tempPath.AddRectangle(lineRect);
                e.Graphics.DrawPath(pen, tempPath);
            }

            base.OnPaint(e);
        }
    }
}
