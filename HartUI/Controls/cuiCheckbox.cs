using HartUI.Helpers;
using HartUI.Misc.Internal;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HartUI.Controls
{
    [Designer(typeof(DesignerIntegration.HartControlDesigner))]
    [ToolboxBitmap(typeof(CheckBox))]
    [DefaultEvent("CheckedChanged")]
    public partial class cuiCheckbox : Control
    {
        public cuiCheckbox()
        {
            InitializeComponent();

            Size = new Size(90, 16);
            MinimumSize = new Size(16, 16);

            Cursor = Cursors.Hand;

            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            Content = this.Name;
        }

        bool showKeyboardFocus = InputManager.LastInputWasKeyboard;

        [Category("HartUI")]
        public event EventHandler CheckedChanged;

        private bool privateChecked = false;

        [Category("HartUI")]
        [Description("Whether the switch is on or off.")]
        public bool Checked
        {
            get
            {
                return privateChecked;
            }
            set
            {
                if (value != privateChecked)
                {
                    privateChecked = value;
                    Invalidate();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private Color privateCheckedForeground = DrawingHelper.PrimaryColor;

        [Category("HartUI")]
        [Description("The checked foreground.")]
        public Color CheckedForeground
        {
            get
            {
                return privateCheckedForeground;
            }
            set
            {
                privateCheckedForeground = value;
                Invalidate();
            }
        }

        private Color privateUncheckedForeground = Color.Empty;

        [Category("HartUI")]
        [Description("The unchecked foreground.")]
        public Color UncheckedForeground
        {
            get
            {
                return privateUncheckedForeground;
            }
            set
            {
                privateUncheckedForeground = value;
                Invalidate();
            }
        }

        private Color privateOutlineColor = Color.Gray;

        [Category("HartUI")]
        [Description("The color of the outline.")]
        public Color UncheckedOutlineColor
        {
            get
            {
                return privateOutlineColor;
            }
            set
            {
                privateOutlineColor = value;
                Invalidate();
            }
        }

        private Color privateCheckedOutlineColor = DrawingHelper.PrimaryColor;

        [Category("HartUI")]
        [Description("The color of the checked outline.")]
        public Color CheckedOutlineColor
        {
            get
            {
                return privateCheckedOutlineColor;
            }
            set
            {
                privateCheckedOutlineColor = value;
                Invalidate();
            }
        }

        private float privateOutlineThickness = 1f;

        [Category("HartUI")]
        [Description("The thickness of the outline.")]
        public float OutlineThickness
        {
            get
            {
                return privateOutlineThickness;
            }
            set
            {
                privateOutlineThickness = value;
                Invalidate();
            }
        }

        private string privateContent;

        [Category("HartUI")]
        public string Content
        {
            get
            {
                return privateContent;
            }
            set
            {
                privateContent = value;
                Invalidate();
            }
        }

        public new string Text
        {
            get
            {
                return Content;
            }
            set
            {
                Content = value;
            }
        }

        public override void ResetText()
        {
            Content = string.Empty;
            base.ResetText();
        }

        private float CheckmarkThickness
        {
            get
            {
                return ((Math.Min(Width, Height) / 20f) + (OutlineThickness + 1)) * 0.5f;
            }
        }

        int privateRounding = 4;

        [Category("HartUI")]
        public int Rounding
        {
            get
            {
                return privateRounding;
            }
            set
            {
                privateRounding = value;
                Invalidate();
            }
        }

        public Point symbolsOffset = new Point(0, 1);

        Color SymbolColor = Color.Empty;

        [Category("HartUI")]
        [Description("The color of the symbol when NOT checked.")]
        public Color UncheckedSymbolColor
        {
            get
            {
                return SymbolColor;
            }
            set
            {
                SymbolColor = value;
                Invalidate();
            }
        }

        Color privateCheckedSymbolColor = Color.White;

        [Category("HartUI")]
        [Description("The color of the symbol when checked.")]
        public Color CheckedSymbolColor
        {
            get
            {
                return privateCheckedSymbolColor;
            }
            set
            {
                privateCheckedSymbolColor = value;
                Invalidate();
            }
        }

        private bool privateShowSymbols = true;

        [Category("HartUI")]
        [Description("Whether to show the cross when unchecked, and the check when checked.")]
        public bool ShowSymbols
        {
            get
            {
                return privateShowSymbols;
            }
            set
            {
                privateShowSymbols = value;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            Checked = !Checked;
            base.OnMouseClick(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            showKeyboardFocus = false;
            Focus();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            showKeyboardFocus = InputManager.LastInputWasKeyboard;
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape)
            {
                showKeyboardFocus = false;
                InvokeLostFocus(this, e);
                return;
            }

            showKeyboardFocus = true;

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Enter)
            {
                return true;
            }

            return base.IsInputKey(keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            symbolsOffset = new Point(0, 1);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            RectangleF squareClientRectangle = new RectangleF((OutlineThickness * 0.5f) + 0.6f, (OutlineThickness * 0.5f) + 0.6f, Height - OutlineThickness - 1.2f, Height - OutlineThickness - 1.2f);

            using (GraphicsPath roundBackgroundInside = GraphicsPathHelper.RoundRect(squareClientRectangle, (int)(Rounding - OutlineThickness - 0.6f)))
            using (GraphicsPath roundBackground = GraphicsPathHelper.RoundRect(squareClientRectangle, Rounding))
            {
                float thumbDim = Height - (int)(OutlineThickness * 2);
                RectangleF thumbRect = new RectangleF(squareClientRectangle.X + OutlineThickness, squareClientRectangle.Y + OutlineThickness, thumbDim - OutlineThickness - 1.2f, thumbDim - OutlineThickness - 1.2f);
                thumbRect.Inflate(-1.0f, -1.0f);

                if (Checked)
                {
                    using (SolidBrush brush = new SolidBrush(CheckedForeground))
                    {
                        e.Graphics.FillPath(brush, roundBackgroundInside);
                    }

                    using (Pen outlinePen = new Pen(CheckedOutlineColor, OutlineThickness))
                    {
                        e.Graphics.DrawPath(outlinePen, roundBackground);
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(UncheckedForeground))
                    {
                        e.Graphics.FillPath(brush, roundBackgroundInside);
                    }

                    using (Pen outlinePen = new Pen(UncheckedOutlineColor, OutlineThickness))
                    {
                        e.Graphics.DrawPath(outlinePen, roundBackground);
                    }
                }

                thumbRect.Inflate(0.4f, 0.4f);

                RectangleF textRect = thumbRect;

                if (ShowSymbols)
                {
                    if (Checked)
                    {
                        thumbRect.Offset(0.5f, -0.33f);
                        thumbRect.Inflate(0.25f, 0.25f);
                        using (Pen checkmarkPen = new Pen(CheckedSymbolColor, CheckmarkThickness))
                        using (GraphicsPath checkmark = GraphicsPathHelper.Checkmark(thumbRect, symbolsOffset))
                        {
                            checkmarkPen.StartCap = LineCap.Round;
                            checkmarkPen.EndCap = LineCap.Round;
                            e.Graphics.DrawPath(checkmarkPen, checkmark);
                        }
                    }
                    else
                    {
                        RectangleF tempRectF = thumbRect;
                        tempRectF.Inflate(-(int)(Height / 6.2f), -(int)(Height / 6.2f));
                        tempRectF.Offset(0, -2.2f);
                        using (Pen checkmarkPen = new Pen(UncheckedSymbolColor, CheckmarkThickness))
                        using (GraphicsPath crossmark = GraphicsPathHelper.Crossmark(tempRectF, symbolsOffset))
                        {
                            checkmarkPen.StartCap = LineCap.Round;
                            checkmarkPen.EndCap = LineCap.Round;
                            e.Graphics.DrawPath(checkmarkPen, crossmark);
                        }
                    }

                    if (Focused && showKeyboardFocus)
                    {
                        RectangleF focusRect = squareClientRectangle;

                        using (GraphicsPath focusPath = GraphicsPathHelper.RoundRect(focusRect, Rounding))
                        {
                            using (Pen insetBackgroundPen = new Pen(BackColor, 4))
                            {
                                e.Graphics.DrawPath(insetBackgroundPen, focusPath);
                            }

                            using (Pen focusPen = new Pen(CheckedForeground, 1))
                            {
                                e.Graphics.DrawPath(focusPen, focusPath);
                            }
                        }
                    }
                }

                using (StringFormat sf = new StringFormat() { LineAlignment = StringAlignment.Center })
                using (SolidBrush brush = new SolidBrush(ForeColor))
                {
                    textRect.Offset(textRect.Width + 4 + (OutlineThickness * 1.5f), -(OutlineThickness * 1.5f));
                    textRect.Width = Width;
                    textRect.Height = Height;
                    e.Graphics.DrawString(Content, Font, brush, textRect, sf);
                }
            }

            base.OnPaint(e);
        }
    }
}
