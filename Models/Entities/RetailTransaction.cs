using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("RetailTransactions", Schema = "dbo")]
public class RetailTransaction
{
    [Key]
    public int TransactionId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TransactionNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? CustomerName { get; set; }

    [MaxLength(20)]
    public string? CustomerPhone { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Tax { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Total { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal AmountPaid { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal Change { get; set; }

    public Enums.PaymentMethod PaymentMethod { get; set; } = Enums.PaymentMethod.Cash;

    public Enums.RetailTransactionStatus Status { get; set; } = Enums.RetailTransactionStatus.Completed;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RetailTransactionItem> Items { get; set; } = new List<RetailTransactionItem>();
}

[Table("RetailTransactionItems", Schema = "dbo")]
public class RetailTransactionItem
{
    [Key]
    public int ItemId { get; set; }

    public int TransactionId { get; set; }

    [ForeignKey(nameof(TransactionId))]
    public virtual RetailTransaction Transaction { get; set; } = null!;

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

    public int? ImeiId { get; set; }

    [ForeignKey(nameof(ImeiId))]
    public virtual Imei? Imei { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
