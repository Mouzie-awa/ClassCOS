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
            Seat = new Button();
            Aisle = new Button();
            Platform = new Button();
            FrontDoor = new Button();
            Window = new Button();
            BackDoor = new Button();
            ((System.ComponentModel.ISupportInitialize)Template).BeginInit();
            SuspendLayout();
            // 
            // Template
            // 
            Template.AllowUserToAddRows = false;
            Template.AllowUserToDeleteRows = false;
            Template.AllowUserToResizeColumns = false;
            Template.AllowUserToResizeRows = false;
            Template.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Template.Location = new Point(12, 12);
            Template.MultiSelect = false;
            Template.Name = "Template";
            Template.ReadOnly = true;
            Template.ShowCellErrors = false;
            Template.ShowCellToolTips = false;
            Template.ShowEditingIcon = false;
            Template.ShowRowErrors = false;
            Template.Size = new Size(750, 464);
            Template.TabIndex = 0;
            Template.RowPostPaint += Template_RowPostPaint;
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
            // Seat
            // 
            Seat.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Seat.Location = new Point(773, 58);
            Seat.Name = "Seat";
            Seat.Size = new Size(120, 31);
            Seat.TabIndex = 2;
            Seat.Text = "设置为座位";
            Seat.UseVisualStyleBackColor = true;
            Seat.Click += Seat_Click;
            // 
            // Aisle
            // 
            Aisle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Aisle.Location = new Point(773, 104);
            Aisle.Name = "Aisle";
            Aisle.Size = new Size(120, 31);
            Aisle.TabIndex = 3;
            Aisle.Text = "设置为过道";
            Aisle.UseVisualStyleBackColor = true;
            Aisle.Click += Aisle_Click;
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
            Platform.Click += Platform_Click;
            // 
            // FrontDoor
            // 
            FrontDoor.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FrontDoor.Location = new Point(773, 196);
            FrontDoor.Name = "FrontDoor";
            FrontDoor.Size = new Size(120, 31);
            FrontDoor.TabIndex = 5;
            FrontDoor.Text = "设置为前门";
            FrontDoor.UseVisualStyleBackColor = true;
            FrontDoor.Click += FrontDoor_Click;
            // 
            // Window
            // 
            Window.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            Window.Location = new Point(773, 286);
            Window.Name = "Window";
            Window.Size = new Size(120, 31);
            Window.TabIndex = 6;
            Window.Text = "设置为窗户";
            Window.UseVisualStyleBackColor = true;
            Window.Click += Window_Click;
            // 
            // BackDoor
            // 
            BackDoor.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            BackDoor.Location = new Point(773, 242);
            BackDoor.Name = "BackDoor";
            BackDoor.Size = new Size(120, 31);
            BackDoor.TabIndex = 7;
            BackDoor.Text = "设置为后门";
            BackDoor.UseVisualStyleBackColor = true;
            BackDoor.Click += BackDoor_Click;
            // 
            // Setting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(903, 488);
            Controls.Add(BackDoor);
            Controls.Add(Window);
            Controls.Add(FrontDoor);
            Controls.Add(Platform);
            Controls.Add(Aisle);
            Controls.Add(Seat);
            Controls.Add(Size);
            Controls.Add(Template);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Setting";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置";
            Load += Setting_Load;
            ((System.ComponentModel.ISupportInitialize)Template).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Template;
        private Button Size;
        private Button Seat;
        private Button Aisle;
        private Button Platform;
        private Button FrontDoor;
        private Button Window;
        private Button BackDoor;
    }
}