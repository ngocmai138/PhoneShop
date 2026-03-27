using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class AddImeisViewModel
{
    public int ImportId { get; set; }
    public int ImportDetailId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int AddedCount { get; set; }
    public string ImeiNumbers { get; set; } = string.Empty;
}
