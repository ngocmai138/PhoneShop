using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class ImeiViewModel
{
    public int ImeiId { get; set; }
    public string ImeiNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public DateTime ImportedAt { get; set; }
    public DateTime? SoldAt { get; set; }
}
