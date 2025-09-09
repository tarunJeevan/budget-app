using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Username is required."), MaxLength(50)]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid Email Address.")]
    public string Email { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // TODO: Add password hash
    
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();
}