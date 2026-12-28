using HartUI.Components;
using System.Drawing;

namespace HartUI.Controls.Forms
{
    partial class DatePicker
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pagePanel = new System.Windows.Forms.Panel();
            this.expandYearButton = new HartUI.Controls.cuiButton();
            this.cancelButton = new HartUI.Controls.cuiButton();
            this.doneButton = new HartUI.Controls.cuiButton();
            this.closeButton = new HartUI.Controls.cuiButton();
            this.dateLabel = new HartUI.Controls.cuiLabel();
            this.cuiFormRounder1 = new HartUI.Components.cuiFormRounder();
            this.cuiFormDrag1 = new HartUI.Components.cuiFormDrag(this.components);
            this.cuiControlDrag1 = new HartUI.Components.cuiControlDrag(this.components);
            this.SuspendLayout();
            // 
            // pagePanel
            // 
            this.pagePanel.BackColor = System.Drawing.Color.Transparent;
            this.pagePanel.Location = new System.Drawing.Point(11, 50);
            this.pagePanel.Name = "pagePanel";
            this.pagePanel.Size = new System.Drawing.Size(376, 196);
            this.pagePanel.TabIndex = 26;
            // 
            // expandYearButton
            // 
            this.expandYearButton.CheckButton = false;
            this.expandYearButton.Checked = false;
            this.expandYearButton.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.expandYearButton.CheckedForeColor = System.Drawing.Color.Empty;
            this.expandYearButton.CheckedImageTint = System.Drawing.Color.Empty;
            this.expandYearButton.CheckedOutline = System.Drawing.Color.Empty;
            this.expandYearButton.Content = "";
            this.expandYearButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.expandYearButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.expandYearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.expandYearButton.ForeColor = System.Drawing.Color.Gray;
            this.expandYearButton.HoverBackground = System.Drawing.Color.Empty;
            this.expandYearButton.HoverForeColor = System.Drawing.Color.Empty;
            this.expandYearButton.HoverImageTint = System.Drawing.Color.Gray;
            this.expandYearButton.HoverOutline = System.Drawing.Color.Empty;
            this.expandYearButton.Image = global::HartUI.Properties.Resources.down_arrow;
            this.expandYearButton.ImageExpand = new System.Drawing.Point(2, 2);
            this.expandYearButton.Location = new System.Drawing.Point(16, 10);
            this.expandYearButton.Name = "expandYearButton";
            this.expandYearButton.NormalBackground = System.Drawing.Color.Empty;
            this.expandYearButton.NormalForeColor = System.Drawing.Color.Gray;
            this.expandYearButton.NormalImageTint = System.Drawing.Color.Gray;
            this.expandYearButton.NormalOutline = System.Drawing.Color.Empty;
            this.expandYearButton.OutlineThickness = 1.6F;
            this.expandYearButton.Padding = new System.Windows.Forms.Padding(12);
            this.expandYearButton.PressedBackground = System.Drawing.Color.Empty;
            this.expandYearButton.PressedForeColor = System.Drawing.Color.Empty;
            this.expandYearButton.PressedImageTint = System.Drawing.Color.Gray;
            this.expandYearButton.PressedOutline = System.Drawing.Color.Empty;
            this.expandYearButton.Rounding = new System.Windows.Forms.Padding(8);
            this.expandYearButton.Size = new System.Drawing.Size(29, 29);
            this.expandYearButton.TabIndex = 27;
            this.expandYearButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.expandYearButton.TextPadding = 12;
            this.expandYearButton.TextSpacing = 2;
            this.expandYearButton.Click += new System.EventHandler(this.cuiButton5_Click);
            this.expandYearButton.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.cuiButton5_PreviewKeyDown);
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.CheckButton = false;
            this.cancelButton.Checked = false;
            this.cancelButton.CheckedBackground = System.Drawing.Color.Empty;
            this.cancelButton.CheckedForeColor = System.Drawing.Color.White;
            this.cancelButton.CheckedImageTint = System.Drawing.Color.White;
            this.cancelButton.CheckedOutline = System.Drawing.Color.Empty;
            this.cancelButton.Content = "Cancel";
            this.cancelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.cancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cancelButton.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelButton.HoverForeColor = System.Drawing.Color.White;
            this.cancelButton.HoverImageTint = System.Drawing.Color.White;
            this.cancelButton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelButton.Image = global::HartUI.Properties.Resources.crossmark;
            this.cancelButton.ImageExpand = new System.Drawing.Point(2, 2);
            this.cancelButton.Location = new System.Drawing.Point(202, 258);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cancelButton.NormalForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cancelButton.NormalImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cancelButton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelButton.OutlineThickness = 1F;
            this.cancelButton.Padding = new System.Windows.Forms.Padding(12);
            this.cancelButton.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cancelButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.cancelButton.PressedOutline = System.Drawing.Color.Empty;
            this.cancelButton.Rounding = new System.Windows.Forms.Padding(8);
            this.cancelButton.Size = new System.Drawing.Size(186, 43);
            this.cancelButton.TabIndex = 24;
            this.cancelButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.cancelButton.TextPadding = 12;
            this.cancelButton.TextSpacing = 2;
            this.cancelButton.Click += new System.EventHandler(this.cuiButton3_Click);
            this.cancelButton.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.cuiButton3_PreviewKeyDown);
            // 
            // doneButton
            // 
            this.doneButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.doneButton.CheckButton = false;
            this.doneButton.Checked = false;
            this.doneButton.CheckedBackground = System.Drawing.Color.Empty;
            this.doneButton.CheckedForeColor = System.Drawing.Color.White;
            this.doneButton.CheckedImageTint = System.Drawing.Color.White;
            this.doneButton.CheckedOutline = System.Drawing.Color.Empty;
            this.doneButton.Content = "Done";
            this.doneButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.doneButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.doneButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.doneButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.doneButton.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.doneButton.HoverForeColor = System.Drawing.Color.White;
            this.doneButton.HoverImageTint = System.Drawing.Color.White;
            this.doneButton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.doneButton.Image = global::HartUI.Properties.Resources.yes;
            this.doneButton.ImageExpand = new System.Drawing.Point(2, 2);
            this.doneButton.Location = new System.Drawing.Point(10, 258);
            this.doneButton.Name = "doneButton";
            this.doneButton.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.doneButton.NormalForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.doneButton.NormalImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.doneButton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.doneButton.OutlineThickness = 1F;
            this.doneButton.Padding = new System.Windows.Forms.Padding(12);
            this.doneButton.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.doneButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.doneButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.doneButton.PressedOutline = System.Drawing.Color.Empty;
            this.doneButton.Rounding = new System.Windows.Forms.Padding(8);
            this.doneButton.Size = new System.Drawing.Size(186, 43);
            this.doneButton.TabIndex = 23;
            this.doneButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.doneButton.TextPadding = 12;
            this.doneButton.TextSpacing = 2;
            this.doneButton.Click += new System.EventHandler(this.cuiButton2_Click);
            this.doneButton.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.cuiButton2_PreviewKeyDown);
            // 
            // closeButton
            // 
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.closeButton.CheckButton = false;
            this.closeButton.Checked = false;
            this.closeButton.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.closeButton.CheckedForeColor = System.Drawing.Color.White;
            this.closeButton.CheckedImageTint = System.Drawing.Color.White;
            this.closeButton.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.closeButton.Content = "";
            this.closeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.closeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.closeButton.ForeColor = System.Drawing.Color.Gray;
            this.closeButton.HoverBackground = System.Drawing.Color.Empty;
            this.closeButton.HoverForeColor = System.Drawing.Color.White;
            this.closeButton.HoverImageTint = System.Drawing.Color.White;
            this.closeButton.HoverOutline = System.Drawing.Color.Empty;
            this.closeButton.Image = global::HartUI.Properties.Resources.crossmark;
            this.closeButton.ImageExpand = new System.Drawing.Point(2, 2);
            this.closeButton.Location = new System.Drawing.Point(355, 1);
            this.closeButton.Name = "closeButton";
            this.closeButton.NormalBackground = System.Drawing.Color.Empty;
            this.closeButton.NormalForeColor = System.Drawing.Color.Gray;
            this.closeButton.NormalImageTint = System.Drawing.Color.Gray;
            this.closeButton.NormalOutline = System.Drawing.Color.Empty;
            this.closeButton.OutlineThickness = 1.6F;
            this.closeButton.Padding = new System.Windows.Forms.Padding(12);
            this.closeButton.PressedBackground = System.Drawing.Color.Empty;
            this.closeButton.PressedForeColor = System.Drawing.Color.White;
            this.closeButton.PressedImageTint = System.Drawing.Color.Gray;
            this.closeButton.PressedOutline = System.Drawing.Color.Empty;
            this.closeButton.Rounding = new System.Windows.Forms.Padding(8);
            this.closeButton.Size = new System.Drawing.Size(43, 43);
            this.closeButton.TabIndex = 21;
            this.closeButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.closeButton.TextPadding = 12;
            this.closeButton.TextSpacing = 2;
            this.closeButton.Click += new System.EventHandler(this.cuiButton1_Click);
            this.closeButton.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.cuiButton1_PreviewKeyDown);
            // 
            // dateLabel
            // 
            this.dateLabel.Content = "yyyy,\\ xxxxxxxxx";
            this.dateLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.dateLabel.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.dateLabel.HorizontalAlignment = System.Drawing.StringAlignment.Near;
            this.dateLabel.Location = new System.Drawing.Point(51, 16);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(261, 15);
            this.dateLabel.TabIndex = 25;
            this.dateLabel.TabStop = false;
            // 
            // cuiFormRounder1
            // 
            this.cuiFormRounder1.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiFormRounder1.Rounding = 8;
            this.cuiFormRounder1.TargetForm = this;
            // 
            // cuiFormDrag1
            // 
            this.cuiFormDrag1.TargetForm = this;
            // 
            // cuiControlDrag1
            // 
            this.cuiControlDrag1.TargetControl = this.dateLabel;
            // 
            // DatePicker
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(400, 313);
            this.Controls.Add(this.expandYearButton);
            this.Controls.Add(this.pagePanel);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.doneButton);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.dateLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DatePicker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "DatePicker";
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion
        private cuiFormDrag cuiFormDrag1;
        private cuiLabel dateLabel;
        private System.Windows.Forms.Panel pagePanel;
        private cuiControlDrag cuiControlDrag1;
        private cuiButton expandYearButton;
        public Components.cuiFormRounder cuiFormRounder1;
        protected internal cuiButton doneButton;
        protected internal cuiButton cancelButton;
        protected internal cuiButton closeButton;
    }
}