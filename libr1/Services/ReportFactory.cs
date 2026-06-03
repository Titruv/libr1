using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;

namespace libr1.Services
{
    public interface IReport
    {
        string FileExtension { get; }
        string Description { get; }
        void Generate(DataTable data, string filePath);
    }

    public class PdfReport : IReport
    {
        public string FileExtension => ".pdf";
        public string Description => "PDF документ";

        public void Generate(DataTable data, string filePath)
        {
            using (var document = new Document(PageSize.A4.Rotate()))
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                document.Add(new Paragraph("Библиотечный отчет", titleFont));
                document.Add(new Paragraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                document.Add(new Paragraph(" "));

                var table = new PdfPTable(data.Columns.Count);
                table.WidthPercentage = 100f;

                
                foreach (DataColumn col in data.Columns)
                {
                    var cell = new PdfPCell(new Phrase(col.ColumnName, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)));
                    cell.BackgroundColor = BaseColor.LightGray;
                    table.AddCell(cell);
                }

                
                foreach (DataRow row in data.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        table.AddCell(new PdfPCell(new Phrase(item?.ToString() ?? "")));
                    }
                }

                document.Add(table);
                document.Close();
            }
        }
    }

    public class ExcelReport : IReport
    {
        public string FileExtension => ".xlsx";
        public string Description => "Excel таблица";

        public void Generate(DataTable data, string filePath)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Отчет");

                for (int i = 0; i < data.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = data.Columns[i].ColumnName;
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                for (int i = 0; i < data.Rows.Count; i++)
                {
                    for (int j = 0; j < data.Columns.Count; j++)
                    {
                        var cellValue = data.Rows[i][j]?.ToString();
                        worksheet.Cells[i + 2, j + 1].Value = cellValue;
                    }
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                package.SaveAs(new FileInfo(filePath));
            }
        }
    }

    public class CsvReport : IReport
    {
        public string FileExtension => ".csv";
        public string Description => "CSV файл";

        public void Generate(DataTable data, string filePath)
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                var headers = string.Join(",", data.Columns.Cast<DataColumn>().Select(c => "\"" + c.ColumnName + "\""));
                writer.WriteLine(headers);

                foreach (DataRow row in data.Rows)
                {
                    var values = string.Join(",", row.ItemArray.Select(item => "\"" + (item?.ToString().Replace("\"", "\"\"") ?? "") + "\""));
                    writer.WriteLine(values);
                }
            }
        }
    }

    public static class ReportFactory
    {
        public static IReport CreateReport(string type)
        {
            string lowerType = type.ToLower();
            if (lowerType == "pdf")
                return new PdfReport();
            else if (lowerType == "excel")
                return new ExcelReport();
            else if (lowerType == "csv")
                return new CsvReport();
            else
                throw new ArgumentException($"Unknown report type: {type}");
        }

        public static List<string> GetAvailableFormats()
        {
            return new List<string> { "PDF", "Excel", "CSV" };
        }
    }
}