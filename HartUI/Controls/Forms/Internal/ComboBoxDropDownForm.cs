using HartUI.Components;
using HartUI.Misc.Internal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Color = System.Drawing.Color;

namespace HartUI.Controls.Forms.Internal
{
    public partial class ComboBoxDropDownForm : Form
    {
        private List<string> Items = new List<string> { };

        // only populated by cuiButtonDropdown so far
        private List<Image> ItemImages = null;
        private Control TargetControl = null;

        int scrollOffset = 0;
        bool dragging = false;
        int dragStartY = 0;
        int scrollStartOffset = 0;

        internal int focusedIndex = -1;
        bool showKeyboardFocus = false;

        internal int buttonHeight = 36;
        internal int buttonPadding = 6;
        internal int formPadding = 2;
        const int scrollbarWidth = 8;
        const int itemImageSpacing = 6;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            showKeyboardFocus = false;

            var bar = GetScrollbarRect();
            if (bar.Contains(e.Location))
            {
                dragging = true;
                dragStartY = e.Y;
                scrollStartOffset = scrollOffset;
            }
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            base.OnMouseUp(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            showKeyboardFocus = false;

            if (dragging)
            {
                int maxScroll = GetMaxScroll();
                int trackHeight = Height - BarHeight();
                if (trackHeight <= 0) return;

                int dy = e.Y - dragStartY;
                float pct = (float)dy / trackHeight;
                scrollOffset = (int)(scrollStartOffset + pct * maxScroll);
                scrollOffset = Math.Max(0, Math.Min(maxScroll, scrollOffset));
            }

            Invalidate();
            base.OnMouseMove(e);
        }

        protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                showKeyboardFocus = false;

                // calling CloseDropDown() here would cause the dropdown to close
                // but the focus would not return to the target control.
                // changing SelectedIndex doesn't do that
                // (cuiComboBox attaches to this and has its own logic)
                SelectedIndex = SelectedIndex;
                e.IsInputKey = true;
                return;
            }

