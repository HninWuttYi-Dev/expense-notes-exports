import { useEffect, useState } from "react";
import {
  Badge,
  Button,
  Card,
  Divider,
  Input,
  Select,
  SketchProvider,
  Spinner,
  Textarea,
} from "sketchbook-ui";
import {
  createExpense,
  fetchExpenses,
  getExportUrl,
} from "./api/expensesApi";
import type { Expense } from "./types/expense";

const CATEGORY_OPTIONS = [
  { value: "Food", label: "Food" },
  { value: "Transport", label: "Transport" },
  { value: "Stationery", label: "Stationery" },
  { value: "Other", label: "Other" },
];

const PAGE_SIZE = 5;

function getTodayDateString(): string {
  return new Date().toISOString().slice(0, 10);
}

function formatDate(isoString: string): string {
  const date = new Date(isoString);
  if (Number.isNaN(date.getTime())) {
    return isoString;
  }
  const day = String(date.getDate()).padStart(2, "0");
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const year = date.getFullYear();
  return `${day}/${month}/${year}`;
}

function formatAmount(amount: number): string {
  return amount.toLocaleString(undefined, {
    minimumFractionDigits: 0,
    maximumFractionDigits: 2,
  });
}

function getCategoryBadgeVariant(
  category: string
): "default" | "success" | "warning" | "info" {
  switch (category) {
    case "Food":
      return "warning";
    case "Transport":
      return "info";
    case "Stationery":
      return "success";
    default:
      return "default";
  }
}

