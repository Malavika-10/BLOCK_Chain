using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlockchainDrug.Data;
using BlockchainDrug.Models;
using Microsoft.AspNetCore.Authorization;
    
namespace BlockchainDrug.Controllers
{
    [Authorize(Roles = "Distributor")]
    public class DistributionController : Controller
    {
        private readonly AppDbContext _context;

        public DistributionController(AppDbContext context)
        {
            _context = context;
        }

        //public IActionResult Index()
        //{
        //    var batches = _context.DrugBatches
        //        .Where(b => b.Status == BatchStatus.Produced)
        //        .Include(b => b.Drug)
        //        .ToList();

        //    return View(batches);
        //}
        public IActionResult Index()
        {
            var batches = _context.DrugBatches
                .Include(b => b.Drug)
                .Where(b => b.Status == BatchStatus.Produced)
                .ToList();

            return View(batches);
        }


        public IActionResult Dispatch(int batchId)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var batch = _context.DrugBatches
                .FirstOrDefault(b => b.BatchId == batchId);

            if (batch == null)
                return NotFound();

            // 1️⃣ Create Distribution record (USE FK IDs ONLY)
            var distribution = new Distribution
            {
                BatchId = batch.BatchId,
                DistributorId = userId,
                Status = DistributionStatus.InTransit,
                DispatchDate = DateTime.Now
            };

            // 2️⃣ Update batch status
            batch.Status = BatchStatus.InTransit;

            // 3️⃣ Activity Log (USE FK ONLY)
            var log = new ActivityLog
            {
                BatchId = batch.BatchId,
                ActivityType = ActivityType.Distributed,
                PerformedBy = userId,
                Location = "Distribution",
                Timestamp = DateTime.Now
            };

            _context.Distributions.Add(distribution);
            _context.ActivityLogs.Add(log);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }

}
