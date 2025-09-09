using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class Transaction
{
    public int Id { get; set; }
    
    // Foreign key to owning User entity
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    // Foreign key to associated TransactionTag entity
    public int TagId { get; set; }
    public TransactionTag Tag { get; set; } = null!;

    [Required(ErrorMessage = "Transaction amount is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }
    
    // Optional description for additional context. To be shown in tooltip or details view.
    [StringLength(100, ErrorMessage = "Transaction description cannot exceed 100 characters.")]
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "Transaction frequency must be set.")]
    public TransactionFrequency Frequency { get; set; }
    
    [Required(ErrorMessage = "Transaction type must be set.")]
    public TransactionType Type { get; set; }
    
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;
}