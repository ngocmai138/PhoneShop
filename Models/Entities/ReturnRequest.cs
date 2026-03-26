using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("ReturnRequests", Schema = "dbo")]
public class ReturnRequest
{
    [Key]
    public int ReturnId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ReturnNumber { get; set; } = string.Empty;

    public Enums.ReturnType Type { get; set; }

    public Enums.ReturnStatus Status { get; set; } = Enums.ReturnStatus.Pending;

    public int? RetailTransactionId { get; set; }

    [ForeignKey(nameof(RetailTransactionId))]
    public virtual RetailTransaction? RetailTransaction { get; set; }

    public int? WholesaleOrderId { get; set; }

    [ForeignKey(nameof(WholesaleOrderId))]
    public virtual WholesaleOrder? WholesaleOrder { get; set; }

    [MaxLength(100)]
    public string? CustomerName { get; set; }

    [MaxLength(20)]
    public string? CustomerPhone { get; set; }

    public Enums.ReturnReason Reason { get; set; }

    [MaxLength(500)]
    public string? ReasonDescription { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal RefundAmount { get; set; }

    public Enums.RefundMethod RefundMethod { get; set; } = Enums.RefundMethod.Cash;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string? ProcessedBy { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
}

[Table("ReturnItems", Schema = "dbo")]
public class ReturnItem
{
    [Key]
    public int ItemId { get; set; }

    public int ReturnId { get; set; }

    [ForeignKey(nameof(ReturnId))]
    public virtual ReturnRequest Return { get; set; } = null!;

    public int? RetailTransactionItemId { get; set; }

    [ForeignKey(nameof(RetailTransactionItemId))]
    public virtual RetailTransactionItem? RetailTransactionItem { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Total { get; set; }

    public int? ImeiId { get; set; }

    [ForeignKey(nameof(ImeiId))]
    public virtual Imei? Imei { get; set; }

    public Enums.ReturnItemCondition Condition { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
