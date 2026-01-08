using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    public class DrugVerification
    {
        [Key]
        public int VerificationId { get; set; }

        public int BatchId { get; set; }

        public int VerifiedBy { get; set; }

        public DateTime VerificationDate { get; set; }

        public bool IsAuthentic { get; set; }

        public string BlockchainHash { get; set; }

        // Navigation
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
        [ForeignKey(nameof(VerifiedBy))]
        public User Verifier { get; set; }
    }

}
