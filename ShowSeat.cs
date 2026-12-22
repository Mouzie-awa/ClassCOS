using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json.Nodes;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ClassCOS
{
    public partial class ShowSeat : Form
    {
        float Scalefactor = (float)2.5;

        public static Color Hex(string hex) => ColorTranslator.FromHtml(hex);

        private void Read(List<string>In,string FileName)
        {
            //清除List
            if(!(In == null || In.Count == 0))
                In.Clear();

            string GetFile_S = File.ReadAllText(FileName);//读取

            JsonNode? GetFile_J = JsonNode.Parse(GetFile_S);//解析

            //提取单元格数据
            if (GetFile_J["0"]!=null)
            {
                int num = 0;
                for (int i = 0; i < Global.ClassSizeX; i++)
                {
                    for (int j = 0; j < Global.ClassSizeY; j++)
                    {
                        In.Add(GetFile_J[num.ToString()].GetValue<string>());
                        num++;
                    }
                }
            }
            else
            {
                int num = 0;
                for (int i = 0; i < Global.ClassSizeX; i++)
                {
                    for (int j = 0; j < Global.ClassSizeY; j++)
                    {
                        In.Add(GetFile_J["Seat"][num.ToString()].GetValue<string>());
                        num++;
                    }
                }
            }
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
                col_.Width = (int)((float)56 * Scalefactor);
            }
            Show.RowTemplate.Height = (int)((float)25 * Scalefactor);

            //清除选择
            Show.ClearSelection();
        }

        string FilePath = "";

        List<string> Seat = new List<string>(0);

        public ShowSeat(string Pattern)
        {
            InitializeComponent();
            FilePath = Pattern;
        }

        private void ShowSeat_Load(object sender, EventArgs e)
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
            Show.RowHeadersWidth = (int)((float)30 * Scalefactor);
            Show.RowTemplate.Height = (int)((float)25 * Scalefactor);

            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, "Temp.json");

            if (FilePath == "RealTime") {
                if (!File.Exists(path))
                {
                    Show.Visible = false;
                }
                else
                {
                    Show.Visible = true;
                    Read(Seat, path);
                    InitializeShow();
                }
                OnlyTimer.Start();
            }
            else
            {
                OnlyTimer.Stop();
                Read(Seat, FilePath);
                InitializeShow();
            }
        }

        private void Show_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void OnlyTimer_Tick(object sender, EventArgs e)
        {
            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, "Temp.json");
            if (!File.Exists(path))
            {
                Show.Visible = false;
            }
            else
            {
                Show.Visible = true;
                Read(Seat, path);
                InitializeShow();
            }
        }
    }
}
