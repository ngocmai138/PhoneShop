using System.ComponentModel.DataAnnotations;

namespace PhoneShop.ViewModels;

public class EditUserViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Trạng thái")]
    public bool IsLocked { get; set; }

    [Display(Name = "Vai trò")]
    public string Role { get; set; } = string.Empty;

    public bool IsCurrentUser { get; set; }
}
