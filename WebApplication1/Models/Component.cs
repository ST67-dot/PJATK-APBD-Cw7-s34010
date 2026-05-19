using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("Components")]
public class Component {
    [Key,Column(TypeName = "char(10)")]
    public string Code { get; set; }= string.Empty;
    [MaxLength(300)]
    public string? Name { get; set; }= string.Empty;
    [Column(TypeName = "nvarchar(max)")]
    public string? Description { get; set; } = string.Empty;
    public int ComponentManufacturerId { get; set; }
    public int ComponentTypeId { get; set; }
    
    public IEnumerable<PcComponent> PcComponents { get; set; } = [];

    public ComponentType ComponentType { get; set; } = null!;
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    
}