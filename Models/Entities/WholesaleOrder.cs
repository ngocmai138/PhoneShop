using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("WholesaleOrders", Schema = "dbo")]
public class WholesaleOrder
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string OrderNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? CustomerName { get; set; }

    [MaxLength(200)]
    public string? CustomerAddress { get; set; }

    [MaxLength(20)]
    public string? CustomerPhone { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Total { get; set; }

    public Enums.WholesaleOrderStatus Status { get; set; } = Enums.WholesaleOrderStatus.Pending;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<WholesaleOrderItem> Items { get; set; } = new List<WholesaleOrderItem>();
}

[Table("WholesaleOrderItems", Schema = "dbo")]
public class WholesaleOrderItem
{
    [Key]
    public int ItemId { get; set; }

    public int OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public virtual WholesaleOrder Order { get; set; } = null!;

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

[Table("WholesalePriceTiers", Schema = "dbo")]
public class WholesalePriceTier
{
    [Key]
    public int TierId { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int MinQuantity { get; set; }

    public int? MaxQuantity { get; set; }

    [Column(TypeName = "decimal(5,4)")]
    public decimal DiscountPercent { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
