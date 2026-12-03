export interface Expense {
  id: number;
  title: string;
  amount: number;
  category: string;
  note: string | null;
  spentAt: string;
  createdAt: string;
}

export interface CreateExpensePayload {
  title: string;
  amount: number;
  category: string;
  note?: string;
  spentAt: string;
}
