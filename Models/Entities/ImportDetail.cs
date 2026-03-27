using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("ImportDetails", Schema = "dbo")]
public class ImportDetail
{
    [Key]
    public int ImportDetailId { get; set; }

    public int ImportId { get; set; }

    [ForeignKey(nameof(ImportId))]
    public virtual Import Import { get; set; } = null!;

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(19,4)")]
    public decimal TotalAmount => Quantity * UnitPrice;

    public virtual ICollection<Imei> Imeis { get; set; } = new List<Imei>();
}
