using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlockchainDrug.Models
{
    public class ActivityLog
    {
        [Key]
        public int ActivityId { get; set; }

        public int BatchId { get; set; }

        public ActivityType ActivityType { get; set; }

        public int PerformedBy { get; set; }

        public string Location { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey(nameof(BatchId))]
        public DrugBatch DrugBatch { get; set; }
        [ForeignKey(nameof(PerformedBy))]
        public User User { get; set; }
    }

}
