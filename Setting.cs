using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace ClassCOS
{
    public partial class Setting : Form
    {
        public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);
        public Setting()
        {
            InitializeComponent();
        }

        private void Template_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // 系统已经正常画完单元格了，这里只用背景和边框把行表头重画一遍
            // 不画 ContentForeground，小三角就没了
            e.PaintHeader(
                DataGridViewPaintParts.Background |
                DataGridViewPaintParts.Border |
                DataGridViewPaintParts.SelectionBackground |
                DataGridViewPaintParts.Focus);

            // 如果行表头需要显示文字（比如名字），在这里补画
            string text = Template.Rows[e.RowIndex].HeaderCell.Value?.ToString();
            if (!string.IsNullOrEmpty(text))
            {
                Rectangle rect = new Rectangle(
                    e.RowBounds.X,
                    e.RowBounds.Y,
                    Template.RowHeadersWidth,
                    e.RowBounds.Height);

                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    Template.RowHeadersDefaultCellStyle.Font ?? Template.Font,
                    rect,
                    Template.RowHeadersDefaultCellStyle.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private void Setting_Load(object sender, EventArgs e)
        {
            InitializeFile();
            Template.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            Template.RowHeadersWidth = 30;
        }

        private void Size_Click(object sender, EventArgs e)
        {
            SetClassSize cin = new SetClassSize();
            cin.ShowDialog();
            InitializeFile();
        }

        private void InitializeFile()
        {
            //读取文件
            List<string> Seat = new List<string>();
            Global.ReadData(Seat, "Template.json");
            //删除原有的行和列
            Template.Rows.Clear();
            Template.Columns.Clear();

            //初始化滚木
            for (int i = 0; i < Global.ClassSizeX; i++)
            {
                Template.Columns.Add(i.ToString(), (i + 1).ToString());
            }
            for (int i = 0; i < Global.ClassSizeY; i++)
            {
                Template.Rows.Add();
                Template.Rows[i].Tag = (i + 1).ToString();
                Template.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            //绘制座位表
            for (int i = 0; i < Global.ClassSizeY; i++)
            {
                for (int j = 0; j < Global.ClassSizeX; j++)
                {
                    int num = Global.ClassSizeX * i + j;
                    DataGridViewCell cell = Template.Rows[i].Cells[j];
                    switch (Seat[num])
                    {
                        case "Seat":
                            cell.Style.BackColor = Hex("#C6E0B4");
                            cell.Value = "可选";
                            break;
                        case "Platform":
                            cell.Style.BackColor = Hex("#BDD7EE");
                            cell.Value = "讲台";
                            break;
                        case "FrontDoor":
                            cell.Style.BackColor = Hex("#FCE4D6");
                            cell.Value = "前门";
                            break;
                        case "BackDoor":
                            cell.Style.BackColor = Hex("#FCE4D6");
                            cell.Value = "后门";
                            break;
                        case "Window":
                            cell.Style.BackColor = Hex("#D9E2F3");
                            cell.Value = "窗户";
                            break;
                    }
                }
            }

            //静止用户按列重新排序
            foreach (DataGridViewColumn col in Template.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col in Template.Columns)
            {
                col.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void Seat_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "可选";
                cell.Style.BackColor = Hex("#C6E0B4");
                Seat[num] = "Seat";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void Aisle_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "";
                cell.Style.BackColor = SystemColors.Window;
                Seat[num] = "Aisle";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void Platform_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "讲台";
                cell.Style.BackColor = Hex("#BDD7EE");
                Seat[num] = "Platform";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void FrontDoor_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "前门";
                cell.Style.BackColor = Hex("#FCE4D6");
                Seat[num] = "FrontDoor";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void BackDoor_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "后门";
                cell.Style.BackColor = Hex("#FCE4D6");
                Seat[num] = "BackDoor";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }

        private void Window_Click(object sender, EventArgs e)
        {
            int row;
            int col;
            if (Template.SelectedCells.Count > 0)
            {
                //读取文件
                List<string> Seat = new List<string>();
                Global.ReadData(Seat, "Template.json");
                //读取更改的单元格
                var cell = Template.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                //设置单元格+写入文件
                cell.Value = "窗户";
                cell.Style.BackColor = Hex("#D9E2F3");
                Seat[num] = "Window";
                Global.WriteData(Seat, "Template.json");
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Template.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Template.ClearSelection();
        }
    }
}
