namespace ClassCOS
{
    partial class ShowSeat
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            Show = new DataGridView();
            OnlyTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)Show).BeginInit();
            SuspendLayout();
            // 
            // Show
            // 
            Show.AllowUserToAddRows = false;
            Show.AllowUserToDeleteRows = false;
            Show.AllowUserToResizeColumns = false;
            Show.AllowUserToResizeRows = false;
            Show.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            Show.DefaultCellStyle = dataGridViewCellStyle1;
            Show.Dock = DockStyle.Fill;
            Show.Location = new Point(0, 0);
            Show.MultiSelect = false;
            Show.Name = "Show";
            Show.ReadOnly = true;
            Show.ShowCellErrors = false;
            Show.ShowCellToolTips = false;
            Show.ShowEditingIcon = false;
            Show.ShowRowErrors = false;
            Show.Size = new Size(1600, 600);
            Show.TabIndex = 3;
            Show.RowPostPaint += Show_RowPostPaint;
            // 
            // OnlyTimer
            // 
            OnlyTimer.Enabled = true;
            OnlyTimer.Interval = 2000;
            OnlyTimer.Tick += OnlyTimer_Tick;
            // 
            // ShowSeat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 600);
            Controls.Add(Show);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "ShowSeat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShowSeat";
            WindowState = FormWindowState.Maximized;
            Load += ShowSeat_Load;
            ((System.ComponentModel.ISupportInitialize)Show).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Show;
        private System.Windows.Forms.Timer OnlyTimer;
    }
}