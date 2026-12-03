namespace ExpensesNotes.Domain.Models.ExpenseModels;

public class ExpenseCreateRequestModel
{
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime SpentAt { get; set; }
}

public class ExpenseCreateResponseModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
