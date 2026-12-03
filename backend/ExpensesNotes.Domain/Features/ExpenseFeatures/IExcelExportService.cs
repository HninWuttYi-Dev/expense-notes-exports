using ExpensesNotes.Domain.Models.ExpenseModels;

namespace ExpensesNotes.Domain.Features.ExpenseFeatures;

public interface IExcelExportService
{
    Task<byte[]> ExportExpensesToExcelAsync(IEnumerable<ExpenseExportRow> rows);
}