export default function App() {
  const [expenses, setExpenses] = useState<Expense[]>([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const [title, setTitle] = useState("");
  const [amount, setAmount] = useState("");
  const [category, setCategory] = useState("");
  const [note, setNote] = useState("");
  const [spentAt, setSpentAt] = useState(getTodayDateString());
  const [selectResetKey, setSelectResetKey] = useState(0);

  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);

  async function loadExpenses(targetPage = pageNumber) {
    setLoading(true);
    setLoadError(null);
    try {
      const result = await fetchExpenses(targetPage, PAGE_SIZE);
      setExpenses(result.expenses);
      setPageNumber(result.pageNumber);
      setTotalPages(result.totalPages);
      setTotalCount(result.totalCount);
      setTotalAmount(result.totalAmount);
    } catch (err) {
      setLoadError(
        err instanceof Error ? err.message : "Could not load expenses."
      );
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    void loadExpenses(1);
  }, []);

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setFormError(null);

    const trimmedTitle = title.trim();
    const numericAmount = Number(amount);

    if (!trimmedTitle) {
      setFormError("Title is required.");
      return;
    }
    if (!Number.isFinite(numericAmount) || numericAmount <= 0) {
      setFormError("Amount must be greater than 0.");
      return;
    }
    if (!category.trim()) {
      setFormError("Category is required.");
      return;
    }
    if (!spentAt) {
      setFormError("Spent date is required.");
      return;
    }

    setSubmitting(true);
    try {
      await createExpense({
        title: trimmedTitle,
        amount: numericAmount,
        category,
        note: note.trim() || undefined,
        spentAt,
      });

      setTitle("");
      setAmount("");
      setCategory("");
      setNote("");
      setSpentAt(getTodayDateString());
      setSelectResetKey((k) => k + 1);

      await loadExpenses(1);
    } catch (err) {
      setFormError(
        err instanceof Error ? err.message : "Failed to add expense."
      );
    } finally {
      setSubmitting(false);
    }
  }

  function handleExport() {
    window.location.href = getExportUrl();
  }

  function handlePageChange(nextPage: number) {
    if (nextPage < 1 || nextPage > totalPages || nextPage === pageNumber) {
      return;
    }
    void loadExpenses(nextPage);
  }

  return (
    <SketchProvider>
            
      <div className="page-shell">
                
        <header className="page-header">
                    
          <div>
                        <h1 className="page-title">Expense Notes</h1>
                        
            <p className="page-subtitle">
                            Track daily expenses in SQLite and export to Excel
              with ClosedXML.             
            </p>
                      
          </div>
                    
          <Button
            type="button"
            onClick={handleExport}
            colors={{ bg: "#fef08a", stroke: "#1c1917", text: "#1c1917" }}
          >
                        Export Excel           
          </Button>
                  
        </header>
                
        <div className="layout-grid">
                    
          <Card variant="paper" style={{ padding: "1rem" }}>
                        <h2 className="section-heading">Add Expense</h2>
                        
            <form className="form-stack" onSubmit={handleSubmit} noValidate>
                            
              {formError && <div className="error-banner">{formError}</div>}
                            
              <Input
                size="sm"
                label="Title *"
                placeholder="e.g. Coffee, Bus ticket"
                value={title}
                maxLength={200}
                onChange={(e) => setTitle(e.target.value)}
                required
              />
                            
              <div>
                                
                <Input
                  size="sm"
                  label="Amount *"
                  type="number"
                  step="0.01"
                  min="0.01"
                  placeholder="e.g. 2500"
                  value={amount}
                  onChange={(e) => setAmount(e.target.value)}
                  required
                />
                                
                <div>
                                    
                  <span className="field-label">Category *</span>
                                    
                  <Select
                    key={selectResetKey}
                    size="sm"
                    options={CATEGORY_OPTIONS}
                    placeholder="Select category"
                    onChange={(val) => setCategory(val)}
                  />
                                  
                </div>
                              
              </div>
                            
              <Input
                size="sm"
                label="Spent At *"
                type="date"
                value={spentAt}
                onChange={(e) => setSpentAt(e.target.value)}
                required
              />
                            
              <Textarea
                size="sm"
                label="Note (optional)"
                placeholder="Any extra details..."
                rows={2}
                maxLength={500}
                showLines
                value={note}
                onChange={(e) => setNote(e.target.value)}
              />
                           
              <div
                style={{
                  display: "flex",
                  justifyContent: "center",
                  marginTop: "0.5rem",
                }}
              >
                <Button
                  size="sm"
                  type="submit"
                  disabled={submitting}
                  colors={{ bg: "#bbf7d0", stroke: "#1c1917", text: "#1c1917" }}
                >
                  {submitting ? "Saving..." : "Add Expense"}
                </Button>
              </div>
                          
            </form>
                      
          </Card>
                    
          <Card variant="notebook" style={{ padding: "1.1rem" }}>
                        
            <div className="list-header">
                            
              <h2 className="section-heading" style={{ margin: 0 }}>
                                Expenses               
              </h2>
                            
              <div style={{ display: "flex", gap: "0.5rem", flexWrap: "wrap" }}>
                                <Badge variant="info">{totalCount} items</Badge>
                                
                <Badge variant="default">
                                    Total: {formatAmount(totalAmount)}
                                  
                </Badge>
                              
              </div>
                          
            </div>
                        
            <Divider />
                        
            {loading ? (
              <div className="center-state">
                                
                <Spinner />
                                <span>Loading expenses...</span>
                              
              </div>
            ) : loadError ? (
              <div className="error-banner" style={{ marginTop: "1rem" }}>
                                {loadError}                 
                <button
                  type="button"
                  onClick={() => void loadExpenses(pageNumber)}
                  style={{
                    marginLeft: "0.5rem",
                    textDecoration: "underline",
                    background: "none",
                    border: "none",
                    cursor: "pointer",
                    color: "inherit",
                    fontWeight: 600,
                  }}
                >
                                    Retry                 
                </button>
                              
              </div>
            ) : expenses.length === 0 ? (
              <div className="center-state">
                                No expenses recorded yet. Add your first expense
                on the left!               
              </div>
            ) : (
              <>
                                
                <div className="table-wrap" style={{ marginTop: "0.5rem" }}>
                                    
                  <table className="expense-table">
                                        
                    <thead>
                                            
                      <tr>
                                                <th>Date</th>
                                                <th>Title</th>
                                                <th>Category</th>
                                                <th>Amount</th>
                                                <th>Note</th>
                                              
                      </tr>
                                          
                    </thead>
                                        
                    <tbody>
                                            
                      {expenses.map((expense) => (
                        <tr key={expense.id}>
                                                    
                          <td className="date-cell">
                                                        
                            {formatDate(expense.spentAt)}
                                                      
                          </td>
                                                    <td>{expense.title}</td>
                                                    
                          <td>
                                                        
                            <Badge
                              size="sm"
                              variant={getCategoryBadgeVariant(
                                expense.category,
                              )}
                            >
                                                            {expense.category}
                                                          
                            </Badge>
                                                      
                          </td>
                                                    
                          <td className="amount-cell">
                                                        
                            {formatAmount(expense.amount)}
                                                      
                          </td>
                                                    
                          <td className="note-cell">{expense.note || "—"}</td>
                                                  
                        </tr>
                      ))}
                                          
                    </tbody>
                                      
                  </table>
                                  
                </div>
                                
                <div className="pagination-bar">
                                    
                  <Button
                    type="button"
                    size="sm"
                    disabled={pageNumber <= 1}
                    onClick={() => handlePageChange(pageNumber - 1)}
                  >
                                        Previous                   
                  </Button>
                                    
                  <span className="pagination-info">
                                        Page {pageNumber} of {totalPages}
                                      
                  </span>
                                    
                  <Button
                    type="button"
                    size="sm"
                    disabled={pageNumber >= totalPages}
                    onClick={() => handlePageChange(pageNumber + 1)}
                  >
                                        Next                   
                  </Button>
                                  
                </div>
                              
              </>
            )}
                      
          </Card>
                  
        </div>
              
      </div>
          
    </SketchProvider>
  );
}