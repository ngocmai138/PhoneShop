using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class ImportViewModel
{
    public int ImportId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? InvoiceNumber { get; set; }
    public DateTime ImportDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public int DetailsCount { get; set; }
}
