using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class TransactionTag
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Tag name is required.")]
    [StringLength(15, ErrorMessage = "Tag name cannot exceed 15 characters.")]
    public string Name { get; set; } = null!;
    
    // Optional description for additional context. To be shown in tooltip or details view.
    [StringLength(50, ErrorMessage = "Tag description cannot exceed 50 characters.")]
    public string? Description { get; set; }
    
    // Foreign key to owning User entity
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}