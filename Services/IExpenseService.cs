using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Services
{
    public interface IExpenseService
    {
        Task<List<Expense>> GetAllAsync(int userId);
        Task AddAsync(Expense expense);
        Task DeleteAsync(int id);

        Task<List<Expense>> FilterAsync(int userId, string? category, DateTime? from, DateTime? to);

        Task<decimal> GetTotalAsync(int userId, string? category, DateTime? from, DateTime? to);

        Task<Expense?> GetIdByAsync(int id);
        Task UpdateAsync(Expense expense);

        Task<List<string>> GetCategoriesAsync();

        Task<List<MonthlyExpenseChartViewModel>> GetMonthlySummaryAsync();

        Task<List<CategoryChartViewModel>> GetCategorySummaryAsync(int userId);
    }
}
