using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels
{
    public class ExpenseFilterViewModel
    {
        public string? Category { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public List<Expense> Expenses { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }
}
