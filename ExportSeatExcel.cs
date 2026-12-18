using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClassCOS
{
    public partial class ExportSeatExcel : Form
    {
        public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);
        private List<string> Seat = new List<string>();

        public ExportSeatExcel(List<string> SeatData)
        {
            InitializeComponent();
            Seat = SeatData;
            InitializeShow();
        }

        private void ExportSeatExcel_Load(object sender, EventArgs e)
        {
            // 选中颜色和普通颜色设成一样，选不选看起来没区别
            Show.DefaultCellStyle.SelectionBackColor = Show.DefaultCellStyle.BackColor;
            Show.DefaultCellStyle.SelectionForeColor = Show.DefaultCellStyle.ForeColor;

            // 禁止用键盘切换焦点
            Show.TabStop = false;

            // 禁止多选
            Show.MultiSelect = false;

            // 一有选中就立刻清掉
            Show.SelectionChanged += (s, e) => Show.ClearSelection();
            Show.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            Show.RowHeadersWidth = 30;

            // 隐藏列表头
            Show.ColumnHeadersVisible = false;

            // 隐藏行表头
            Show.RowHeadersVisible = false;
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
                            cell.Value = "空座位";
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

        private void Export_Click(object sender, EventArgs e)
        {
            //// 1. 弹出保存文件对话框
            //using (SaveFileDialog sfd = new SaveFileDialog())
            //{
            //    sfd.Title = "导出为 Excel";
            //    sfd.Filter = "Excel 文件(*.xlsx)|*.xlsx";
            //    sfd.FileName = "座位表.xlsx";
            //    if (sfd.ShowDialog() != DialogResult.OK) return;

            //    // 2. 创建 Excel 工作簿和工作表
            //    using (XLWorkbook workbook = new XLWorkbook())
            //    {
            //        IXLWorksheet worksheet = workbook.Worksheets.Add("座位表");



            //        // 3. 只写入数据行（不再写表头，从 Excel 第 1 行开始写）
            //        int excelRow = 1;
            //        for (int row = 0; row < Show.Rows.Count; row++)
            //        {
            //            //if (Show.Rows[row].IsNewRow) continue; // 跳过底部空白新增行

            //            for (int col = 0; col < Show.Columns.Count; col++)
            //            {
            //                worksheet.Cell(excelRow, col + 1).Value =
            //                    Show.Rows[row].Cells[col].Value?.ToString() ?? "";
            //            }
            //            excelRow++;
            //        }

            //        // 4. 给实际写出的数据区域加边框
            //        if (excelRow > 1)
            //        {
            //            IXLRange dataRange = worksheet.Range(1, 1, excelRow - 1, Show.Columns.Count);
            //            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            //            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            //        }

            //        // 5. 保存文件
            //        workbook.SaveAs(sfd.FileName);
            //    }

            //}

            if (ExportExcel.ShowDialog() != DialogResult.OK) return;

            XLWorkbook Excel = new XLWorkbook();
        }

        private void MirroringX_Click(object sender, EventArgs e)
        {
            string[,] Seat = new string[Global.ClassSizeX, Global.ClassSizeY];
            string[,] SeatM = new string[Global.ClassSizeX, Global.ClassSizeY];
            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    Seat[x, y] = this.Seat[y * Global.ClassSizeX + x];
                }
            }

            for (int x = Global.ClassSizeX - 1, xb = 0; x >= 0; x--, xb++)
                for (int y = 0; y < Global.ClassSizeY; y++)
                    SeatM[xb, y] = Seat[x, y];

            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    this.Seat[y * Global.ClassSizeX + x] = SeatM[x, y];
                }
            }

            InitializeShow();
        }

        private void MirroringY_Click(object sender, EventArgs e)
        {
            string[,] Seat = new string[Global.ClassSizeX, Global.ClassSizeY];
            string[,] SeatM = new string[Global.ClassSizeX, Global.ClassSizeY];
            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    Seat[x, y] = this.Seat[y * Global.ClassSizeX + x];
                }
            }

            for (int y = Global.ClassSizeY - 1, yb = 0; y >= 0; y--, yb++)
                for (int x = 0; x < Global.ClassSizeX; x++)
                    SeatM[x, yb] = Seat[x, y];

            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    this.Seat[y * Global.ClassSizeX + x] = SeatM[x, y];
                }
            }

            InitializeShow();
        }

        private void MirroringXY_Click(object sender, EventArgs e)
        {
            string[,] Seat = new string[Global.ClassSizeX, Global.ClassSizeY];
            string[,] SeatM = new string[Global.ClassSizeX, Global.ClassSizeY];
            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    Seat[x, y] = this.Seat[y * Global.ClassSizeX + x];
                }
            }

            for (int x = Global.ClassSizeX - 1, xb = 0; x >= 0; x--, xb++)
                for (int y = 0; y < Global.ClassSizeY; y++)
                    SeatM[xb, y] = Seat[x, y];

            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    this.Seat[y * Global.ClassSizeX + x] = SeatM[x, y];
                }
            }




            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    Seat[x, y] = this.Seat[y * Global.ClassSizeX + x];
                }
            }

            for (int y = Global.ClassSizeY - 1, yb = 0; y >= 0; y--, yb++)
                for (int x = 0; x < Global.ClassSizeX; x++)
                    SeatM[x, yb] = Seat[x, y];

            for (int y = 0; y < Global.ClassSizeY; y++)
            {
                for (int x = 0; x < Global.ClassSizeX; x++)
                {
                    this.Seat[y * Global.ClassSizeX + x] = SeatM[x, y];
                }
            }
            InitializeShow();
        }
    }
}
