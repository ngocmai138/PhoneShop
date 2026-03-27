using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class SupplierViewModel
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Tên nhà cung cấp là bắt buộc")]
    [MaxLength(200, ErrorMessage = "Tên không được vượt quá 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ")]
    [MaxLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
    public string? Email { get; set; }

    [MaxLength(500, ErrorMessage = "Địa chỉ không được vượt quá 500 ký tự")]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
}
