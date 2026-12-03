using ExpensesNotes.Database.Data;
using ExpensesNotes.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExpensesNotes.Database;

public static class DependencyInjection
{
    public static IServiceCollection AddExpenseDatabase(
        this IServiceCollection services,
        string? connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString ?? "Data Source=expense-notes.db"));

        return services;
    }

    public static void EnsureExpenseDatabaseSeeded(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();

        if (db.Expenses.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;
        db.Expenses.AddRange(
            new Expense
            {
                Title = "Lunch",
                Amount = 8500m,
                Category = "Food",
                Note = "Team lunch",
                SpentAt = now.Date.AddDays(-2),
                CreatedAt = now
            },
            new Expense
            {
                Title = "Bus",
                Amount = 500m,
                Category = "Transport",
                Note = "Morning commute",
                SpentAt = now.Date.AddDays(-1),
                CreatedAt = now
            },
            new Expense
            {
                Title = "Notebook",
                Amount = 3000m,
                Category = "Stationery",
                Note = "A5 grid notebook",
                SpentAt = now.Date,
                CreatedAt = now
            }
        );

        db.SaveChanges();
    }
}
