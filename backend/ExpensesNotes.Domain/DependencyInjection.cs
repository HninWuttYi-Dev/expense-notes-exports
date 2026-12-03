using ExpensesNotes.Domain.Features.ExpenseFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace ExpensesNotes.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddExpenseDomain(this IServiceCollection services)
    {
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddScoped<IExpenseService, ExpenseService>();

        return services;
    }
}
