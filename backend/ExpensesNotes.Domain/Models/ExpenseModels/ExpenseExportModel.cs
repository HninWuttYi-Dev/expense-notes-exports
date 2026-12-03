namespace ExpensesNotes.Domain.Models.ExpenseModels;

public class ExpenseExportRequestModel
{
    public string? Category { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

public class ExpenseExportResponseModel
{
    public byte[] FileBytes { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}

public class ExpenseExportRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
