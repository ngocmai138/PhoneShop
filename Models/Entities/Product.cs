using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("Products", Schema = "dbo")]
public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public virtual Category Category { get; set; } = null!;

    public int BrandId { get; set; }

    [ForeignKey(nameof(BrandId))]
    public virtual Brand Brand { get; set; } = null!;

    [MaxLength(50)]
    public string? SKU { get; set; }

    public bool HasImei { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal PurchasePrice { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal SalePrice { get; set; }

    public int MinStock { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual Stock? Stock { get; set; }

    public virtual ICollection<Imei> Imeis { get; set; } = new List<Imei>();

    public virtual ICollection<ImportDetail> ImportDetails { get; set; } = new List<ImportDetail>();
}
