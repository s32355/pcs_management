using System.ComponentModel.DataAnnotations;

namespace pcs_management.Entities;

public class PayloadPc
{
    [Required]
    [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(0.1, 50.0, ErrorMessage = "Weight must be between 0.1 and 50 kg")]
    public double Weight { get; set; }
    
    [Required]
    [Range(1, 60, ErrorMessage = "Warranty must be between 1 and 60 months")]
    public int Warranty { get; set; }
    
    [Required]
    [DataType(DataType.Date)]
    public DateTime CreatedAt { get; set; }
    
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
    public int Stock { get; set; }
}
