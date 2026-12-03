using ClosedXML.Excel;
using ExpensesNotes.Domain.Models.ExpenseModels;

namespace ExpensesNotes.Domain.Features.ExpenseFeatures;

public class ExcelExportService : IExcelExportService
{
    public Task<byte[]> ExportExpensesToExcelAsync(IEnumerable<ExpenseExportRow> rows)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Expenses");

        worksheet.Cell(1, 1).InsertTable(rows);
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Task.FromResult(stream.ToArray());
    }
}
