namespace PhoneShop.ViewModels;

public class ImeiDetailViewModel
{
    public int ImeiId { get; set; }
    public string ImeiNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public DateTime ImportedAt { get; set; }
    public DateTime? SoldAt { get; set; }
    public List<ImeiMovementItem> Movements { get; set; } = new();
}

public class ImeiMovementItem
{
    public int MovementId { get; set; }
    public string MovementTypeText { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? ReferenceType { get; set; }
    public string? UserId { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Note { get; set; }
}
