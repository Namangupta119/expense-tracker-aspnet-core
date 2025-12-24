using ExpenseTracker.Data;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly AppDbContext _db;

        public ExpenseService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Expense>> GetAllAsync(int userId)
        {
            return await _db.Expenses.Where(e=>e.UserId == userId).OrderByDescending(e => e.Date).ToListAsync();
        }

        public async Task AddAsync(Expense expense)
        {
            _db.Expenses.Add(expense);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _db.Expenses.FindAsync(id);
            if (expense == null)
                return;

            _db.Expenses.Remove(expense);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Expense>> FilterAsync(int userId, string? category, DateTime? from, DateTime? to)
        {
            var query = _db.Expenses.Where(e => e.UserId == userId);

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(e => e.Category == category);

            if (from.HasValue)
                query = query.Where(e => e.Date >= from.Value);

            if (to.HasValue)
                query = query.Where(e => e.Date <= to.Value);

            return await query.OrderByDescending(e => e.Date).ToListAsync();
        }

        public async Task<decimal> GetTotalAsync(int userId,string? category, DateTime? from, DateTime? to)
        {
            var data = await FilterAsync(userId, category, from, to);

            return data.Sum(e => e.Amount);
        }

        public async Task<Expense?> GetIdByAsync(int id)
        {
            return await _db.Expenses.FindAsync(id);
        }

        public async Task UpdateAsync(Expense expense)
        {
            var existing = await _db.Expenses.FindAsync(expense.Id);
            if (existing == null)
                return;

            existing.Title = expense.Title;
            existing.Amount = expense.Amount;
            existing.Date = expense.Date;
            existing.Category = expense.Category;

            await _db.SaveChangesAsync();
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _db.Expenses.Select(e => e.Category).Distinct().OrderBy(c => c).ToListAsync();
        }

        public Task<List<MonthlyExpenseChartViewModel>> GetMonthlySummaryAsync()
        {
            var result = _db.Expenses.AsEnumerable().GroupBy(e => new { e.Date.Year, e.Date.Month }).Select(g => new MonthlyExpenseChartViewModel
            {
                Month = $"{g.Key.Month}/{g.Key.Year}",
                Total = g.Sum(x => x.Amount)
            }).OrderBy(x => x.Month).ToList();

            return Task.FromResult(result);
        }

        public async Task<List<CategoryChartViewModel>> GetCategorySummaryAsync(int userId)
        {
            return _db.Expenses.Where(e => e.UserId == userId).AsEnumerable().GroupBy(e => e.Category).Select(g => new CategoryChartViewModel
            {
                Category = g.Key,
                Total = g.Sum(x=> x.Amount)
            }).ToList();
        }
    }
}
