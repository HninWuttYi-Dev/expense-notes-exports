using ExpensesNotes.Database.Data;
using ExpensesNotes.Database.Models;
using ExpensesNotes.Domain.Common;
using ExpensesNotes.Domain.Models.ExpenseModels;
using Microsoft.EntityFrameworkCore;

namespace ExpensesNotes.Domain.Features.ExpenseFeatures;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext _db;
    private readonly IExcelExportService _excelExportService;

    public ExpenseService(AppDbContext db, IExcelExportService excelExportService)
    {
        _db = db;
        _excelExportService = excelExportService;
    }

    public async Task<Result<ExpenseListResponseModel>> GetAllExpensesAsync(ExpenseListRequestModel requestModel)
    {
        if (requestModel.PageNumber < 1)
            return Result<ExpenseListResponseModel>.Failure("PageNumber must be at least 1.", ErrorType.Validation);

        if (requestModel.PageSize < 1 || requestModel.PageSize > 100)
            return Result<ExpenseListResponseModel>.Failure("PageSize must be between 1 and 100.", ErrorType.Validation);

        var query = _db.Expenses.AsNoTracking();
        var totalCount = await query.CountAsync();
        var totalAmount = totalCount == 0
            ? 0m
            : await query.SumAsync(e => e.Amount);
        var totalPages = totalCount == 0
            ? 1
            : (int)Math.Ceiling(totalCount / (double)requestModel.PageSize);

        var expenses = await query
            .OrderByDescending(e => e.SpentAt)
            .ThenByDescending(e => e.Id)
            .Skip((requestModel.PageNumber - 1) * requestModel.PageSize)
            .Take(requestModel.PageSize)
            .Select(e => new ExpenseItem
            {
                Id = e.Id,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                Note = e.Note,
                SpentAt = e.SpentAt,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();

        return Result<ExpenseListResponseModel>.Success(new ExpenseListResponseModel
        {
            Expenses = expenses,
            PageNumber = requestModel.PageNumber,
            PageSize = requestModel.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            TotalAmount = totalAmount
        });
    }

    public async Task<Result<ExpenseGetByIdResponseModel>> GetExpenseByIdAsync(ExpenseGetByIdRequestModel requestModel)
    {
        var item = await _db.Expenses
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == requestModel.Id);

        if (item is null)
            return Result<ExpenseGetByIdResponseModel>.Failure($"Expense {requestModel.Id} not found.", ErrorType.NotFound);

        return Result<ExpenseGetByIdResponseModel>.Success(new ExpenseGetByIdResponseModel
        {
            Id = item.Id,
            Title = item.Title,
            Amount = item.Amount,
            Category = item.Category,
            Note = item.Note,
            SpentAt = item.SpentAt,
            CreatedAt = item.CreatedAt
        });
    }

    public async Task<Result<ExpenseCreateResponseModel>> CreateExpenseAsync(ExpenseCreateRequestModel requestModel)
    {
        if (string.IsNullOrWhiteSpace(requestModel.Title))
            return Result<ExpenseCreateResponseModel>.Failure("Title is required.", ErrorType.Validation);

        if (requestModel.Title.Trim().Length > 200)
            return Result<ExpenseCreateResponseModel>.Failure("Title must not exceed 200 characters.", ErrorType.Validation);

        if (requestModel.Amount <= 0)
            return Result<ExpenseCreateResponseModel>.Failure("Amount must be greater than 0.", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(requestModel.Category))
            return Result<ExpenseCreateResponseModel>.Failure("Category is required.", ErrorType.Validation);

        if (requestModel.Category.Trim().Length > 50)
            return Result<ExpenseCreateResponseModel>.Failure("Category must not exceed 50 characters.", ErrorType.Validation);

        if (!string.IsNullOrWhiteSpace(requestModel.Note) && requestModel.Note.Trim().Length > 500)
            return Result<ExpenseCreateResponseModel>.Failure("Note must not exceed 500 characters.", ErrorType.Validation);

        if (requestModel.SpentAt == default)
            return Result<ExpenseCreateResponseModel>.Failure("SpentAt is required.", ErrorType.Validation);

        var expense = new Expense
        {
            Title = requestModel.Title.Trim(),
            Amount = requestModel.Amount,
            Category = requestModel.Category.Trim(),
            Note = string.IsNullOrWhiteSpace(requestModel.Note) ? null : requestModel.Note.Trim(),
            SpentAt = requestModel.SpentAt,
            CreatedAt = DateTime.UtcNow
        };

        await _db.Expenses.AddAsync(expense);
        await _db.SaveChangesAsync();

        return Result<ExpenseCreateResponseModel>.Success(new ExpenseCreateResponseModel
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            Category = expense.Category,
            Note = expense.Note,
            SpentAt = expense.SpentAt,
            CreatedAt = expense.CreatedAt
        });
    }

    public async Task<Result<ExpenseExportResponseModel>> ExportExpensesAsync(ExpenseExportRequestModel requestModel)
    {
        var query = _db.Expenses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(requestModel.Category))
        {
            var trimmedCategory = requestModel.Category.Trim();
            query = query.Where(e => e.Category == trimmedCategory);
        }

        if (requestModel.From.HasValue)
        {
            query = query.Where(e => e.SpentAt >= requestModel.From.Value);
        }

        if (requestModel.To.HasValue)
        {
            query = query.Where(e => e.SpentAt <= requestModel.To.Value);
        }

        var rows = await query
            .OrderByDescending(e => e.SpentAt)
            .ThenByDescending(e => e.Id)
            .Select(e => new ExpenseExportRow
            {
                Id = e.Id,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                Note = e.Note,
                SpentAt = e.SpentAt,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();

        var fileBytes = await _excelExportService.ExportExpensesToExcelAsync(rows);
        var fileName = $"Expenses_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        return Result<ExpenseExportResponseModel>.Success(new ExpenseExportResponseModel
        {
            FileBytes = fileBytes,
            FileName = fileName
        });
    }
}
