namespace PhoneShop.ViewModels;

public class ImeiListItem
{
    public int ImeiId { get; set; }
    public string ImeiNumber { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public DateTime ImportedAt { get; set; }
}
