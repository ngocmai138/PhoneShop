using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class BrandViewModel
{
    public int BrandId { get; set; }

    [Required(ErrorMessage = "Tên thương hiệu là bắt buộc")]
    [MaxLength(100, ErrorMessage = "Tên thương hiệu không được vượt quá 100 ký tự")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "Quốc gia không được vượt quá 50 ký tự")]
    public string? Country { get; set; }

    public bool IsActive { get; set; } = true;
}
