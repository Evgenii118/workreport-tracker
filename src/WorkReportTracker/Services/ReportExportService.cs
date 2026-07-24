using System.IO;
using System.Text;
using ClosedXML.Excel;
using WorkReportTracker.Models;

namespace WorkReportTracker.Services;

public class ReportExportService
{
    public Task ExportExcelAsync(
        string filePath,
        IReadOnlyList<ReportRow> rows,
        DateTime from,
        DateTime to,
        string projectName,
        decimal hourlyRate,
        string currency)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Отчет");

        sheet.Cell(1, 1).Value = "Отчет по выполненным работам";
        sheet.Cell(2, 1).Value = $"Период: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}";
        sheet.Cell(3, 1).Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
        sheet.Cell(4, 1).Value = $"Проект: {projectName}";

        var headers = new[]
        {
            "№",
            "Дата",
            "Проект",
            "Задача",
            "Выполненная работа",
            "Результат",
            "Время, ч"
        };

        for (var index = 0; index < headers.Length; index++)
        {
            sheet.Cell(6, index + 1).Value = headers[index];
            sheet.Cell(6, index + 1).Style.Font.Bold = true;
            sheet.Cell(6, index + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        var rowIndex = 7;
        foreach (var row in rows)
        {
            sheet.Cell(rowIndex, 1).Value = row.Number;
            sheet.Cell(rowIndex, 2).Value = row.Date.ToString("dd.MM.yyyy");
            sheet.Cell(rowIndex, 3).Value = row.ProjectName;
            sheet.Cell(rowIndex, 4).Value = row.TaskTitle;
            sheet.Cell(rowIndex, 5).Value = row.WorkDescription;
            sheet.Cell(rowIndex, 6).Value = row.Result;
            sheet.Cell(rowIndex, 7).Value = row.DurationMinutes / 60d;
            rowIndex++;
        }

        var totalHours = rows.Sum(x => x.DurationMinutes) / 60d;
        var totalBillableHours = rows.Where(x => x.IsBillable).Sum(x => x.DurationMinutes) / 60d;
        var totalAmount = hourlyRate * (decimal)totalBillableHours;

        sheet.Cell(rowIndex + 1, 1).Value = $"Итого часов: {totalHours:0.##}";
        sheet.Cell(rowIndex + 2, 1).Value = $"Итого оплачиваемых часов: {totalBillableHours:0.##}";
        sheet.Cell(rowIndex + 3, 1).Value = $"Итого к оплате: {totalAmount:0.##} {currency}";

        sheet.Columns().AdjustToContents();
        workbook.SaveAs(filePath);

        return Task.CompletedTask;
    }

    public Task ExportCsvAsync(string filePath, IReadOnlyList<ReportRow> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("№;Дата;Проект;Задача;Выполненная работа;Результат;Время, ч");

        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(
                ";",
                row.Number,
                row.Date.ToString("dd.MM.yyyy"),
                Escape(row.ProjectName),
                Escape(row.TaskTitle),
                Escape(row.WorkDescription),
                Escape(row.Result),
                (row.DurationMinutes / 60d).ToString("0.##")));
        }

        File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return Task.CompletedTask;
    }

    private static string Escape(string value)
    {
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
