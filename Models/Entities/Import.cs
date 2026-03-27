using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("Imports", Schema = "dbo")]
public class Import
{
    [Key]
    public int ImportId { get; set; }

    public int SupplierId { get; set; }

    [ForeignKey(nameof(SupplierId))]
    public virtual Supplier Supplier { get; set; } = null!;

    [MaxLength(50)]
    public string? InvoiceNumber { get; set; }

    public DateTime ImportDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(19,4)")]
    public decimal TotalAmount { get; set; }

    public Enums.ImportStatus Status { get; set; } = Enums.ImportStatus.Draft;

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ImportDetail> Details { get; set; } = new List<ImportDetail>();
}
