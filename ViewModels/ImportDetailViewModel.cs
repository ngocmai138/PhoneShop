namespace PhoneShop.ViewModels;

public class ImportDetailViewModel
{
    public int ImportId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? InvoiceNumber { get; set; }
    public DateTime ImportDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public List<ImportDetailItemViewModel> Details { get; set; } = new();
}

public class ImportDetailItemViewModel
{
    public int ImportDetailId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public bool HasImei { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public int ImeiCount { get; set; }
    public List<ImeiListItem> Imeis { get; set; } = new();
}
