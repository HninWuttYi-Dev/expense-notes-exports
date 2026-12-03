---
name: domain-result-pattern
description: Architecture and coding standard for ASP.NET Core Web APIs in this workspace: .slnx solution, thin controllers, Domain layer combining data access and business logic, one-endpoint-one-request-one-response models in a separate Models folder, Result<T> pattern for predictable business errors, Scalar API reference, and backend pagination.
---

# Domain Layer, Request/Response Models, Result Pattern & Pagination

## 1. Solution & Layering Rules
- **Separated Folders**: Keep `backend/` and `frontend/` separated at the repository root.
- **Solution File**: Use `.slnx` XML solution format in `backend/` (e.g. `<Project>.slnx`) with forward slashes `/` referencing `<Project>.Api`, `<Project>.Domain`, and `<Project>.Database`.
- **API Documentation**: Use `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` (`app.MapOpenApi()` and `app.MapScalarApiReference()` at `/scalar/v1`).
- **Controllers (`<Project>.Api`)**: Thin—only accept HTTP requests, call a Domain service, log with `ILogger<T>`, and map `Result<T>` to HTTP status codes (`200`, `400`, `404`, `409`). Never put `AppDbContext` queries or business logic in controllers.
- **Domain Layer (`<Project>.Domain/Features/<Feature>Features/`)**: Combines Data Access (`AppDbContext`) and Business Logic in service classes (e.g., `ProductService : IProductService`).
- **Models (`<Project>.Domain/Models/<Feature>Models/`)**: Separate folder following **one endpoint, one request model, one response model** per file (e.g., `ProductCreateRequestModel` / `ProductCreateResponseModel`, `ProductListRequestModel` / `ProductListResponseModel`).

---

## 2. Result Pattern (`Common/Result.cs`)
Use `Result<T>` for predictable business errors (validation, not found, duplicate/conflict, business rule failure). Reserve exceptions for unexpected system errors (DB connection loss, network failure, bugs).

```csharp
public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Conflict
}

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string ErrorMessage { get; private set; }
    public ErrorType ErrorType { get; private set; }

    private Result(bool isSuccess, T? data, string errorMessage, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
        ErrorType = errorType;
    }

    public static Result<T> Success(T data) =>
        new(true, data, string.Empty, ErrorType.None);

    public static Result<T> Failure(string errorMessage, ErrorType errorType) =>
        new(false, default, errorMessage, errorType);
}
```

---

## 3. Service Pattern (`Domain/Features/<Feature>Features/`)
Services return `Task<Result<TResponseModel>>` instead of HTTP status codes:

```csharp
public async Task<Result<ProductCreateResponseModel>> CreateProductAsync(ProductCreateRequestModel request)
{
    if (request.Price <= 0)
        return Result<ProductCreateResponseModel>.Failure("Price must be greater than 0.", ErrorType.Validation);

    var entity = new TblProduct { Name = request.Name, Price = request.Price };
    await _db.TblProducts.AddAsync(entity);
    await _db.SaveChangesAsync();

    return Result<ProductCreateResponseModel>.Success(new ProductCreateResponseModel
    {
        Id = entity.ProductId,
        Message = "Product created successfully."
    });
}
```

---

## 4. Pagination Standard
All list endpoints must implement pagination in the **backend** (Domain service + Controller query parameters):

- **Request Model**:
  ```csharp
  public class ItemListRequestModel
  {
      public int PageNumber { get; set; } = 1;
      public int PageSize { get; set; } = 10;
  }
  ```
- **Response Model**:
  ```csharp
  public class ItemListResponseModel
  {
      public List<ItemDto> Items { get; set; } = new();
      public int PageNumber { get; set; }
      public int PageSize { get; set; }
      public int TotalCount { get; set; }
      public int TotalPages { get; set; }
  }
  ```
- **Service Validation & Query**:
  - Validate `PageNumber >= 1` and `PageSize` between `1` and `100` (return `ErrorType.Validation` otherwise).
  - Compute `totalCount = await query.CountAsync()`, `totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)request.PageSize)`.
  - Apply `.OrderByDescending(...)`, `.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)`.

---

## 5. Controller Pattern
Controllers translate `Result<T>` into HTTP responses:

```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] ProductCreateRequestModel request)
{
    var result = await _productService.CreateProductAsync(request);

    if (result.IsSuccess) return Ok(result.Data);

    return result.ErrorType switch
    {
        ErrorType.NotFound => NotFound(result.ErrorMessage),
        ErrorType.Conflict => Conflict(result.ErrorMessage),
        _ => BadRequest(result.ErrorMessage)
    };
}
```
