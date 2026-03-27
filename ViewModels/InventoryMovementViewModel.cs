using PhoneShop.Models.Entities;

namespace PhoneShop.ViewModels;

public class InventoryMovementViewModel
{
    public int MovementId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string MovementTypeText { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? ReferenceType { get; set; }
    public string? UserId { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Note { get; set; }
}
