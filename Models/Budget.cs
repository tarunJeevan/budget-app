using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class Budget
{
    public int Id { get; set; }
    
    // Foreign key to owning User entity
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    [Required(ErrorMessage = "Budget name is required.")]
    [StringLength(30, ErrorMessage = "Budget name cannot exceed 30 characters.")]
    public string Name { get; set; } = null!;
    
    // Optional budget cap; income and expense total cannot exceed this amount if set
    [Range(0.01, double.MaxValue, ErrorMessage = "Budget cap must be greater than zero if set.")]
    public decimal? BudgetCap { get; set; }
    
    // Current amount spent in this budget period
    [Range(0, double.MaxValue)]
    public decimal CurrentAmount { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    
    [Required(ErrorMessage = "End date is required.")]
    public DateTime EndDate { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<BudgetCategory> BudgetCategories { get; set; } = new List<BudgetCategory>();
}