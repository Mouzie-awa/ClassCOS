using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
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
        public static System.Drawing.Color Hex(string hex) => ColorTranslator.FromHtml(hex);
        private List<string> Seat = new List<string>();

        public ExportSeatExcel(List<string> SeatData)
        {
            InitializeComponent();
            Seat = SeatData;
        }

        private void ExportSeatExcel_Load(object sender, EventArgs e)
        {
            InitializeShow();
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
            if (ExportExcel.ShowDialog() != DialogResult.OK) return;

            XLWorkbook Excel = new XLWorkbook();

            IXLWorksheet SeatSheet = Excel.Worksheets.Add("座位表");

            for(int y=0;y<Global.ClassSizeY;y++)
            {
                for(int x=0;x<Global.ClassSizeX;x++)
                {
                    var cell = SeatSheet.Cell(y + 1, x + 1);

                    int num = Global.ClassSizeX * y + x;
                    switch (Seat[num])
                    {
                        case "Aisle":
                            break;
                        case "Seat":
                            cell.Value = "空座位";
                            break;
                        case "Platform":
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#BDD7EE");
                            cell.Value = "讲台";
                            break;
                        case "FrontDoor":
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4D6");
                            cell.Value = "前门";
                            break;
                        case "BackDoor":
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4D6");
                            cell.Value = "后门";
                            break;
                        case "Window":
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9E2F3");
                            cell.Value = "窗户";
                            break;
                        default:
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFE699");
                            cell.Value = Seat[num];
                            break;
                    }
                }
            }
            //边框
            var dataRange = SeatSheet.Range(1, 1, Global.ClassSizeY, Global.ClassSizeX);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            //保存
            Excel.SaveAs(ExportExcel.FileName);

            //退出
            this.Close();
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
