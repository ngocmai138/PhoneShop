using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models.Entities;

[Table("Stocks", Schema = "dbo")]
public class Stock
{
    [Key]
    public int StockId { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public int ReservedQuantity { get; set; }

    [NotMapped]
    public int AvailableQuantity => Quantity - ReservedQuantity;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
