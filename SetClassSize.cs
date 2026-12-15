using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClassCOS
{
    public partial class SetClassSize : Form
    {
        public SetClassSize()
        {
            InitializeComponent();
        }

        private void SetClassSize_Load(object sender, EventArgs e)
        {
            ClassSizeX.Value = Global.ClassSizeX;
            ClassSizeY.Value = Global.ClassSizeY;
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("修改班级尺寸将删除模板数据，是否继续？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string awa = "这是一行滚木代码";
            }
            else
            {
                return;
            }
            //写入设置文件
            Global.ClassSizeX = (int)ClassSizeX.Value;
            Global.ClassSizeY = (int)ClassSizeY.Value;
            Global.WriteSetting("Setting.json");
            //初始化模板文件
            List<string> seatList = new List<string>();
            for (int i = 0; i < Global.ClassSizeY; i++)
            {
                for (int j = 0; j < Global.ClassSizeX; j++)
                {
                    seatList.Add("Aisle");
                }
            }
            //写入文件
            Global.WriteData(seatList, "Template.json");
            this.Close();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
