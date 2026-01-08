using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    //public class OwnerShipTransfer
    //{
    //}
    public class OwnershipTransfer
    {
        [Key]
        public int TransferId { get; set; }

        public int BatchId { get; set; }

        public int FromUserId { get; set; }
        public int ToUserId { get; set; }

        public DateTime TransferDate { get; set; } = DateTime.UtcNow;

        public string BlockchainHash { get; set; }

        // Navigation
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
        [ForeignKey(nameof(FromUserId))]
        public User FromUser { get; set; }
        [ForeignKey(nameof(ToUserId))]
        public User ToUser { get; set; }
    }

}
