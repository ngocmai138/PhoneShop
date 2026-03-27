using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class InventoryViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int MinStock { get; set; }
    public bool HasImei { get; set; }
}
