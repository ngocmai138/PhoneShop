namespace PhoneShop.Models.Enums;

public enum ReturnType
{
    Retail = 0,
    Wholesale = 1
}

public enum ReturnStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3,
    Cancelled = 4
}

public enum ReturnReason
{
    Defective = 0,
    WrongProduct = 1,
    NotAsDescribed = 2,
    ChangedMind = 3,
    Other = 4
}

public enum RefundMethod
{
    Cash = 0,
    Card = 1,
    Transfer = 2,
    StoreCredit = 3
}

public enum ReturnItemCondition
{
    New = 0,
    LikeNew = 1,
    Used = 2,
    Damaged = 3
}
