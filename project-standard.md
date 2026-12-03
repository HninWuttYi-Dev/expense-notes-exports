# Project Standards — expense-notes-export

## 1. Overview
`expense-notes-export` is a full-stack Expense Notes application that upgrades a hard-coded ClosedXML export lesson to a database-backed application.
Users can list expenses, add new expenses, and export current expenses to `.xlsx` using ClosedXML.

---

## 2. Tech Stack
- **Backend**: .NET 10, ASP.NET Core Web API, Entity Framework Core (SQLite), ClosedXML, OpenAPI + Scalar
- **Frontend**: React, TypeScript, Vite, Sketchbook UI
- **Database**: SQLite (`Data Source=expense-notes.db`)

---

## 3. Repository Structure
```text
expense-notes-exports/
├── project-standard.md
├── README.md
├── backend/
│   ├── ExpenseNotes.slnx
│   ├── ExpenseNotes.Api/
│   │   ├── Controllers/
│   │   │   └── ExpensesController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── ExpensesNotes.Domain/
│   │   ├── Common/
│   │   │   └── Result.cs
│   │   ├── Features/
│   │   │   └── ExpenseFeatures/
│   │   │       ├── ExcelExportService.cs
│   │   │       ├── ExpenseService.cs
│   │   │       ├── IExcelExportService.cs
│   │   │       └── IExpenseService.cs
│   │   ├── Models/
│   │   │   └── ExpenseModels/
│   │   │       ├── ExpenseCreateModel.cs
│   │   │       ├── ExpenseExportModel.cs
│   │   │       ├── ExpenseGetByIdModel.cs
│   │   │       └── ExpenseListModel.cs
│   │   └── DependencyInjection.cs
│   └── ExpensesNotes.Database/
│       ├── Data/
│       │   └── AppDbContext.cs
│       ├── Models/
│       │   └── Expense.cs
│       └── DependencyInjection.cs
└── frontend/
    ├── src/
    ├── package.json
    └── ...
```

---

## 4. Coding & Architecture Standards

### 4.1 Layering Rules (`domain-result-pattern`)
- **Controllers (`ExpenseNotes.Api`)**: Thin—only accept HTTP requests, call a Domain service, and map `Result<T>` to HTTP status codes (`200`, `400`, `404`, `409`). Never put `AppDbContext` queries or business logic in controllers.
  ```csharp
  if (result.IsSuccess) return Ok(result.Data);

  return result.ErrorType switch
  {
      ErrorType.NotFound => NotFound(result.ErrorMessage),
      ErrorType.Conflict => Conflict(result.ErrorMessage),
      _ => BadRequest(result.ErrorMessage)
  };
  ```
- **Domain Layer (`ExpensesNotes.Domain/Features/<Feature>Features/`)**: Combines Data Access (`AppDbContext`) and Business Logic in service classes (e.g., `ExpenseService : IExpenseService`). Services return `Task<Result<TResponseModel>>`.
- **Models (`ExpensesNotes.Domain/Models/<Feature>Models/`)**: Separate folder following **one endpoint, one request model, one response model** (e.g., `ExpenseCreateRequestModel` / `ExpenseCreateResponseModel`, `ExpenseListRequestModel` / `ExpenseListResponseModel`).
- **Result Pattern (`ExpensesNotes.Domain/Common/Result.cs`)**: Use `Result<T>` + `ErrorType` (`None`, `Validation`, `NotFound`, `Conflict`) for predictable business errors (`Result<T>.Success(data)` / `Result<T>.Failure(errorMessage, errorType)`). Reserve exceptions for unexpected system errors.

### 4.2 Domain & Validation Rules
- **Explicit Models**: Never expose EF entities directly from API endpoints or pass EF entities directly into ClosedXML `InsertTable`.
  - Excel Export uses flat `ExpenseExportRow` (`Id`, `Title`, `Amount`, `Category`, `Note`, `SpentAt`, `CreatedAt`).
- **Database**:
  - Code-first EF Core with SQLite.
  - Ensure database is created (`EnsureCreated()`) and seeded with 3 sample rows (`Lunch / 8500 / Food`, `Bus / 500 / Transport`, `Notebook / 3000 / Stationery`) on startup if empty.
- **Timestamps**: Store `CreatedAt` in UTC (`DateTime.UtcNow`).
- **Validation** (enforced in `ExpenseService` returning `ErrorType.Validation`):
  - `Title`: required, max length 200.
  - `Amount`: required, `> 0`.
  - `Category`: required, max length 50.
  - `Note`: optional, max length 500.
  - `SpentAt`: required.
- **Ordering & Pagination**:
  - `GET /api/expenses` orders by `SpentAt` descending, then `Id` descending.
  - List endpoints support backend pagination (`PageNumber` default `1`, `PageSize` default `10`, validated `1..100`) and return `PageNumber`, `PageSize`, `TotalCount`, `TotalPages`, and the paged items.
- **Excel Export (ClosedXML)**:
  - Create `XLWorkbook`
  - Add worksheet named `"Expenses"`
  - `InsertTable(rows)` starting at `A1`
  - `AdjustToContents()`
  - Save to `MemoryStream` and return `byte[]`
  - Response MIME type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`
  - File name: `Expenses_yyyyMMdd_HHmmss.xlsx`
- **CORS**: Allow the Vite dev server origin (`http://localhost:5173`) for local frontend development.

---

## 5. Frontend Standards
- Single-page React + TypeScript app powered by Vite in `frontend/`.
- Use Sketchbook UI components and styles for a clean, notebook-like aesthetic.
- Handle API loading, error messages, and Excel file download cleanly.
- Configure API base URL via environment variable (`VITE_API_BASE_URL`) with a sensible local default.

---

## 6. Verification Checklist
- `dotnet build` succeeds with 0 errors across `ExpensesNotes.Database`, `ExpensesNotes.Domain`, and `ExpenseNotes.Api`.
- Scalar API Reference loads (`/scalar/v1`) and all endpoints (`/api/expenses`, `/api/expenses/{id}`, `/api/expenses/export`) work.
- SQLite file `expense-notes.db` is created and seeded on startup.
- Exported `.xlsx` contains database rows (including newly added expenses).
- Frontend builds (`npm run build`) and integrates with the backend API.
