using HartUI.Controls.Forms.Internal.DatePickerPages;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HartUI.Controls.Forms
{
    internal partial class DatePicker : Form
    {
        private DateTime privateValue;
        public DateTime Value
        {
            get
            {
                return privateValue;
            }
            set
            {
                privateValue = value;
                dateLabel.Content = value.ToString("D");
                yearPickerControl?.UpdateYearButtons();
                monthDayPickerControl?.UpdateDayButtons();
            }
        }

        YearDatePicker yearPickerControl;
        MonthDatePicker monthDayPickerControl;

        bool isMonthDayPicker => pagePanel.Controls[0] == monthDayPickerControl;

        private bool _closingFromDeactivate;

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);

            if (_closingFromDeactivate)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || Disposing)
                    return;

                // Another control inside this form still owns focus
                if (ContainsFocus)
                    return;

                _closingFromDeactivate = true;
                DialogResult = DialogResult.Cancel;
                Close();
            }));
        }

        public DatePicker(DateTime startWithDateTime, Color[] dialogColors)
        {
            InitializeComponent();

            BackColor = dialogColors[0];
            ForeColor = dialogColors[1];

            yearPickerControl = new YearDatePicker(this);
            monthDayPickerControl = new MonthDatePicker(this);

            Value = startWithDateTime;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            pagePanel.Controls.Add(monthDayPickerControl);
            ActiveControl = expandYearButton;
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);

            doneButton.ForeColor = Color.FromArgb(255, ForeColor);
            doneButton.HoverForeColor = doneButton.ForeColor;
            doneButton.PressedForeColor = doneButton.ForeColor;

            cancelButton.ForeColor = doneButton.ForeColor;

            cancelButton.HoverForeColor = doneButton.ForeColor;
            cancelButton.PressedForeColor = doneButton.ForeColor;

            doneButton.NormalImageTint = doneButton.ForeColor;
            cancelButton.NormalImageTint = doneButton.ForeColor;
            doneButton.HoverImageTint = doneButton.ForeColor;
            cancelButton.HoverImageTint = doneButton.ForeColor;
            doneButton.PressedImageTint = doneButton.ForeColor;
            cancelButton.PressedImageTint = doneButton.ForeColor;

            dateLabel.ForeColor = doneButton.ForeColor;

            closeButton.NormalForeColor = Color.FromArgb(128, doneButton.ForeColor);
            closeButton.NormalImageTint = closeButton.NormalForeColor;
            closeButton.PressedForeColor = closeButton.NormalForeColor;
            closeButton.PressedImageTint = closeButton.NormalForeColor;
            closeButton.HoverForeColor = doneButton.ForeColor;
            closeButton.HoverImageTint = doneButton.ForeColor;

            expandYearButton.NormalForeColor = Color.FromArgb(128, ForeColor);
            expandYearButton.NormalImageTint = expandYearButton.NormalForeColor;
            expandYearButton.PressedForeColor = Color.FromArgb(72, ForeColor);
            expandYearButton.PressedImageTint = expandYearButton.PressedForeColor;
            expandYearButton.HoverForeColor = Color.FromArgb(96, ForeColor);
            expandYearButton.HoverImageTint = expandYearButton.HoverForeColor;

            if (monthDayPickerControl != null)
            {
                monthDayPickerControl.ForeColor = doneButton.ForeColor;
            }

            if (monthDayPickerControl != null)
            {
                yearPickerControl.ForeColor = doneButton.ForeColor;
            }
        }

        void SetPage(UserControl pageControl)
        {
            pagePanel.Controls.Clear();
            pagePanel.Controls.Add(pageControl);
        }

        private void cuiButton3_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cuiButton2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        internal void SetYear(int year, bool returnToChoosingDay = true)
        {
            int fixedDay = Math.Min(Value.Day, DateTime.DaysInMonth(year, Value.Month));
            Value = new DateTime(year, Value.Month, fixedDay);

            if (returnToChoosingDay)
            {
                SetPage(monthDayPickerControl);
            }
        }

        internal void SetDayMonth(int day, int month)
        {
            int fixedDay = Math.Min(day, DateTime.DaysInMonth(Value.Year, month));
            Value = new DateTime(Value.Year, month, fixedDay);
        }

        private void cuiButton1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cuiButton5_Click(object sender, EventArgs e)
        {
            if (pagePanel.Controls[0] == monthDayPickerControl)
            {
                SetPage(yearPickerControl);
            }
            else
            {
                SetPage(monthDayPickerControl);
            }
        }

        private void cuiButton3_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Down || e.KeyCode == Keys.Right)
            {
                ActiveControl = expandYearButton;
                e.IsInputKey = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                ActiveControl = isMonthDayPicker
                    ? monthDayPickerControl.leftMonthButton
                    : yearPickerControl.leftYearButton;

                e.IsInputKey = true;
            }
        }

        private void cuiButton1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Right || e.KeyCode == Keys.Down)
            {
                ActiveControl = isMonthDayPicker
                    ? monthDayPickerControl.SelectedDayButton
                    : yearPickerControl.SelectedYearButton;

                e.IsInputKey = true;
            }
        }

        private void cuiButton2_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                ActiveControl = isMonthDayPicker
                    ? monthDayPickerControl.SelectedDayButton
                    : yearPickerControl.SelectedYearButton;

                e.IsInputKey = true;
            }
            else if (e.KeyCode == Keys.Left)
            {
                ActiveControl = isMonthDayPicker
                    ? monthDayPickerControl.rightMonthButton
                    : yearPickerControl.rightYearButton;

                e.IsInputKey = true;
            }
        }

        private void cuiButton5_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left)
            {
                ActiveControl = cancelButton;
                e.IsInputKey = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                ActiveControl = isMonthDayPicker
                    ? monthDayPickerControl.SelectedDayButton
                    : yearPickerControl.SelectedYearButton;

                e.IsInputKey = true;
            }
        }
    }
}
