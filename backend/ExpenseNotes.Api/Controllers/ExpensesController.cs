using ExpensesNotes.Domain.Common;
using ExpensesNotes.Domain.Features.ExpenseFeatures;
using ExpensesNotes.Domain.Models.ExpenseModels;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseNotes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;
    private readonly ILogger<ExpensesController> _logger;

    public ExpensesController(
        IExpenseService expenseService,
        ILogger<ExpensesController> logger)
    {
        _expenseService = expenseService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetExpensesAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation("GetExpensesAsync => Fetching expenses page {PageNumber} (size {PageSize})", pageNumber, pageSize);
        var result = await _expenseService.GetAllExpensesAsync(new ExpenseListRequestModel
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        });

        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.ErrorMessage),
            ErrorType.Conflict => Conflict(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetExpenseByIdAsync(int id)
    {
        _logger.LogInformation("GetExpenseByIdAsync => Fetching expense {Id}", id);
        var result = await _expenseService.GetExpenseByIdAsync(new ExpenseGetByIdRequestModel { Id = id });

        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.ErrorMessage),
            ErrorType.Conflict => Conflict(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }

    [HttpPost]
    public async Task<IActionResult> CreateExpenseAsync([FromBody] ExpenseCreateRequestModel requestModel)
    {
        _logger.LogInformation("CreateExpenseAsync => Creating expense");
        var result = await _expenseService.CreateExpenseAsync(requestModel);

        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.ErrorMessage),
            ErrorType.Conflict => Conflict(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportExpensesAsync(
        [FromQuery] string? category,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        _logger.LogInformation("ExportExpensesAsync => Exporting expenses to Excel");
        var result = await _expenseService.ExportExpensesAsync(new ExpenseExportRequestModel
        {
            Category = category,
            From = from,
            To = to
        });

        if (result.IsSuccess && result.Data is not null)
        {
            return File(result.Data.FileBytes, result.Data.ContentType, result.Data.FileName);
        }

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.ErrorMessage),
            ErrorType.Conflict => Conflict(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }
}
