using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace LandscapeStudio.helpers
{
    public static class ExcelExporter
    {
        public static void Export(DataGridView grid, string sheetName)
        {
            if(grid.Rows.Count == 0) return;

            SaveFileDialog saveDialog = new SaveFileDialog();

            saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
            saveDialog.FileName = sheetName + ".xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK) return;

            using (XLWorkbook workbook = new XLWorkbook())
            {
                DataTable dt = new DataTable(sheetName);

                foreach(DataGridViewColumn column in grid.Columns)
                {
                    if (column.Visible)
                        dt.Columns.Add(column.HeaderText);
                }
                foreach(DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;

                    DataRow datarow = dt.NewRow();

                    int index = 0;

                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        if (column.Visible)
                        {
                            datarow[index] = row.Cells[column.Index].Value ?? DBNull.Value;
                            index++;
                        }
                    }
                    dt.Rows.Add(datarow);
                }
                var worksheet = workbook.Worksheets.Add(dt);

                worksheet.Columns().AdjustToContents();

                worksheet.Row(1).Style.Font.Bold = true;
                worksheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightBlue;

                worksheet.SheetView.FreezeRows(1);
                workbook.SaveAs(saveDialog.FileName);

            }
            MessageBox.Show("Отчет успешно экспортирован в Excel!", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
            
    }
}
