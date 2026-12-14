using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClassCOS
{
    public partial class Setting : Form
    {
        public Setting()
        {
            InitializeComponent();
        }

        private void Size_Click(object sender, EventArgs e)
        {
            SetClassSize cin = new SetClassSize();
            cin.ShowDialog();
        }
    }
}
