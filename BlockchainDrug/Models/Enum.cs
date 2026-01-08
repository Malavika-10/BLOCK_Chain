namespace BlockchainDrug.Models
{
    //public class Enum
    //{
    //}
    public enum UserRole
    {
        Manufacturer,
        Distributor,
        Pharmacy,
        Admin 
    }

    public enum BatchStatus
    {
        Produced,
        InTransit,
        Received,
        Sold
    }

    public enum DistributionStatus
    {
        InTransit,
        Delivered
    }

    public enum InventoryStatus
    {
        InStock,
        Sold
    }

    public enum ActivityType
    {
        Manufactured,
        Distributed,
        Sold,
        Received,
        Verified
    }

}
