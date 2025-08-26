namespace KKESH_ROP.Enums;

public enum SubscriptionType
{
    TimeBound = 1, // Access for a period (e.g., 30 days)
    RequestBound = 2 // Access until N requests are consumed
}

public enum SubscriptionStatus
{
    Active = 1,
    Paused = 2,
    Canceled = 3,
    Expired = 4
}