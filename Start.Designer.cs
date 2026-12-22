namespace ClassCOS
{
    partial class Start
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
            Show = new DataGridView();
            WaitStudent = new ListBox();
            Text1 = new Label();
            Text2 = new Label();
            NowStudent = new Label();
            Text3 = new Label();
            MissStudent = new ListBox();
            Choose = new Button();
            Pass = new Button();
            MissReselection = new Button();
            ImportStudent = new Button();
            ImportSeat = new Button();
            ExportSeat = new Button();
            Save = new Button();
            ExportSeatList = new Button();
            ExportWorkList = new Button();
            ImportStudentOF = new OpenFileDialog();
            SeatOF = new OpenFileDialog();
            SaveFile = new SaveFileDialog();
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
            Show.Location = new Point(12, 12);
            Show.MultiSelect = false;
            Show.Name = "Show";
            Show.ReadOnly = true;
            Show.ShowCellErrors = false;
            Show.ShowCellToolTips = false;
            Show.ShowEditingIcon = false;
            Show.ShowRowErrors = false;
            Show.Size = new Size(750, 464);
            Show.TabIndex = 1;
            Show.RowPostPaint += Template_RowPostPaint;
            // 
            // WaitStudent
            // 
            WaitStudent.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            WaitStudent.FormattingEnabled = true;
            WaitStudent.Items.AddRange(new object[] { "待初始化" });
            WaitStudent.Location = new Point(768, 98);
            WaitStudent.Name = "WaitStudent";
            WaitStudent.SelectionMode = SelectionMode.None;
            WaitStudent.Size = new Size(74, 124);
            WaitStudent.TabIndex = 2;
            // 
            // Text1
            // 
            Text1.AutoSize = true;
            Text1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Text1.Location = new Point(766, 75);
            Text1.Name = "Text1";
            Text1.Size = new Size(89, 20);
            Text1.TabIndex = 3;
            Text1.Text = "待选坐学生";
            // 
            // Text2
            // 
            Text2.AutoSize = true;
            Text2.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Text2.Location = new Point(768, 26);
            Text2.Name = "Text2";
            Text2.Size = new Size(91, 15);
            Text2.TabIndex = 4;
            Text2.Text = "当前选选座学生";
            // 
            // NowStudent
            // 
            NowStudent.AutoSize = true;
            NowStudent.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            NowStudent.ForeColor = Color.FromArgb(255, 128, 0);
            NowStudent.Location = new Point(768, 46);
            NowStudent.Name = "NowStudent";
            NowStudent.Size = new Size(92, 25);
            NowStudent.TabIndex = 5;
            NowStudent.Text = "待初始化";
            // 
            // Text3
            // 
            Text3.AutoSize = true;
            Text3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Text3.Location = new Point(1047, 80);
            Text3.Name = "Text3";
            Text3.Size = new Size(73, 20);
            Text3.TabIndex = 7;
            Text3.Text = "过号学生";
            // 
            // MissStudent
            // 
            MissStudent.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            MissStudent.FormattingEnabled = true;
            MissStudent.Items.AddRange(new object[] { "待初始化" });
            MissStudent.Location = new Point(1049, 103);
            MissStudent.Name = "MissStudent";
            MissStudent.Size = new Size(74, 124);
            MissStudent.TabIndex = 6;
            // 
            // Choose
            // 
            Choose.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Choose.Location = new Point(872, 49);
            Choose.Name = "Choose";
            Choose.Size = new Size(153, 32);
            Choose.TabIndex = 8;
            Choose.Text = "确认选座";
            Choose.UseVisualStyleBackColor = true;
            Choose.Click += Choose_Click;
            // 
            // Pass
            // 
            Pass.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Pass.Location = new Point(872, 87);
            Pass.Name = "Pass";
            Pass.Size = new Size(153, 32);
            Pass.TabIndex = 9;
            Pass.Text = "跳过学生";
            Pass.UseVisualStyleBackColor = true;
            Pass.Click += Pass_Click;
            // 
            // MissReselection
            // 
            MissReselection.Location = new Point(1049, 253);
            MissReselection.Name = "MissReselection";
            MissReselection.Size = new Size(75, 23);
            MissReselection.TabIndex = 10;
            MissReselection.Text = "过号重选";
            MissReselection.UseVisualStyleBackColor = true;
            MissReselection.Click += MissReselection_Click;
            // 
            // ImportStudent
            // 
            ImportStudent.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ImportStudent.Location = new Point(763, 424);
            ImportStudent.Name = "ImportStudent";
            ImportStudent.Size = new Size(92, 23);
            ImportStudent.TabIndex = 11;
            ImportStudent.Text = "导入学生列表";
            ImportStudent.UseVisualStyleBackColor = true;
            ImportStudent.Click += ImportStudent_Click;
            // 
            // ImportSeat
            // 
            ImportSeat.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ImportSeat.Location = new Point(856, 424);
            ImportSeat.Name = "ImportSeat";
            ImportSeat.Size = new Size(92, 23);
            ImportSeat.TabIndex = 12;
            ImportSeat.Text = "打开座位表";
            ImportSeat.UseVisualStyleBackColor = true;
            ImportSeat.Click += ImportSeat_Click;
            // 
            // ExportSeat
            // 
            ExportSeat.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ExportSeat.Location = new Point(949, 424);
            ExportSeat.Name = "ExportSeat";
            ExportSeat.Size = new Size(92, 23);
            ExportSeat.TabIndex = 13;
            ExportSeat.Text = "另存为";
            ExportSeat.UseVisualStyleBackColor = true;
            ExportSeat.Click += ExportSeat_Click;
            // 
            // Save
            // 
            Save.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Save.Location = new Point(1042, 424);
            Save.Name = "Save";
            Save.Size = new Size(92, 23);
            Save.TabIndex = 14;
            Save.Text = "保存";
            Save.UseVisualStyleBackColor = true;
            Save.Click += Save_Click;
            // 
            // ExportSeatList
            // 
            ExportSeatList.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ExportSeatList.Location = new Point(763, 453);
            ExportSeatList.Name = "ExportSeatList";
            ExportSeatList.Size = new Size(92, 23);
            ExportSeatList.TabIndex = 15;
            ExportSeatList.Text = "导出为Excel";
            ExportSeatList.UseVisualStyleBackColor = true;
            ExportSeatList.Click += ExportSeatList_Click;
            // 
            // ExportWorkList
            // 
            ExportWorkList.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            ExportWorkList.Location = new Point(856, 453);
            ExportWorkList.Name = "ExportWorkList";
            ExportWorkList.Size = new Size(92, 23);
            ExportWorkList.TabIndex = 16;
            ExportWorkList.Text = "导出作业表";
            ExportWorkList.UseVisualStyleBackColor = true;
            ExportWorkList.Click += ExportWorkList_Click;
            // 
            // ImportStudentOF
            // 
            ImportStudentOF.Filter = "文本文件(*.txt)|*.txt";
            ImportStudentOF.Title = "请选择学生列表";
            // 
            // SeatOF
            // 
            SeatOF.Filter = "JSON文件(*.json)|*.json";
            SeatOF.Title = "请选择座位数据";
            // 
            // OnlyTimer
            // 
            OnlyTimer.Interval = 2000;
            OnlyTimer.Tick += OnlyTimer_Tick;
            // 
            // Start
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 488);
            Controls.Add(ExportWorkList);
            Controls.Add(ExportSeatList);
            Controls.Add(Save);
            Controls.Add(ExportSeat);
            Controls.Add(ImportSeat);
            Controls.Add(ImportStudent);
            Controls.Add(MissReselection);
            Controls.Add(Pass);
            Controls.Add(Choose);
            Controls.Add(Text3);
            Controls.Add(MissStudent);
            Controls.Add(NowStudent);
            Controls.Add(Text2);
            Controls.Add(Text1);
            Controls.Add(WaitStudent);
            Controls.Add(Show);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Start";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "调换座位";
            FormClosing += Start_FormClosing;
            Load += Start_Load;
            ((System.ComponentModel.ISupportInitialize)Show).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Show;
        private ListBox WaitStudent;
        private Label Text1;
        private Label Text2;
        private Label NowStudent;
        private Label Text3;
        private ListBox MissStudent;
        private Button Choose;
        private Button Pass;
        private Button MissReselection;
        private Button ImportStudent;
        private Button ImportSeat;
        private Button ExportSeat;
        private Button Save;
        private Button ExportSeatList;
        private Button ExportWorkList;
        private OpenFileDialog ImportStudentOF;
        private OpenFileDialog SeatOF;
        private SaveFileDialog SaveFile;
        private System.Windows.Forms.Timer OnlyTimer;
    }
}