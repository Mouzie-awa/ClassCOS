using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClassCOS
{
    public partial class SetShow : Form
    {
        public SetShow()
        {
            InitializeComponent();
        }

        private void ShowRealTime_Click(object sender, EventArgs e)
        {
            // 1. 判断是否外接屏幕（多屏）
            if (Screen.AllScreens.Length > 1)
            {
                // 2. 找到非主屏（扩展模式下第二块屏）
                Screen secondScreen = Screen.AllScreens.FirstOrDefault(s => !s.Primary);

                if (secondScreen != null)
                {
                    ShowSeat ShowSeat_Show = new ShowSeat("RealTime");
                    ShowSeat_Show.StartPosition = FormStartPosition.Manual;       // 必须，否则 Location 无效
                    ShowSeat_Show.Location = secondScreen.WorkingArea.Location;   // 放到副屏左上角
                    ShowSeat_Show.Show();
                }
            }
            else
            {
                ShowSeat ShowSeat_Show = new ShowSeat("RealTime");
                ShowSeat_Show.Show();
            }
            this.Close();
        }

        private void ShowFile_Click(object sender, EventArgs e)
        {
            if (OpenSeatFile.ShowDialog(this) == DialogResult.OK)
            {// 1. 判断是否外接屏幕（多屏）
                if (Screen.AllScreens.Length > 1)
                {
                    // 2. 找到非主屏（扩展模式下第二块屏）
                    Screen secondScreen = Screen.AllScreens.FirstOrDefault(s => !s.Primary);

                    if (secondScreen != null)
                    {
                        ShowSeat ShowSeat_Show = new ShowSeat(OpenSeatFile.FileName);
                        ShowSeat_Show.StartPosition = FormStartPosition.Manual;       // 必须，否则 Location 无效
                        ShowSeat_Show.Location = secondScreen.WorkingArea.Location;   // 放到副屏左上角
                        ShowSeat_Show.Show();
                    }
                }
                else
                {
                    ShowSeat ShowSeat_Show = new ShowSeat(OpenSeatFile.FileName);
                    ShowSeat_Show.Show();
                }
                this.Close();
            }
        }

        private void SetShow_Load(object sender, EventArgs e)
        {
            if (Global.ShowSeatIsOpen)
            {
                ShowRealTime.Enabled = false;
                ShowFile.Enabled = false;
            }
        }
    }
}
