namespace ClassCOS
{
    partial class Setting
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
            Template = new DataGridView();
            Size = new Button();
            Able = new Button();
            Unable = new Button();
            Platform = new Button();
            Door = new Button();
            Window = new Button();
            ((System.ComponentModel.ISupportInitialize)Template).BeginInit();
            SuspendLayout();
            // 
            // Template
            // 
            Template.AllowUserToAddRows = false;
            Template.AllowUserToDeleteRows = false;
            Template.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Template.Location = new Point(12, 12);
            Template.Name = "Template";
            Template.ReadOnly = true;
            Template.Size = new Size(750, 464);
            Template.TabIndex = 0;
            // 
            // Size
            // 
            Size.Location = new Point(773, 12);
            Size.Name = "Size";
            Size.Size = new Size(120, 31);
            Size.TabIndex = 1;
            Size.Text = "设置教室大小";
            Size.UseVisualStyleBackColor = true;
            Size.Click += Size_Click;
            // 
            // Able
            // 
            Able.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Able.Location = new Point(773, 58);
            Able.Name = "Able";
            Able.Size = new Size(120, 31);
            Able.TabIndex = 2;
            Able.Text = "设置为可选座位";
            Able.UseVisualStyleBackColor = true;
            // 
            // Unable
            // 
            Unable.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Unable.Location = new Point(773, 104);
            Unable.Name = "Unable";
            Unable.Size = new Size(120, 31);
            Unable.TabIndex = 3;
            Unable.Text = "设置为不可选座位";
            Unable.UseVisualStyleBackColor = true;
            // 
            // Platform
            // 
            Platform.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Platform.Location = new Point(773, 150);
            Platform.Name = "Platform";
            Platform.Size = new Size(120, 31);
            Platform.TabIndex = 4;
            Platform.Text = "设置为讲台";
            Platform.UseVisualStyleBackColor = true;
            // 
            // Door
            // 
            Door.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Door.Location = new Point(773, 196);
            Door.Name = "Door";
            Door.Size = new Size(120, 31);
            Door.TabIndex = 5;
            Door.Text = "设置为门";
            Door.UseVisualStyleBackColor = true;
            // 
            // Window
            // 
            Window.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Window.Location = new Point(773, 242);
            Window.Name = "Window";
            Window.Size = new Size(120, 31);
            Window.TabIndex = 6;
            Window.Text = "设置为窗";
            Window.UseVisualStyleBackColor = true;
            // 
            // Setting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(903, 488);
            Controls.Add(Window);
            Controls.Add(Door);
            Controls.Add(Platform);
            Controls.Add(Unable);
            Controls.Add(Able);
            Controls.Add(Size);
            Controls.Add(Template);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Setting";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置";
            ((System.ComponentModel.ISupportInitialize)Template).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Template;
        private Button Size;
        private Button Able;
        private Button Unable;
        private Button Platform;
        private Button Door;
        private Button Window;
    }
}