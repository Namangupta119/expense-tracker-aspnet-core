using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
