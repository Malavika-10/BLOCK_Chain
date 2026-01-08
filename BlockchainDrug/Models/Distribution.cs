using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    public class Distribution
    {
        [Key]
        public int DistributionId { get; set; }

        public int BatchId { get; set; }

        public int DistributorId { get; set; }

        public DistributionStatus Status { get; set; }

        public DateTime DispatchDate { get; set; }
        public DateTime? DeliveryDate { get; set; }

        // Navigation
        
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
        
        [ForeignKey(nameof(DistributorId))]

        public User Distributor { get; set; }
    }

}
