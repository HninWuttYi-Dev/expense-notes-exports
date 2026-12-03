using ExpensesNotes.Domain.Common;
using ExpensesNotes.Domain.Models.ExpenseModels;

namespace ExpensesNotes.Domain.Features.ExpenseFeatures;

public interface IExpenseService
{
    Task<Result<ExpenseListResponseModel>> GetAllExpensesAsync(ExpenseListRequestModel requestModel);
    Task<Result<ExpenseGetByIdResponseModel>> GetExpenseByIdAsync(ExpenseGetByIdRequestModel requestModel);
    Task<Result<ExpenseCreateResponseModel>> CreateExpenseAsync(ExpenseCreateRequestModel requestModel);
    Task<Result<ExpenseExportResponseModel>> ExportExpensesAsync(ExpenseExportRequestModel requestModel);
}
