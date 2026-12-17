using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace ClassCOS
{
    public partial class Start : Form
    {
        public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);
        private List<string> AllStudentList = new List<string>();
        private List<string> WaitStudentList = new List<string>();
        private List<string> MissStudentList = new List<string>();
        private List<string> Seat = new List<string>();
        private string SeatPath = "";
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

        private void InitializeShow()
        {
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

        private void ExportSeatWF(string Path)
        {
            var SaveSeat = new JsonObject();
            SaveSeat["AllStudent"] = new JsonObject();
            SaveSeat["WaitStudent"] = new JsonObject();
            SaveSeat["NowStudent"] = NowStudentName;
            SaveSeat["MissStudent"] = new JsonObject();
            SaveSeat["Seat"] = new JsonObject();
            if (AllStudentList.Count != 0)
            {
                for (int i = 0; i < AllStudentList.Count; i++)
                {
                    SaveSeat["AllStudent"][i.ToString()] = AllStudentList[i];
                }
            }
            else
            {
                SaveSeat["AllStudent"]["0"] = "无数据";
            }

            if (WaitStudentList.Count != 0)
            {
                for (int i = 0; i < WaitStudentList.Count; i++)
                {
                    SaveSeat["WaitStudent"][i.ToString()] = WaitStudentList[i];
                }
            }
            else
            {
                SaveSeat["WaitStudent"]["0"] = "无数据";
            }

            if (MissStudentList.Count != 0)
            {
                for (int i = 0; i < MissStudentList.Count; i++)
                {
                    SaveSeat["MissStudent"][i.ToString()] = MissStudentList[i];
                }
            }
            else
            {
                SaveSeat["MissStudent"]["0"] = "无数据";
            }

            for (int i = 0; i < Seat.Count; i++)
            {
                SaveSeat["Seat"][i.ToString()] = Seat[i];
            }
            //将json数据写入文件
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            File.WriteAllText(Path, SaveSeat.ToJsonString(options));
        }

        private void ImportSeatRF(string Path)
        {
            //清除数据
            AllStudentList.Clear();
            WaitStudentList.Clear();
            MissStudentList.Clear();
            Seat.Clear();
            string GetFile_S = File.ReadAllText(Path);//读取
            JsonNode? GetFile_J = JsonNode.Parse(GetFile_S);//解析
            //提取数据
            for (int i = 0; i < Global.ClassSizeX * Global.ClassSizeY; i++)
            {
                Seat.Add(GetFile_J["Seat"][i.ToString()].GetValue<string>());
            }
            if (GetFile_J["AllStudent"]["0"].GetValue<string>() != "无数据")
            {
                for (int i = 0; i < GetFile_J["AllStudent"].AsObject().Count; i++)
                {
                    AllStudentList.Add(GetFile_J["AllStudent"][i.ToString()].GetValue<string>());
                }
            }
            else AllStudentList = new List<string>();

            if (GetFile_J["WaitStudent"]["0"].GetValue<string>() != "无数据")
            {
                for (int i = 0; i < GetFile_J["WaitStudent"].AsObject().Count; i++)
                {
                    WaitStudentList.Add(GetFile_J["WaitStudent"][i.ToString()].GetValue<string>());
                }
            }
            else WaitStudentList = new List<string>();

            if (GetFile_J["MissStudent"]["0"].GetValue<string>() != "无数据")
            {
                for (int i = 0; i < GetFile_J["MissStudent"].AsObject().Count; i++)
                {
                    MissStudentList.Add(GetFile_J["MissStudent"][i.ToString()].GetValue<string>());
                }
            }
            else MissStudentList = new List<string>();

            if (GetFile_J["NowStudent"].GetValue<string>() != "")
            {
                NowStudentName = GetFile_J["NowStudent"].GetValue<string>();
            }
            else NowStudentName = "NULL";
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
                Global.ReadData(Seat, "Template.json");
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
            SaveFile.Title = "保存模板文件";
            SaveFile.Filter = "JSON文件(*.json)|*.json";
            SaveFile.DefaultExt = "json";               // 默认扩展名
            SaveFile.AddExtension = true;               // 用户没写后缀自动补上
            SaveFile.FileName = "座位.json";        // 默认文件名（只给名字即可）
            SaveFile.InitialDirectory = Application.StartupPath;
            SaveFile.OverwritePrompt = true;            // 已存在时弹“是否覆盖”确认
            SaveFile.RestoreDirectory = true;
            if (SaveFile.ShowDialog() == DialogResult.OK)
            {
                ExportSeatWF(SaveFile.FileName);
                SeatPath = SaveFile.FileName;
            }
        }

        private void ImportSeat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("即将覆盖学生座位数据，是否继续？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string awa = "滚木";
            }
            else return;

            if (SeatOF.ShowDialog(this) == DialogResult.OK)
            {
                ImportSeatRF(SeatOF.FileName);
                SeatPath = SeatOF.FileName;
                InitializeShow();
                Refresh_WaitStudent();
                Refresh_MissStudent();
                NowStudent.Text = NowStudentName;
            }
            //清除选择
            Show.ClearSelection();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (SeatPath == "")
            {
                ExportSeat.PerformClick();
                return;
            }
            ExportSeatWF(SeatPath);
        }

        private void ExportSeatList_Click(object sender, EventArgs e)
        {
            // 1. 弹出保存文件对话框
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "导出为 Excel";
                sfd.Filter = "Excel 文件(*.xlsx)|*.xlsx";
                sfd.FileName = "座位表.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                // 2. 创建 Excel 工作簿和工作表
                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet worksheet = workbook.Worksheets.Add("座位表");

                    // 3. 只写入数据行（不再写表头，从 Excel 第 1 行开始写）
                    int excelRow = 1;
                    for (int row = 0; row < Show.Rows.Count; row++)
                    {
                        if (Show.Rows[row].IsNewRow) continue; // 跳过底部空白新增行

                        for (int col = 0; col < Show.Columns.Count; col++)
                        {
                            worksheet.Cell(excelRow, col + 1).Value =
                                Show.Rows[row].Cells[col].Value?.ToString() ?? "";
                        }
                        excelRow++;
                    }

                    // 4. 给实际写出的数据区域加边框
                    if (excelRow > 1)
                    {
                        IXLRange dataRange = worksheet.Range(1, 1, excelRow - 1, Show.Columns.Count);
                        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    }

                    // 5. 保存文件
                    workbook.SaveAs(sfd.FileName);
                }
            }
        }
    }
}
