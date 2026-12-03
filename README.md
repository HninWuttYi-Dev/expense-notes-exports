# expense-notes-export

A small full-stack Expense Notes app that upgrades the senior ClosedXML lesson from hard-coded product data to **SQLite database-backed expense data** using **ASP.NET Core Web API (.NET 10)**, **EF Core**, **ClosedXML**, and **React + TypeScript + Vite + Sketchbook UI**.

See [project-standard.md](./project-standard.md) for project conventions and architecture rules.

---

## Project Structure

- `backend/`
  - `ExpenseNotes.Api/` — Request & response layer (Controllers, `Program.cs`, OpenAPI + Scalar, CORS)
  - `ExpensesNotes.Domain/` — Business layer (`ExpenseService`, `ExcelExportService`) & Data access layer (`ExpenseRepository`)
  - `ExpensesNotes.Database/` — EF Core `AppDbContext`, `Expense` entity, SQLite setup, and startup seeding
- `frontend/` — React + TypeScript + Vite frontend styled with Sketchbook UI
- `project-standard.md` — Project standards and verification checklist

---

## How to Run the API

1. Navigate to the `backend` folder (or open `backend/ExpenseNotes.slnx` in your IDE):
   ```bash
   cd backend
   ```
2. Build the solution and run the API:
   ```bash
   dotnet build ExpenseNotes.slnx
   dotnet run --project ExpenseNotes.Api
   ```
3. On startup, the API automatically:
   - Creates `expense-notes.db` (SQLite) if it does not exist
   - Seeds 3 sample expenses if the table is empty (`Lunch / 8500 / Food`, `Bus / 500 / Transport`, `Notebook / 3000 / Stationery`)
   - Starts listening on `http://localhost:5180`
   - Serves Scalar API Reference at `http://localhost:5180/scalar/v1` (OpenAPI spec at `/openapi/v1.json`)

---

## How to Run the Frontend

1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```
2. Install dependencies (if not already installed):
   ```bash
   npm install
   ```
3. Start the Vite dev server:
   ```bash
   npm run dev
   ```
4. Open `http://localhost:5173` in your browser.
   - By default, the frontend calls `http://localhost:5180` (configurable via `VITE_API_BASE_URL` in `.env`, see `.env.example`).

---

## Example Scalar Test Flow

1. Start the API (`cd backend && dotnet run --project ExpenseNotes.Api`) and open `http://localhost:5180/scalar/v1`.
2. **GET `/api/expenses`** — Send request to see the 3 seeded expenses ordered by `spentAt` descending, then `id` descending.
3. **GET `/api/expenses/{id}`** — Try `id = 1` (returns `200 OK`) and `id = 999` (returns `404 Not Found`).
4. **POST `/api/expenses`** — Send request with a sample body:
   ```json
   {
     "title": "Coffee",
     "amount": 2500,
     "category": "Food",
     "note": "Iced latte",
     "spentAt": "2026-12-02T00:00:00Z"
   }
   ```
   Returns `200 OK` with the saved expense.
5. **GET `/api/expenses/export`** — Send request in Scalar to download `Expenses_yyyyMMdd_HHmmss.xlsx` containing all database expenses (including the newly added row) in a worksheet named `Expenses`.
   - Optional query filters are also supported: `category`, `from`, `to`.

---

## Lesson Upgrade Note

This project upgrades the senior ClosedXML sample from exporting a hard-coded in-memory list of products to reading live records from a SQLite database via EF Core, projecting them into a flat `ExpenseExportRow` model (without EF tracking or navigation properties), and generating the `.xlsx` file with `XLWorkbook`, `InsertTable(rows)` at `A1`, and `AdjustToContents()`.
