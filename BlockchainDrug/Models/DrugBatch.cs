using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    //public class DrugBatch
    //{
    //}
    public class DrugBatch
    {
        [Key]
        public int BatchId { get; set; }

        [Required]
        public int DrugId { get; set; }

        // Navigation
        [ForeignKey(nameof(DrugId))]
        [ValidateNever]
        public Drug Drug { get; set; }

        [Required]
        public string BatchCode { get; set; } // AST12345

        public DateTime ManufactureDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        [Required]
        public int ManufacturerId { get; set; }

        public BatchStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

      

        [ForeignKey(nameof(ManufacturerId))]
        [ValidateNever]
        public User Manufacturer { get; set; }
    }

}
