using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClassCOS
{
    public partial class Start : Form
    {
        public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);
        private List<string> AllStudentList = new List<string>();
        private List<string> WaitStudentList = new List<string>();
        private List<string> MissStudentList = new List<string>();
        private List<string> Seat = new List<string>();
        private string SeatPath;
        private string NowStudentName = "NULL";
        public Start()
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
            string text = Show.Rows[e.RowIndex].HeaderCell.Value?.ToString();
            if (!string.IsNullOrEmpty(text))
            {
                Rectangle rect = new Rectangle(
                    e.RowBounds.X,
                    e.RowBounds.Y,
                    Show.RowHeadersWidth,
                    e.RowBounds.Height);

                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    Show.RowHeadersDefaultCellStyle.Font ?? Show.Font,
                    rect,
                    Show.RowHeadersDefaultCellStyle.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private void Start_Load(object sender, EventArgs e)
        {
            InitializeFile();
            Show.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            Show.RowHeadersWidth = 30;
            WaitStudent.Items.Clear();
            WaitStudent.Items.Add("无数据");
            NowStudent.Text = "无数据";
            MissStudent.Items.Clear();
            MissStudent.Items.Add("无数据");
        }

        private void InitializeFile()
        {
            //读取文件
            Seat = new List<string>();
            Global.ReadData(Seat, "Template.json");
            //删除原有的行和列
            Show.Rows.Clear();
            Show.Columns.Clear();

            //初始化滚木
            for (int i = 0; i < Global.ClassSizeX; i++)
            {
                Show.Columns.Add(i.ToString(), (i + 1).ToString());
            }
            for (int i = 0; i < Global.ClassSizeY; i++)
            {
                Show.Rows.Add();
                Show.Rows[i].Tag = (i + 1).ToString();
                Show.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            //绘制座位表
            for (int i = 0; i < Global.ClassSizeY; i++)
            {
                for (int j = 0; j < Global.ClassSizeX; j++)
                {
                    int num = Global.ClassSizeX * i + j;
                    DataGridViewCell cell = Show.Rows[i].Cells[j];
                    switch (Seat[num])
                    {
                        case "Aisle":
                            break;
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
                        default:
                            cell.Style.BackColor = Hex("#FFE699");
                            cell.Value = Seat[num];
                            break;
                    }
                }
            }

            //静止用户按列重新排序
            foreach (DataGridViewColumn col in Show.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col in Show.Columns)
            {
                col.Width = 56;
            }
            //清除选择
            Show.ClearSelection();
        }

        private void Refresh_WaitStudent()
        {
            WaitStudent.Items.Clear();
            for (int i = 0; i < WaitStudentList.Count; i++)
            {
                WaitStudent.Items.Add(WaitStudentList[i]);
            }
        }

        private void Refresh_MissStudent()
        {
            MissStudent.Items.Clear();
            for (int i = 0; i < MissStudentList.Count; i++)
            {
                MissStudent.Items.Add(MissStudentList[i]);
            }
        }

        private void ImportStudent_Click(object sender, EventArgs e)
        {
            if (AllStudentList.Count != 0)
            {
                if (MessageBox.Show("即将覆盖学生座位数据，是否继续？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    string awa = "滚木";
                }
                else return;
            }
            // 初始化默认目录（程序所在目录）
            ImportStudentOF.InitialDirectory = Application.StartupPath;
            // 弹出窗口；传 this 表示依附当前窗体
            if (ImportStudentOF.ShowDialog(this) == DialogResult.OK)
            {
                //读取
                AllStudentList = File.ReadAllLines(ImportStudentOF.FileName)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();
                //初始化
                NowStudentName = AllStudentList[0];
                for (int i = 1; i < AllStudentList.Count; i++) WaitStudentList.Add(AllStudentList[i]);
                ImportStudentOF.FileName = "";
                //显示
                Refresh_WaitStudent();
                NowStudent.Text = NowStudentName;
                MissStudent.Items.Clear();
                MissStudent.Items.Add("无过号");
                //清空座位
                Global.ReadData(AllStudentList, "Template.json");
                InitializeFile();
            }
            //清除选择
            Show.ClearSelection();
        }

        private void Pass_Click(object sender, EventArgs e)
        {
            if (WaitStudentList.Count == 0)
            {
                MessageBox.Show("未导入学生或等待学生为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //添加过号学生
            MissStudentList.Add(NowStudentName);
            Refresh_MissStudent();
            //下一个
            NowStudentName = WaitStudentList[0];
            NowStudent.Text = NowStudentName;
            //刷新等待学生
            WaitStudentList.RemoveAt(0);
            Refresh_WaitStudent();
        }

        private void Choose_Click(object sender, EventArgs e)
        {
            if (WaitStudentList.Count == 0 && NowStudentName == "NULL")
            {
                MessageBox.Show("未导入学生或等待学生为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int row;
            int col;
            if (Show.SelectedCells.Count > 0)
            {
                //读取更改的单元格
                var cell = Show.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                if (Seat[num] != "Seat")
                {
                    MessageBox.Show("非法座位或已占用");
                    return;
                }
                //设置单元格+写入文件
                cell.Value = NowStudentName;
                cell.Style.BackColor = Hex("#FFE699");
                Seat[num] = NowStudentName;
                //下一个
                if (WaitStudentList.Count == 0)
                {
                    NowStudentName = "NULL";
                    NowStudent.Text = "全部选完";
                    WaitStudentList.Clear();
                    WaitStudent.Items.Clear();
                    WaitStudent.Items.Add("全部选完");
                }
                else
                {
                    NowStudentName = WaitStudentList[0];
                    NowStudent.Text = NowStudentName;
                    WaitStudentList.RemoveAt(0);
                    Refresh_WaitStudent();
                }
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Show.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Show.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Show.ClearSelection();
        }

        private void MissReselection_Click(object sender, EventArgs e)
        {
            if (MissStudent.SelectedIndex == -1 || MissStudent.SelectedItem.ToString() == "无过号")
            {
                MessageBox.Show("未选择过号学生或无过号学生");
                return;
            }
            int row;
            int col;
            if (Show.SelectedCells.Count > 0)
            {
                //读取更改的单元格
                var cell = Show.SelectedCells[0];
                row = cell.RowIndex;
                col = cell.ColumnIndex;
                int num = Global.ClassSizeX * row + col;
                if (Seat[num] != "Seat")
                {
                    MessageBox.Show("非法座位或已占用");
                    return;
                }
                //设置单元格+写入文件
                cell.Value = MissStudent.SelectedItem.ToString();
                cell.Style.BackColor = Hex("#FFE699");
                Seat[num] = MissStudent.SelectedItem.ToString();
                //下一个
                if (MissStudentList.Count == 1)
                {
                    MissStudentList.Clear();
                    MissStudent.Items.Clear();
                    MissStudent.Items.Add("无过号");
                }
                else
                {
                    MissStudentList.RemoveAt(MissStudent.SelectedIndex);
                    Refresh_MissStudent();
                }
            }
            else
            {
                MessageBox.Show("单元格无效选择");
            }
            //静止用户按列重新排序
            foreach (DataGridViewColumn col_ in Show.Columns)
            {
                col_.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //设置行宽度
            foreach (DataGridViewColumn col_ in Show.Columns)
            {
                col_.Width = 56;
            }
            //清除选择
            Show.ClearSelection();
        }

        private void ExportSeat_Click(object sender, EventArgs e)
        {
            //var SaveSeat
        }
    }
}
