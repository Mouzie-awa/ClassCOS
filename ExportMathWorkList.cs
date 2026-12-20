using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassCOS
{
    internal class ExportMathWorkList
    {
        private static SaveFileDialog ExportWorkList = new SaveFileDialog();

        public static void StartExport(List<string> SeatData)
        {
            MessageBox.Show("这个功能有点小问题，先不做了，有空再改吧", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;

            string[] State = { "Aisle", "Seat", "Platform", "FrontDoor", "BackDoor", "Window" };

            ExportWorkList.FileName = "作业表.xlsx";
            ExportWorkList.Filter = "Excel 文件(*.xlsx)|*.xlsx";
            ExportWorkList.Title = "导出作业表";

            if (ExportWorkList.ShowDialog() != DialogResult.OK) return;

            XLWorkbook Excel = new XLWorkbook();

            IXLWorksheet SeatSheet = Excel.Worksheets.Add("作业表");

            //X轴翻转
            {
                string[,] Seat = new string[Global.ClassSizeX, Global.ClassSizeY];
                string[,] SeatM = new string[Global.ClassSizeX, Global.ClassSizeY];
                for (int y = 0; y < Global.ClassSizeY; y++)
                {
                    for (int x = 0; x < Global.ClassSizeX; x++)
                    {
                        Seat[x, y] = SeatData[y * Global.ClassSizeX + x];
                    }
                }

                for (int x = Global.ClassSizeX - 1, xb = 0; x >= 0; x--, xb++)
                    for (int y = 0; y < Global.ClassSizeY; y++)
                        SeatM[xb, y] = Seat[x, y];

                for (int y = 0; y < Global.ClassSizeY; y++)
                {
                    for (int x = 0; x < Global.ClassSizeX; x++)
                    {
                        SeatData[y * Global.ClassSizeX + x] = SeatM[x, y];
                    }
                }
            }
            int num = 0;

            for(int i = 0; i < SeatData.Count; i++)
            {
                if (!State.Contains(SeatData[i]))
                {
                    var cell = SeatSheet.Cell(num + 1, 1);
                    cell.Value = SeatData[i];
                    num++;
                }
            }

            //边框
            var dataRange = SeatSheet.Range(1, 1, num, 6);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            //保存
            Excel.SaveAs(ExportWorkList.FileName);
        }
    }
}
