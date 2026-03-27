using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("Imeis", Schema = "dbo")]
public class Imei
{
    [Key]
    public int ImeiId { get; set; }

    [Required]
    [MaxLength(15)]
    public string ImeiNumber { get; set; } = string.Empty;

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public Enums.ImeiStatus Status { get; set; } = Enums.ImeiStatus.Available;

    public DateTime ImportedAt { get; set; } = DateTime.Now;

    public DateTime? SoldAt { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal PurchasePrice { get; set; }

    public int? ImportDetailId { get; set; }

    [ForeignKey(nameof(ImportDetailId))]
    public virtual ImportDetail? ImportDetail { get; set; }

    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
}
