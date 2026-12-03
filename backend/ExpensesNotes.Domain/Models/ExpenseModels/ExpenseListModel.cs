namespace ExpensesNotes.Domain.Models.ExpenseModels;

public class ExpenseListRequestModel
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ExpenseListResponseModel
{
    public List<ExpenseItem> Expenses { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public decimal TotalAmount { get; set; }
}

public class ExpenseItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
