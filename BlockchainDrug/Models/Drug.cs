using System.ComponentModel.DataAnnotations;

namespace BlockchainDrug.Models
{
    public class Drug
    {
        [Key]
        public int DrugId { get; set; }

        [Required]
        public string DrugName { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //public ICollection<DrugBatch> DrugBatches { get; set; }
    }

}


