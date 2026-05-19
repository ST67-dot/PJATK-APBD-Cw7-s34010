using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.DTOs;

public class CreatePCsRequestDto {
    [MaxLength(50)]
    public string? Name { get; set; } = string.Empty;
    [Required,Column(TypeName = "float(5)")]
    public float Weight { get; set; }
    [Required]
    public int Warranty { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public int Stock { get; set; }
}