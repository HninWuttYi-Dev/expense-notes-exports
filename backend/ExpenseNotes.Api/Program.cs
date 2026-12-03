using ExpensesNotes.Database;
using ExpensesNotes.Domain;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExpenseDatabase(
    builder.Configuration.GetConnectionString("DefaultConnection"));
builder.Services.AddExpenseDomain();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ViteDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.Services.EnsureExpenseDatabaseSeeded();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseCors("ViteDev");
app.MapControllers();

app.Run();
