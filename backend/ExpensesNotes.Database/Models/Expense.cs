namespace ExpensesNotes.Database.Models;

public class Expense
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
