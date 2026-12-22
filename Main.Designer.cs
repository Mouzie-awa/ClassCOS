namespace ClassCOS
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Start = new Button();
            Show = new Button();
            Setting = new Button();
            Click = new Label();
            OTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // Start
            // 
            Start.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Start.Location = new Point(73, 75);
            Start.Name = "Start";
            Start.Size = new Size(140, 35);
            Start.TabIndex = 0;
            Start.Text = "开始调换座位";
            Start.UseVisualStyleBackColor = true;
            Start.Click += Start_Click;
            // 
            // Show
            // 
            Show.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Show.Location = new Point(73, 162);
            Show.Name = "Show";
            Show.Size = new Size(140, 35);
            Show.TabIndex = 1;
            Show.Text = "展示新座位表";
            Show.UseVisualStyleBackColor = true;
            Show.Click += Show_Click;
            // 
            // Setting
            // 
            Setting.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Setting.Location = new Point(73, 250);
            Setting.Name = "Setting";
            Setting.Size = new Size(140, 35);
            Setting.TabIndex = 2;
            Setting.Text = "设置";
            Setting.UseVisualStyleBackColor = true;
            Setting.Click += Setting_Click;
            // 
            // Click
            // 
            Click.AutoSize = true;
            Click.Location = new Point(57, 200);
            Click.Name = "Click";
            Click.Size = new Size(175, 15);
            Click.TabIndex = 3;
            Click.Text = "点击此处关闭已打开的展示窗口";
            Click.Visible = false;
            Click.Click += Ch_Click;
            // 
            // OTimer
            // 
            OTimer.Tick += OTimer_Tick;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 436);
            Controls.Add(Click);
            Controls.Add(Setting);
            Controls.Add(Show);
            Controls.Add(Start);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "班级换座位辅助软件";
            Load += Main_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Start;
        private Button Show;
        private Button Setting;
        private Label Click;
        private System.Windows.Forms.Timer OTimer;
    }
}
