using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PhoneShop.Models.Enums;

namespace PhoneShop.Models.Entities;

[Table("Expenses")]
public class Expense
{
    [Key]
    public int ExpenseId { get; set; }

    [Required]
    public ExpenseCategory Category { get; set; }

    [Required]
    [Column(TypeName = "decimal(19,4)")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime ExpenseDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}