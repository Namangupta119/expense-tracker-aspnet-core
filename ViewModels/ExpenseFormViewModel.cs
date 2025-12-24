using ExpenseTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.ViewModels
{
    public class ExpenseFormViewModel
    {
        public Expense Expense { get; set; } = new();
        public List<string> Categories { get; set; } = new();

        public string? NewCategory { get; set; }

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    if(string.IsNullOrWhiteSpace(Expense.Category) && string.IsNullOrWhiteSpace(NewCategory))
        //    {
        //        yield return new ValidationResult(
        //            "Please select a category or add a new one", new[] { "Expense.Category", "NewCategory" });
        //    }
        //}
    }
}
