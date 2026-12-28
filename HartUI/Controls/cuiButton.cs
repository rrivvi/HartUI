using HartUI.Helpers;
using HartUI.Misc.Internal;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

using static HartUI.Helpers.DrawingHelper;

using Image = System.Drawing.Image;

namespace HartUI.Controls
{
    [Designer(typeof(DesignerIntegration.HartControlDesigner))]
    [ToolboxBitmap(typeof(Button))]
    [DefaultEvent("Click")]
    public class cuiButton : Control
    {
        public static class ButtonStates
        {
            public const int Normal = 1;
            public const int Hovered = 2;
            public const int Pressed = 3;
        }

        public cuiButton()
        {
            Cursor = Cursors.Hand;
            Size = new Size(153, 45);
            DoubleBuffered = true;
            ForeColor = Color.Black;
            Font = new Font("Microsoft Sans Serif", 9.75f);
            SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Padding = new Padding(12);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                imageAttributes?.Dispose();
                stringFormat?.Dispose();
                privateBrush?.Dispose();
                privatePen?.Dispose();
            }

            base.Dispose(disposing);
        }

        bool showKeyboardFocus = InputManager.LastInputWasKeyboard;

        [Category("HartUI")]
        public event EventHandler CheckedChanged;

        private DialogResult privateDialogResult = DialogResult.None;

        [Category("HartUI")]
        public DialogResult DialogResult
        {
            get
            {
                return privateDialogResult;
            }
            set
            {
                if (privateDialogResult == value) return;
                privateDialogResult = value;
            }
        }

        private string privateContent = "Your text here!";

