namespace ClassCOS
{
    partial class ExportSeatExcel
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
            Show = new DataGridView();
            Export = new Button();
            MirroringX = new Button();
            MirroringY = new Button();
            MirroringXY = new Button();
            ExportExcel = new SaveFileDialog();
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
            Show.Location = new Point(1, 1);
            Show.MultiSelect = false;
            Show.Name = "Show";
            Show.ReadOnly = true;
            Show.ShowCellErrors = false;
            Show.ShowCellToolTips = false;
            Show.ShowEditingIcon = false;
            Show.ShowRowErrors = false;
            Show.Size = new Size(750, 464);
            Show.TabIndex = 2;
            // 
            // Export
            // 
            Export.Location = new Point(757, 429);
            Export.Name = "Export";
            Export.Size = new Size(107, 25);
            Export.TabIndex = 3;
            Export.Text = "确认导出";
            Export.UseVisualStyleBackColor = true;
            Export.Click += Export_Click;
            // 
            // MirroringX
            // 
            MirroringX.Location = new Point(757, 12);
            MirroringX.Name = "MirroringX";
            MirroringX.Size = new Size(107, 25);
            MirroringX.TabIndex = 4;
            MirroringX.Text = "X轴镜像";
            MirroringX.UseVisualStyleBackColor = true;
            MirroringX.Click += MirroringX_Click;
            // 
            // MirroringY
            // 
            MirroringY.Location = new Point(757, 43);
            MirroringY.Name = "MirroringY";
            MirroringY.Size = new Size(107, 25);
            MirroringY.TabIndex = 5;
            MirroringY.Text = "Y轴镜像";
            MirroringY.UseVisualStyleBackColor = true;
            MirroringY.Click += MirroringY_Click;
            // 
            // MirroringXY
            // 
            MirroringXY.Location = new Point(757, 74);
            MirroringXY.Name = "MirroringXY";
            MirroringXY.Size = new Size(107, 25);
            MirroringXY.TabIndex = 6;
            MirroringXY.Text = "双轴轴镜像";
            MirroringXY.UseVisualStyleBackColor = true;
            MirroringXY.Click += MirroringXY_Click;
            // 
            // ExportExcel
            // 
            ExportExcel.FileName = "座位表.xlsx";
            ExportExcel.Filter = "Excel 文件(*.xlsx)|*.xlsx";
            ExportExcel.Title = "导出为Excel";
            // 
            // ExportSeatExcel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(876, 466);
            Controls.Add(MirroringXY);
            Controls.Add(MirroringY);
            Controls.Add(MirroringX);
            Controls.Add(Export);
            Controls.Add(Show);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ExportSeatExcel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "预览导出";
            Load += ExportSeatExcel_Load;
            ((System.ComponentModel.ISupportInitialize)Show).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Show;
        private Button Export;
        private Button MirroringX;
        private Button MirroringY;
        private Button MirroringXY;
        private SaveFileDialog ExportExcel;
    }
}