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
            List<string> WorkListGroup = new List<string> (0);
            string[] State = { "Aisle", "Seat", "Platform", "FrontDoor", "BackDoor", "Window" };

            ExportWorkList.FileName = "作业表.xlsx";
            ExportWorkList.Filter = "Excel 文件(*.xlsx)|*.xlsx";
            ExportWorkList.Title = "导出作业表";

            if (ExportWorkList.ShowDialog() != DialogResult.OK) return;

            XLWorkbook Excel = new XLWorkbook();

            IXLWorksheet SeatSheet = Excel.Worksheets.Add("作业表");

            for(int x = Global.ClassSizeX - 1; x >=0 ; x--)
            {
                for(int y = 0; y < Global.ClassSizeY; y++)
                {
                    if (!State.Contains(SeatData[Global.ClassSizeX * y + x]))
                    {
                        WorkListGroup.Add(SeatData[Global.ClassSizeX * y + x]);
                    }
                }
            }

            for (int i = 0; i < WorkListGroup.Count; i++)
                SeatSheet.Cell(i + 1, 1).Value = WorkListGroup[i];

            //边框
            var dataRange = SeatSheet.Range(1, 1, WorkListGroup.Count, 6);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            //保存
            Excel.SaveAs(ExportWorkList.FileName);
        }
    }
}
