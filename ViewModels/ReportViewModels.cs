namespace PhoneShop.ViewModels;

public class SalesByDayViewModel
{
    public DateTime Date { get; set; }
    public int TransactionCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class SalesByEmployeeViewModel
{
    public string Employee { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class RevenueViewModel
{
    public string Period { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
    public decimal TotalRevenue { get; set; }
}