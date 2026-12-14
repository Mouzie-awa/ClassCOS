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
            SuspendLayout();
            // 
            // Confirm
            // 
            Confirm.Location = new Point(397, 111);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(75, 23);
            Confirm.TabIndex = 0;
            Confirm.Text = "确定";
            Confirm.UseVisualStyleBackColor = true;
            // 
            // Cancel
            // 
            Cancel.Location = new Point(12, 111);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(75, 23);
            Cancel.TabIndex = 1;
            Cancel.Text = "取消";
            Cancel.UseVisualStyleBackColor = true;
            // 
            // SetClassSize
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 146);
            ControlBox = false;
            Controls.Add(Cancel);
            Controls.Add(Confirm);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "SetClassSize";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "设置班级大小";
            ResumeLayout(false);
        }

        #endregion

        private Button Confirm;
        private Button Cancel;
    }
}