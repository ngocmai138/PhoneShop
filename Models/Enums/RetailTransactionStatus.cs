namespace PhoneShop.Models.Enums;

public enum RetailTransactionStatus
{
    Pending = 0,
    Completed = 1,
    Cancelled = 2,
    Refunded = 3
}

public enum PaymentMethod
{
    Cash = 0,
    Card = 1,
    Transfer = 2
}
