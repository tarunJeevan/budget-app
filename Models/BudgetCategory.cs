using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class BudgetCategory
{
    public int Id { get; set; }
    
    // Foreign key to owning Budget entity
    public int BudgetId { get; set; }
    public Budget Budget { get; set; } = null!;
    
    // Foreign key to associated Category entity
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    [Required(ErrorMessage = "Allocated amount must be set.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Allocated amount must be greater than zero.")]
    public decimal AllocatedAmount { get; set; }
    
    [Required(ErrorMessage = "Allocation type must be set.")]
    public AllocationType AllocationType { get; set; }
}