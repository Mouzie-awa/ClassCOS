namespace ClassCOS
{
    partial class SetShow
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
            ShowRealTime = new Button();
            ShowFile = new Button();
            OpenSeatFile = new OpenFileDialog();
            SuspendLayout();
            // 
            // ShowRealTime
            // 
            ShowRealTime.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ShowRealTime.Location = new Point(55, 115);
            ShowRealTime.Name = "ShowRealTime";
            ShowRealTime.Size = new Size(134, 35);
            ShowRealTime.TabIndex = 0;
            ShowRealTime.Text = "实时展示";
            ShowRealTime.UseVisualStyleBackColor = true;
            ShowRealTime.Click += ShowRealTime_Click;
            // 
            // ShowFile
            // 
            ShowFile.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ShowFile.Location = new Point(55, 256);
            ShowFile.Name = "ShowFile";
            ShowFile.Size = new Size(134, 35);
            ShowFile.TabIndex = 1;
            ShowFile.Text = "选择文件";
            ShowFile.UseVisualStyleBackColor = true;
            ShowFile.Click += ShowFile_Click;
            // 
            // OpenSeatFile
            // 
            OpenSeatFile.Filter = "JSON文件(*.json)|*.json";
            OpenSeatFile.Title = "请选择座位数据";
            // 
            // SetShow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(241, 432);
            Controls.Add(ShowFile);
            Controls.Add(ShowRealTime);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SetShow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置展示";
            Load += SetShow_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button ShowRealTime;
        private Button ShowFile;
        private OpenFileDialog OpenSeatFile;
    }
}