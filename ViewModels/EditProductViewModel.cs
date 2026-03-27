using System.ComponentModel.DataAnnotations;
using PhoneShop.Models.Entities;

namespace PhoneShop.ViewModels;

public class EditProductViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
    [MaxLength(200, ErrorMessage = "Tên sản phẩm không được vượt quá 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Danh mục là bắt buộc")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Thương hiệu là bắt buộc")]
    public int BrandId { get; set; }

    [MaxLength(50, ErrorMessage = "SKU không được vượt quá 50 ký tự")]
    public string? SKU { get; set; }

    public bool HasImei { get; set; }
    public bool HasExistingImeis { get; set; }

    [Required(ErrorMessage = "Giá mua là bắt buộc")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá mua phải lớn hơn 0")]
    public decimal PurchasePrice { get; set; }

    [Required(ErrorMessage = "Giá bán là bắt buộc")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
    public decimal SalePrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Tồn kho tối thiểu phải lớn hơn 0")]
    public int MinStock { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Category>? Categories { get; set; }
    public List<Brand>? Brands { get; set; }
}