        [Category("HartUI")]
        public string Content
        {
            get
            {
                return privateContent;
            }
            set
            {
                string newValue = value ?? string.Empty;
                if (privateContent == newValue) return;
                privateContent = newValue;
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

        private Padding privateRounding = new Padding(8, 8, 8, 8);

        [Category("HartUI")]
        public Padding Rounding
        {
            get
            {
                return privateRounding;
            }
            set
            {
                if (privateRounding == value) return;
                privateRounding = value;
                Invalidate();
            }
        }

        private Color privateNormalBackground = Color.White;

        [Category("HartUI")]
        public Color NormalBackground
        {
            get
            {
                return privateNormalBackground;
            }
            set
            {
                if (privateNormalBackground == value) return;
                privateNormalBackground = value;
                Invalidate();
            }
        }

        private Color privateHoverBackground = Color.White;

        [Category("HartUI")]
        public virtual Color HoverBackground
        {
            get
            {
                return privateHoverBackground;
            }
            set
            {
                if (privateHoverBackground == value) return;
                privateHoverBackground = value;
                Invalidate();
            }
        }

        private Color privatePressedBackground = Color.WhiteSmoke;

        [Category("HartUI")]
        public virtual Color PressedBackground
        {
            get
            {
                return privatePressedBackground;
            }
            set
            {
                if (privatePressedBackground == value) return;
                privatePressedBackground = value;
                Invalidate();
            }
        }

        private Color privateNormalOutline = Color.FromArgb(64, 128, 128, 128);

        [Category("HartUI")]
        public Color NormalOutline
        {
            get
            {
                return privateNormalOutline;
            }
            set
            {
                if (privateNormalOutline == value) return;
                privateNormalOutline = value;
                Invalidate();
            }
        }

        private Color privateHoverOutline = Color.FromArgb(32, 128, 128, 128);

        [Category("HartUI")]
        public virtual Color HoverOutline
        {
            get
            {
                return privateHoverOutline;
            }
            set
            {
                if (privateHoverOutline == value) return;
                privateHoverOutline = value;
                Invalidate();
            }
        }

        private Color privatePressedOutline = Color.FromArgb(64, 128, 128, 128);

        [Category("HartUI")]
        public virtual Color PressedOutline
        {
            get
            {
                return privatePressedOutline;
            }
            set
            {
                if (privatePressedOutline == value) return;
                privatePressedOutline = value;
                Invalidate();
            }
        }

        private bool privateCheckButton = false;

        [Category("HartUI")]
        public bool CheckButton
        {

            get
            {
                return privateCheckButton;
            }
            set
            {
                if (privateCheckButton == value) return;
                privateCheckButton = value;
                Invalidate();
            }
        }

        protected bool privateChecked = false;

        [Category("HartUI")]
        public virtual bool Checked
        {
            get
            {
                return privateChecked;
            }
            set
            {
                if (privateChecked == value) return;

                privateChecked = value;
                RaiseCheckedChanged();
                Invalidate();
            }
        }

        protected void RaiseCheckedChanged()
        {
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }

        protected virtual bool IsRenderedChecked => CheckButton && Checked;

        protected int state = ButtonStates.Normal;
        private SolidBrush privateBrush = new SolidBrush(Color.Black);
        private Pen privatePen = new Pen(Color.Black);
        StringFormat stringFormat = new StringFormat()
        {
            Alignment = StringAlignment.Near,
            Trimming = StringTrimming.None,
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.FitBlackBox
        };

        private Image privateImage = null;

        [Category("HartUI")]
        public Image Image
        {
            get
            {
                return privateImage;
            }
            set
            {
                if (privateImage == value) return;
                privateImage = value;
                Invalidate();
            }
        }

        private Color privateCheckedBackground = Helpers.DrawingHelper.PrimaryColor;

        [Category("HartUI")]
        public Color CheckedBackground
        {
            get
            {
                return privateCheckedBackground;
            }
            set
            {
                if (privateCheckedBackground == value) return;
                privateCheckedBackground = value;
                Invalidate();
            }
        }

        private Color privateCheckedOutline = Helpers.DrawingHelper.PrimaryColor;

        [Category("HartUI")]
        public Color CheckedOutline
        {
            get
            {
                return privateCheckedOutline;
            }
            set
            {
                if (privateCheckedOutline == value) return;
                privateCheckedOutline = value;
                Invalidate();
            }
        }

        private StringAlignment privateTextAlignment = StringAlignment.Center;

        [Category("HartUI")]
        public StringAlignment TextAlignment
        {
            get
            {
                return privateTextAlignment;
            }
            set
            {
                if (privateTextAlignment == value) return;
                privateTextAlignment = value;
                Invalidate();
            }
        }

        private float privateOutlineThickness = 1f;

        [Category("HartUI")]
        public float OutlineThickness
        {
            get
            {
                return privateOutlineThickness;
            }
            set
            {
                float clamped = Math.Max(value, 0);
                if (privateOutlineThickness == clamped) return;
                privateOutlineThickness = clamped;
                privatePen.Width = privateOutlineThickness;
                Invalidate();
            }
        }

        private Point privateImageExpand = Point.Empty;

        [Category("HartUI")]
        [Description("The default size for Image is Font.Height. Adjust the size manually here if you need to.")]
        public Point ImageExpand
        {
            get
            {
                return privateImageExpand;
            }
            set
            {
                if (privateImageExpand == value) return;
                privateImageExpand = value;
                Invalidate();
            }
        }

        Color privateCheckedForeColor = Color.White;

        [Category("HartUI")]
        public Color CheckedForeColor
        {
            get
            {
                return privateCheckedForeColor;
            }
            set
            {
                if (privateCheckedForeColor == value) return;
                privateCheckedForeColor = value;
                Invalidate();
            }
        }

        Color privatePressedForeColor = Color.FromArgb(32, 32, 32);

        [Category("HartUI")]
        public virtual Color PressedForeColor
        {
            get
            {
                return privatePressedForeColor;
            }
            set
            {
                if (privatePressedForeColor == value) return;
                privatePressedForeColor = value;
                Invalidate();
            }
        }

        [Category("HartUI")]
        public Color NormalForeColor
        {
            get
            {
                return ForeColor;
            }
            set
            {
                ForeColor = value;
            }
        }

        Color privateHoverForeColor = Color.DimGray;

        [Category("HartUI")]
        public virtual Color HoverForeColor
        {
            get
            {
                return privateHoverForeColor;
            }
            set
            {
                if (privateHoverForeColor == value) return;
                privateHoverForeColor = value;
                Invalidate();
            }
        }

        private int textSpacing = 2;
        [Category("HartUI")]
        [Description("Space between the image and the text (if Image isn't null)")]
        public int TextSpacing
        {
            get
            {
                return textSpacing;
            }
            set
            {
                if (textSpacing == value) return;
                textSpacing = value;
                Invalidate();
            }
        }

        [Category("HartUI")]
        [Description("Text padding for when TextAlignment is set to \"Near\" or \"Far\". For finer control, edit the `Padding` property instead.")]
        public int TextPadding
        {
            get
            {
                return Padding.All;
            }
            set
            {
                if (Padding.All == value) return;
                Padding = new Padding(value);
                Invalidate();
            }
        }

        private SizeF cachedTextSize = SizeF.Empty;
        private string lastMeasuredText = null;
        private Font lastMeasuredFont = null;

        private void UpdateTextCache(Graphics g)
        {
            if (privateContent != lastMeasuredText || Font != lastMeasuredFont)
            {
                cachedTextSize = g.MeasureString(privateContent, Font);
                lastMeasuredText = privateContent;
                lastMeasuredFont = Font;
            }
        }

        protected virtual int RightAccessoryWidth => 0;
        protected int ContentRightEdge { get; private set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Rectangle modifiedCR = ClientRectangle;
            modifiedCR.Width -= 1;
            modifiedCR.Height -= 1;
            AdjustBackgroundRectangle(ref modifiedCR);

            Color renderedBackgroundColor = Color.Empty;
            Color renderedOutlineColor = Color.Empty;
            Color renderedTint = NormalImageTint;
            Color renderedForeColor = Color.Empty;

            if (IsRenderedChecked)
            {
                renderedBackgroundColor = CheckedBackground;
                renderedOutlineColor = CheckedOutline;
                renderedTint = CheckedImageTint;
                renderedForeColor = CheckedForeColor;
            }
            else
            {
                switch (state)
                {
                    case ButtonStates.Normal:
                        renderedBackgroundColor = NormalBackground;
                        renderedOutlineColor = NormalOutline;
                        renderedForeColor = NormalForeColor;
                        renderedTint = NormalImageTint;
                        break;

                    case ButtonStates.Hovered:
                        renderedBackgroundColor = HoverBackground;
                        renderedOutlineColor = HoverOutline;
                        renderedTint = HoverImageTint;
                        renderedForeColor = HoverForeColor;
                        break;

                    case ButtonStates.Pressed:
                        renderedBackgroundColor = PressedBackground;
                        renderedOutlineColor = PressedOutline;
                        renderedTint = PressedImageTint;
                        renderedForeColor = PressedForeColor;
                        break;
                }
            }

            privateBrush.Color = renderedBackgroundColor;
            privatePen.Color = renderedOutlineColor;
            privatePen.Width = OutlineThickness;

            GraphicsPath roundBackground;
            if (OutlineThickness > 0)
            {
                if (renderedOutlineColor == Color.Empty || renderedOutlineColor == Color.Transparent)
                {
                    // draw with PixelOffsetMode.HighQuality.
                    // the HighQuality actually draws accurately,
                    // so we need to resize the background rectangle, 
                    // so that it takes up the correct space, minus the outline
                    modifiedCR.Width -= 1;
                    modifiedCR.Height -= 1;
                    modifiedCR.X += 1;
                    modifiedCR.Y += 1;

                    roundBackground = GraphicsPathHelper.RoundRect(modifiedCR, Rounding);
                    e.Graphics.FillPath(privateBrush, roundBackground);
                    e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Default;
                }
                else
                {
                    roundBackground = GraphicsPathHelper.RoundRect(modifiedCR, Rounding);
                    e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Default;
                    e.Graphics.FillPath(privateBrush, roundBackground);
                    e.Graphics.DrawPath(privatePen, roundBackground);
                }
            }
            else
            {
                roundBackground = GraphicsPathHelper.RoundRect(modifiedCR, Rounding);
                e.Graphics.FillPath(privateBrush, roundBackground);
            }

            // because roundBackground is not inside an using statement, it needs to be diposed here
            roundBackground.Dispose();

            if (Focused && showKeyboardFocus)
            {
                Rectangle focusRect = ClientRectangle;
                focusRect.Inflate(-1, -1);
                focusRect.Width -= 1;
                focusRect.Height -= 1;

                using (GraphicsPath focusPath = GraphicsPathHelper.RoundRect(focusRect, Rounding))
                {
                    using (Pen insetBackgroundPen = new Pen(BackColor, 4))
                    {
                        e.Graphics.DrawPath(insetBackgroundPen, focusPath);
                    }

                    using (Pen focusPen = new Pen(Checked ? renderedBackgroundColor : FurthestNonTransparentColor(renderedBackgroundColor, renderedForeColor, BackColor), 1))
                    {
                        e.Graphics.DrawPath(focusPen, focusPath);
                    }
                }
            }

            Rectangle textRectangle = ClientRectangle;
            int textY = (Height / 2) - (Font.Height / 2) - 1;
            textRectangle.Y = textY;

            Rectangle imageRectangle = textRectangle;
            imageRectangle.Height = Font.Height;
            imageRectangle.Width = imageRectangle.Height;
            imageRectangle.Inflate(ImageExpand.X, ImageExpand.Y);

            UpdateTextCache(e.Graphics);
            int textWidth = (int)Math.Ceiling(cachedTextSize.Width);

            int imageWidth = privateImage != null ? imageRectangle.Width : 0;
            int accessoryWidth = RightAccessoryWidth > 0 ? RightAccessoryWidth + textSpacing : 0;
            int combinedWidth = imageWidth + (privateImage != null ? textSpacing : 0) + textWidth + accessoryWidth;

            int startX;

            switch (TextAlignment)
            {
                case StringAlignment.Near:
                    startX = Padding.Left;
                    break;

                case StringAlignment.Far:
                    startX = ClientRectangle.Width - Padding.Right - combinedWidth;
                    break;

                default: // StringAlignment.Center
                    startX = (ClientRectangle.Width - combinedWidth) / 2;
                    break;
            }

            if (privateImage != null)
            {
                imageRectangle.X = startX;
                textRectangle.X = startX + imageWidth + textSpacing;
            }
            else
            {
                textRectangle.X = startX;
            }

            textRectangle.X += 2;

            ContentRightEdge = textRectangle.X + textWidth;

            using (SolidBrush brush = new SolidBrush(renderedForeColor))
            {
                e.Graphics.DrawString(privateContent, Font, brush, textRectangle, stringFormat);
            }

            if (privateImage != null)
            {
                if (renderedTint == Color.White)
                {
                    e.Graphics.DrawImage(
                        privateImage,
                        imageRectangle,
                        0, 0, privateImage.Width, privateImage.Height,
                        GraphicsUnit.Pixel);
                }
                else
                {
                    if (imageAttributes == null || renderedTint != lastImageTint)
                    {
                        imageAttributes?.Dispose();
                        imageAttributes = DrawingHelper.Imaging.CreateTintImageAttributes(renderedTint);
                    }

                    // Draw the image with the tint
                    e.Graphics.DrawImage(
                        privateImage,
                        imageRectangle,
                        0, 0, privateImage.Width, privateImage.Height,
                        GraphicsUnit.Pixel,
                        imageAttributes);
                }

                lastImageTint = renderedTint;
            }

            base.OnPaint(e);
        }

        private Color lastImageTint = Color.Empty;
        private ImageAttributes imageAttributes = null;

        private Color privateImageTint = Color.Black;

        [Category("HartUI")]
        public virtual Color NormalImageTint
        {
            get
            {
                return privateImageTint;
            }
            set
            {
                if (privateImageTint == value) return;
                privateImageTint = value;
                Invalidate();
            }
        }

        private Color privateHoverImageTint = Color.DimGray;

        [Category("HartUI")]
        public virtual Color HoverImageTint
        {
            get
            {
                return privateHoverImageTint;
            }
            set
            {
                if (privateHoverImageTint == value) return;
                privateHoverImageTint = value;
                Invalidate();
            }
        }

        private Color privateCheckedImageTint = Color.White;

        [Category("HartUI")]
        public Color CheckedImageTint
        {
            get
            {
                return privateCheckedImageTint;
            }
            set
            {
                if (privateCheckedImageTint == value) return;
                privateCheckedImageTint = value;
                Invalidate();
            }
        }

        private Color privatePressedImageTint = Color.FromArgb(32, 32, 32);

        [Category("HartUI")]
        public virtual Color PressedImageTint
        {
            get
            {
                return privatePressedImageTint;
            }
            set
            {
                if (privatePressedImageTint == value) return;
                privatePressedImageTint = value;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (ClientRectangle.Contains(e.Location))
            {
                if (state == ButtonStates.Pressed)
                {
                    if (CheckButton)
                    {
                        Checked = !Checked;
                    }
                }

                if (state != ButtonStates.Normal)
                {
                    state = ButtonStates.Hovered;
                }
                Invalidate();
            }
            else
            {
                state = ButtonStates.Normal;
                Invalidate();
            }

            base.OnMouseUp(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            state = ButtonStates.Normal;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            state = ButtonStates.Hovered;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            state = ButtonStates.Pressed;
            showKeyboardFocus = false;
            Focus();
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            ApplyDialogResult();
            base.OnMouseClick(e);
        }

        protected void ApplyDialogResult()
        {
            if (privateDialogResult != DialogResult.None)
            {
                Form parentForm = FindForm();
                if (parentForm != null)
                {
                    parentForm.DialogResult = privateDialogResult;
                }
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            state = ButtonStates.Normal;
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            showKeyboardFocus = InputManager.LastInputWasKeyboard;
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

            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) && state != ButtonStates.Pressed)
            {
                state = ButtonStates.Pressed;
                Invalidate();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                if (state == ButtonStates.Pressed)
                {
                    state = ButtonStates.Normal;
                    Invalidate();

                    if (CheckButton)
                    {
                        Checked = !Checked;
                    }

                    ApplyDialogResult();
                    OnClick(EventArgs.Empty);
                }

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

        protected virtual void AdjustBackgroundRectangle(ref Rectangle rect) { }

        public virtual void PerformClick()
        {
            OnClick(EventArgs.Empty);
        }
    }
}