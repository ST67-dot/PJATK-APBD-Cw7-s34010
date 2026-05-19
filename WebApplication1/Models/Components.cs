using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("Components")]
public class Components {
    [Key,Column(TypeName = "char(10)")]
    public string Code { get; set; }= string.Empty;
    [MaxLength(300)]
    public string? Name { get; set; }= string.Empty;
    [Column(TypeName = "nvarchar(max)")]
    public string? Description { get; set; } = string.Empty;
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId { get; set; }
    
    public IEnumerable<PCComponents> PcComponents { get; set; } = [];

    public ComponentTypes ComponentTypes { get; set; } = null!;
    public ComponentManufacturers ComponentManufacturers { get; set; } = null!;
    
}