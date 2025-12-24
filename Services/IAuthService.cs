using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string username, string email, string password);
        Task<User?> ValidateUserAsync(string email, string password);
    }
}
