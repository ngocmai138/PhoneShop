using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class CreateImportViewModel
{
    [Required(ErrorMessage = "Nhà cung cấp là bắt buộc")]
    public int SupplierId { get; set; }

    [MaxLength(50)]
    public string? InvoiceNumber { get; set; }

    public DateTime ImportDate { get; set; } = DateTime.Now;

    public List<ImportDetailItem> Details { get; set; } = new();
    public List<SupplierSelectItem>? Suppliers { get; set; }
    public List<ProductSelectItem>? Products { get; set; }
}

public class ImportDetailItem
{
    [Required]
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public bool HasImei { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class SupplierSelectItem
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
}
