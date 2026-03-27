using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("InventoryMovements", Schema = "dbo")]
public class InventoryMovement
{
    [Key]
    public int MovementId { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int? ImeiId { get; set; }

    [ForeignKey(nameof(ImeiId))]
    public virtual Imei? Imei { get; set; }

    public Enums.MovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public int? ReferenceId { get; set; }

    [MaxLength(50)]
    public string? ReferenceType { get; set; }

    public string? UserId { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Note { get; set; }
}
