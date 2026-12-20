namespace ClassCOS
{
    partial class SetClassSize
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
            Confirm = new Button();
            Cancel = new Button();
            ClassSizeX = new NumericUpDown();
            ClassSizeY = new NumericUpDown();
            Text1 = new Label();
            Text2 = new Label();
            ((System.ComponentModel.ISupportInitialize)ClassSizeX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ClassSizeY).BeginInit();
            SuspendLayout();
            // 
            // Confirm
            // 
            Confirm.Location = new Point(397, 98);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(75, 26);
            Confirm.TabIndex = 0;
            Confirm.Text = "确定";
            Confirm.UseVisualStyleBackColor = true;
            Confirm.Click += Confirm_Click;
            // 
            // Cancel
            // 
            Cancel.Location = new Point(12, 95);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(75, 26);
            Cancel.TabIndex = 1;
            Cancel.Text = "取消";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // ClassSizeX
            // 
            ClassSizeX.Location = new Point(361, 32);
            ClassSizeX.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            ClassSizeX.Name = "ClassSizeX";
            ClassSizeX.Size = new Size(111, 23);
            ClassSizeX.TabIndex = 2;
            // 
            // ClassSizeY
            // 
            ClassSizeY.Location = new Point(361, 65);
            ClassSizeY.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            ClassSizeY.Name = "ClassSizeY";
            ClassSizeY.Size = new Size(111, 23);
            ClassSizeY.TabIndex = 3;
            // 
            // Text1
            // 
            Text1.AutoSize = true;
            Text1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Text1.Location = new Point(12, 32);
            Text1.Name = "Text1";
            Text1.Size = new Size(346, 21);
            Text1.TabIndex = 4;
            Text1.Text = "请输入教室的列数（包括过道、讲台等标识物）";
            // 
            // Text2
            // 
            Text2.AutoSize = true;
            Text2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Text2.Location = new Point(12, 65);
            Text2.Name = "Text2";
            Text2.Size = new Size(346, 21);
            Text2.TabIndex = 5;
            Text2.Text = "请输入教室的行数（包括过道、讲台等标识物）";
            // 
            // SetClassSize
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 138);
            ControlBox = false;
            Controls.Add(Text2);
            Controls.Add(Text1);
            Controls.Add(ClassSizeY);
            Controls.Add(ClassSizeX);
            Controls.Add(Cancel);
            Controls.Add(Confirm);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "SetClassSize";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置班级大小";
            Load += SetClassSize_Load;
            ((System.ComponentModel.ISupportInitialize)ClassSizeX).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClassSizeY).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Confirm;
        private Button Cancel;
        private NumericUpDown ClassSizeX;
        private NumericUpDown ClassSizeY;
        private Label Text1;
        private Label Text2;
    }
}