using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PhoneShop.Models;

public class ApplicationUser : IdentityUser
{
    [PersonalData]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [PersonalData]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
