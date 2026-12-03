import type { CreateExpensePayload, Expense } from "../types/expense";

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, "") ||
  "http://localhost:5180";

export interface PagedExpensesResult {
  expenses: Expense[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  totalAmount: number;
}

async function extractErrorMessage(response: Response, fallback: string): Promise<string> {
  const text = await response.text().catch(() => "");
  if (!text) return fallback;

  try {
    const parsed = JSON.parse(text) as {
      title?: string;
      errors?: Record<string, string[]>;
    };
    if (typeof parsed === "string") return parsed;
    if (parsed?.errors) {
      const firstError = Object.values(parsed.errors).flat()[0];
      if (typeof firstError === "string") return firstError;
    }
    if (typeof parsed?.title === "string") return parsed.title;
  } catch {
    return text;
  }

  return fallback;
}

export async function fetchExpenses(
  pageNumber = 1,
  pageSize = 5
): Promise<PagedExpensesResult> {
  const params = new URLSearchParams({
    pageNumber: String(pageNumber),
    pageSize: String(pageSize),
  });

  const response = await fetch(`${API_BASE_URL}/api/expenses?${params.toString()}`);
  if (!response.ok) {
    throw new Error(await extractErrorMessage(response, `Failed to load expenses (${response.status})`));
  }

  const data = (await response.json()) as Partial<PagedExpensesResult>;
  return {
    expenses: data.expenses ?? [],
    pageNumber: data.pageNumber ?? pageNumber,
    pageSize: data.pageSize ?? pageSize,
    totalCount: data.totalCount ?? 0,
    totalPages: data.totalPages ?? 1,
    totalAmount: data.totalAmount ?? 0,
  };
}

export async function createExpense(
  payload: CreateExpensePayload
): Promise<number> {
  const response = await fetch(`${API_BASE_URL}/api/expenses`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    throw new Error(await extractErrorMessage(response, `Failed to save expense (${response.status})`));
  }

  const data = (await response.json().catch(() => null)) as { id?: number } | null;
  return data?.id ?? 0;
}

export function getExportUrl(): string {
  return `${API_BASE_URL}/api/expenses/export`;
}
