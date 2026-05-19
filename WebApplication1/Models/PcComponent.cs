using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;


[Table("PCComponents"),PrimaryKey(nameof(PCId),nameof(ComponentCode))]
public class PcComponent {
    public int PCId { get; set; }
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; } = String.Empty;
    public int Amount { get; set; }
    [ForeignKey(nameof(PCId))]
    public Pc Pc { get; set; } = null!;
    [ForeignKey(nameof(ComponentCode))]
    public Component Component { get; set; } = null!;
}