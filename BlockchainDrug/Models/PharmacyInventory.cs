using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    public class PharmacyInventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int PharmacyId { get; set; }
        public int BatchId { get; set; }

        public int Quantity { get; set; }

        public DateTime ArrivalDate { get; set; }

        public InventoryStatus Status { get; set; }

        // Navigation
        [ForeignKey(nameof(PharmacyId))]
        public User Pharmacy { get; set; }
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
        //public DrugBatch Batch { get; set; }
    }

}
