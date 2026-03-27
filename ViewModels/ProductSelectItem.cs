namespace PhoneShop.ViewModels;

public class ProductSelectItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool HasImei { get; set; }
    public decimal PurchasePrice { get; set; }
}
