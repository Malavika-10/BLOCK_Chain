using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        public int BatchId { get; set; }
        public int PharmacyId { get; set; }

        public int? PatientId { get; set; }

        public DateTime SaleDate { get; set; }
        public int Quantity { get; set; }

        // Navigation
        [ForeignKey(nameof(PharmacyId))]
        public User Pharmacy { get; set; }
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
    }

}
