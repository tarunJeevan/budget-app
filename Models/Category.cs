using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Models;

public class Category
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(15, ErrorMessage = "Category name cannot exceed 15 characters.")]
    public string Name { get; set; } = null!;
    
    // Foreign key to owning User entity
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}