            base.OnPreviewKeyDown(e);
        }

        int GetContentHeight()
        {
            int buttonOffsetSize = buttonHeight + buttonPadding - 2;
            return buttonPadding + formPadding + formPadding + Items.Count * buttonOffsetSize;
        }

        int GetMaxScroll()
        {
            return Math.Max(0, GetContentHeight() - Height);
        }

        int BarHeight()
        {
            int content = GetContentHeight();
            if (content <= Height)
            {
                return Height;
            }

            float pct = (float)Height / content;
            return Math.Max(20, (int)(Height * pct));
        }

        Rectangle GetScrollbarRect()
        {
            int h = BarHeight();
            int maxScroll = GetMaxScroll();
            int y = 0;
            if (maxScroll > 0)
            {
                float pct = (float)scrollOffset / maxScroll;
                y = (int)((Height - h) * pct);
            }
            return new Rectangle(Width - scrollbarWidth - 4, y + 4, scrollbarWidth, h - (formPadding + buttonPadding + 1));
        }

        public ComboBoxDropDownForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        internal EventHandler SelectedItemChanged;
        cuiFormRounder formRounder;

        protected override void OnHandleCreated(EventArgs e)
        {
            formRounder = new cuiFormRounder();
            base.OnHandleCreated(e);
            formRounder.OutlineColor = Color.FromArgb(48, 128, 128, 128);
            formRounder.TargetForm = this;
        }

        internal bool canShow = true;

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            showKeyboardFocus = InputManager.LastInputWasKeyboard;
            Invalidate();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Enter || keyData == Keys.Escape)
            {
                HandleNavigationKey(keyData);
                return true;
            }

            return base.ProcessDialogKey(keyData);
        }

        private void HandleNavigationKey(Keys keyCode)
        {
            showKeyboardFocus = true;

            switch (keyCode)
            {
                case Keys.Down:
                    MoveFocusedIndex(1);
                    break;

                case Keys.Up:
                    MoveFocusedIndex(-1);
                    break;

                case Keys.Enter:
                    if (focusedIndex >= 0 && focusedIndex < Items.Count)
                    {
                        SelectedIndex = focusedIndex;
                    }
                    break;
            }
        }

        private void MoveFocusedIndex(int delta)
        {
            if (Items.Count == 0)
            {
                return;
            }

            int newIndex = focusedIndex + delta;
            newIndex = Math.Max(0, Math.Min(Items.Count - 1, newIndex));

            if (newIndex == focusedIndex)
            {
                return;
            }

            focusedIndex = newIndex;
            EnsureItemVisible(focusedIndex);
            Invalidate();
        }

        private void EnsureItemVisible(int index)
        {
            int buttonOffsetSize = buttonHeight + buttonPadding - 2;
            int itemTop = buttonPadding + index * buttonOffsetSize;
            int itemBottom = itemTop + buttonHeight;
            int maxScroll = GetMaxScroll();

            if (itemTop - scrollOffset < 0)
            {
                scrollOffset = itemTop;
            }
            else if (itemBottom - scrollOffset > Height)
            {
                scrollOffset = itemBottom - Height;
            }

            scrollOffset = Math.Max(0, Math.Min(maxScroll, scrollOffset));
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int maxScroll = GetMaxScroll();
            if (maxScroll <= 0)
            {
                return;
            }

            scrollOffset -= Math.Sign(e.Delta) * (buttonHeight + buttonPadding - formPadding);
            scrollOffset = Math.Max(0, Math.Min(maxScroll, scrollOffset));

            Invalidate();

            base.OnMouseWheel(e);
        }

        public bool Show(Control attachToControl, List<string> comboBoxItems, List<Image> itemImages = null)
        {
            if (canShow == false)
            {
                return false;
            }

            canShow = false;
            Owner = attachToControl.FindForm();
            TargetControl = attachToControl;
            Items = comboBoxItems;
            ItemImages = itemImages;
            focusedIndex = (SelectedIndex >= 0 && SelectedIndex < Items.Count) ? SelectedIndex : (Items.Count > 0 ? 0 : -1);

            if (attachToControl is cuiComboBox ccb)
            {
                MaxDropDownHeight = ccb.MaxDropDownHeight;
            }
            else if (attachToControl is cuiButtonDropdown cbd)
            {
                MaxDropDownHeight = cbd.MaxDropDownHeight;
            }

            CalculateNewLocation(attachToControl);
            CalculateNewSize();
            Show();
            if (formRounder != null)
            {
                formRounder.roundedFormObj?.DrawForm(null, null);
                formRounder.roundedFormObj?.BringToFront();
            }
            Focus();
            LostFocus += ComboBoxDropDownForm_LostFocus;
            VerifyScrollbarVisibility();

            if (focusedIndex >= 0)
            {
                EnsureItemVisible(focusedIndex);
            }

            return true;
        }

        private void VerifyScrollbarVisibility()
        {
            if (!(GetContentHeight() > Height))
            {
                scrollOffset = 0;
                dragging = false;
            }
        }

        private void CalculateNewLocation(Control attachToControl)
        {
            Location = attachToControl.PointToScreen(Point.Empty) + new Size(-formPadding, attachToControl.Height + 2 - formPadding);
        }

        private void ComboBoxDropDownForm_LostFocus(object sender, System.EventArgs e)
        {
            CloseDropDown();
        }

        private async void CloseDropDown()
        {
            if (!Visible)
            {
                return;
            }

            LostFocus -= ComboBoxDropDownForm_LostFocus;

            if (formRounder != null)
            {
                formRounder.roundedFormObj?.Hide();
            }
            Hide();

            // debounce to prevent immediate reopen
            await Task.Delay(250);
            canShow = true;
        }

        internal int MaxDropDownHeight = 240;

        void CalculateNewSize()
        {
            int buttonOffsetSize = buttonHeight + buttonPadding - 2;
            int doubleFormPadding = formPadding * 2;

            int newHeight = buttonPadding - 1;

            int count = Items.Count;
            for (int i = 0; i < count; i++)
            {
                newHeight += buttonOffsetSize;
                if (newHeight > MaxDropDownHeight)
                    break;
            }

            int newWidth = TargetControl.Width;

            // cuiComboBox dropdown should match the control width
            // a cuiButtonDropdown's dropdown doesn't need to
            if (TargetControl is cuiButtonDropdown)
            {
                newWidth = Math.Max(newWidth, GetContentWidth());
            }

            Size = new Size(newWidth + 1 + doubleFormPadding, newHeight + 1 + doubleFormPadding);
            formRounder.roundedFormObj.Region = null;
        }

        int GetContentWidth()
        {
            if (Items.Count == 0)
            {
                return 0;
            }

            int maxTextWidth = 0;
            foreach (string item in Items)
            {
                int textWidth = TextRenderer.MeasureText(item, Font).Width;
                if (textWidth > maxTextWidth)
                {
                    maxTextWidth = textWidth;
                }
            }

            int imageAllowance = HasAnyItemImages() ? Font.Height + itemImageSpacing : 0;

            // left inset (8, matches OnPaint) + image + text + right inset (8) + room
            // for the scrollbar in case the list ends up overflowing vertically
            return 8 + imageAllowance + maxTextWidth + 8 + scrollbarWidth;
        }

        bool HasAnyItemImages()
        {
            if (ItemImages == null)
            {
                return false;
            }

            foreach (Image image in ItemImages)
            {
                if (image != null)
                {
                    return true;
                }
            }

            return false;
        }

        internal int _selectedIndex = -1;
        public int SelectedIndex
        {
            get
            {
                return _selectedIndex;
            }
            set
            {
                _selectedIndex = value;
                SelectedItemChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            Point clickPoint = PointToClient(Cursor.Position);

            if (dragging || GetScrollbarRect().Contains(clickPoint))
                return;

            int buttonOffsetSize = buttonHeight + buttonPadding - 2;
            int currentItemY = buttonPadding - scrollOffset;
            int doublePadding = buttonPadding * 2;
            bool isOverflowing = GetContentHeight() > Height;

            int width = Width - doublePadding - 1 - (isOverflowing ? scrollbarWidth : 0);

            for (int i = 0; i < Items.Count; i++)
            {
                Rectangle itemRect = new Rectangle(buttonPadding, currentItemY, width, buttonHeight);

                if (itemRect.Contains(clickPoint))
                {
                    showKeyboardFocus = false;
                    focusedIndex = i;
                    SelectedIndex = i;
                    break;
                }

                currentItemY += buttonOffsetSize;
            }

            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (TargetControl == null)
                return;

            var g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int currentItemY = buttonPadding - scrollOffset;
            int buttonOffsetSize = buttonHeight + buttonPadding - 2;
            int doublePadding = buttonPadding * 2;
            bool isOverflowing = GetContentHeight() > Height;

            int width = Width - doublePadding - 1 - (isOverflowing ? scrollbarWidth : 0);

            g.SetClip(ClientRectangle);
            Point cursorPosition = PointToClient(Cursor.Position);

            for (int i = 0; i < Items.Count; i++)
            {
                Rectangle itemRect = new Rectangle(buttonPadding, currentItemY, width, buttonHeight);
                bool isSelected = SelectedIndex == i;
                bool isHover = itemRect.Contains(cursorPosition);

                if (isHover || isSelected)
                {
                    using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(32, 128, 128, 128)))
                    using (GraphicsPath itemPath = Helpers.GraphicsPathHelper.RoundRect(itemRect, new Padding(8)))
                    {
                        g.FillPath(hoverBrush, itemPath);
                    }

                    if (isSelected)
                    {
                        Rectangle selectedIndicator = itemRect;
                        selectedIndicator.Inflate(0, -9);
                        selectedIndicator.Width = 3;

                        using (GraphicsPath selectedIndicatorPath = Helpers.GraphicsPathHelper.RoundRect(selectedIndicator, new Padding(2)))
                        {
                            g.FillPath(Brushes.Gray, selectedIndicatorPath);
                        }
                    }
                }

                if (Focused && showKeyboardFocus && focusedIndex == i)
                {
                    Rectangle focusRect = itemRect;
                    focusRect.Inflate(-1, -1);

                    using (GraphicsPath focusPath = Helpers.GraphicsPathHelper.RoundRect(focusRect, new Padding(8)))
                    {
                        using (Pen insetBackgroundPen = new Pen(BackColor, 4))
                        {
                            g.DrawPath(insetBackgroundPen, focusPath);
                        }

                        using (Pen focusPen = new Pen(ForeColor, 1))
                        {
                            g.DrawPath(focusPen, focusPath);
                        }
                    }
                }

                Image itemImage = (ItemImages != null && i < ItemImages.Count) ? ItemImages[i] : null;
                int textX = itemRect.X + 8;

                if (itemImage != null)
                {
                    int imageSize = Font.Height;
                    Rectangle imageRect = new Rectangle(
                        itemRect.X + 8,
                        currentItemY + (itemRect.Height - imageSize) / 2,
                        imageSize,
                        imageSize);

                    g.DrawImage(
                        itemImage,
                        imageRect,
                        0, 0, itemImage.Width, itemImage.Height,
                        GraphicsUnit.Pixel);

                    textX = imageRect.Right + itemImageSpacing;
                }

                Point textPosition = new Point(textX, currentItemY + (itemRect.Height - Font.Height) / 2);
                TextRenderer.DrawText(g, Items[i], Font, textPosition, ForeColor);

                currentItemY += buttonOffsetSize;
            }

            if (isOverflowing)
            {
                using (SolidBrush scrollbarBrush = new SolidBrush(Color.FromArgb(96, 128, 128, 128)))
                using (GraphicsPath scrollbarRoundedPath = Helpers.GraphicsPathHelper.RoundRect(GetScrollbarRect(), 4))
                {
                    g.FillPath(scrollbarBrush, scrollbarRoundedPath);
                }
            }
            //base.OnPaint(e);
        }
    }
}