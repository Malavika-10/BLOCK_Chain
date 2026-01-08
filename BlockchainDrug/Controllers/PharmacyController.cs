using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlockchainDrug.Data;
using BlockchainDrug.Models;

namespace BlockchainDrug.Controllers
{
    public class PharmacyController : Controller
    {
        private readonly AppDbContext _context;

        public PharmacyController(AppDbContext context)
        {
            _context = context;
        }

        // ===============================
        // GET: /Pharmacy/Receive List
        // Shows In-Transit batches to RECEIVE
        // ===============================
        public IActionResult ReceiveList()
        {
            var batchesInTransit = _context.DrugBatches
                .Include(b => b.Drug)
                .Where(b => b.Status == BatchStatus.InTransit)
                .ToList();

            return View(batchesInTransit);
        }

        // ===============================
        // GET: /Pharmacy/Receive
        // Receive dispatched batch
        // ===============================
        public IActionResult Receive(int batchId)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var batch = _context.DrugBatches
                .FirstOrDefault(b => b.BatchId == batchId);

            if (batch == null)
                return NotFound();

            // Create Pharmacy Inventory
            var inventory = new PharmacyInventory
            {
                BatchId = batch.BatchId,
                PharmacyId = userId,
                Quantity = 100,
                ArrivalDate = DateTime.Now,
                Status = InventoryStatus.InStock
            };

            // Update batch status
            batch.Status = BatchStatus.Received;

            // Activity Log
            _context.ActivityLogs.Add(new ActivityLog
            {
                BatchId = batch.BatchId,
                ActivityType = ActivityType.Received,
                PerformedBy = userId,
                Location = "Pharmacy",
                Timestamp = DateTime.Now
            });

            _context.PharmacyInventories.Add(inventory);
            _context.SaveChanges();

            return RedirectToAction("Inventory");
        }

        // ===============================
        // GET: /Pharmacy/Inventory
        // Shows inventory for SELL
        // ===============================
        public IActionResult Inventory()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var inventory = _context.PharmacyInventories
                .Include(i => i.DrugBatch)
                .ThenInclude(b => b.Drug)
                .Where(i => i.PharmacyId == userId)
                .ToList();

            return View(inventory);
        }

        // ===============================
        // GET: /Pharmacy/Sell/{id}
        // ===============================
        public IActionResult Sell(int id)
        {
            var item = _context.PharmacyInventories
                .Include(i => i.DrugBatch)
                .ThenInclude(b => b.Drug)
                .FirstOrDefault(i => i.InventoryId == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===============================
        // POST: /Pharmacy/Sell
        // ===============================
        [HttpPost]
        public IActionResult Sell(int inventoryId, int sellQuantity)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var item = _context.PharmacyInventories
                .Include(i => i.DrugBatch)
                .FirstOrDefault(i => i.InventoryId == inventoryId);

            if (item == null)
                return NotFound();

            if (sellQuantity <= 0 || sellQuantity > item.Quantity)
            {
                ModelState.AddModelError("", "Invalid sell quantity");
                return RedirectToAction("Inventory");
            }

            // 1️⃣ Reduce inventory quantity
            item.Quantity -= sellQuantity;

            // 2️⃣ Create SALE record (IMPORTANT FIX)
            var sale = new Sale
            {
                BatchId = item.BatchId,
                PharmacyId = userId,
                Quantity = sellQuantity,
                SaleDate = DateTime.Now
            };
            _context.Sales.Add(sale);

            // 3️⃣ Update inventory & batch status
            if (item.Quantity == 0)
            {
                item.Status = InventoryStatus.Sold;
                item.DrugBatch.Status = BatchStatus.Sold;
            }

            // 4️⃣ Activity Log
            _context.ActivityLogs.Add(new ActivityLog
            {
                BatchId = item.BatchId,
                ActivityType = ActivityType.Sold,
                PerformedBy = userId,
                Location = "Pharmacy",
                Timestamp = DateTime.Now
            });

            _context.SaveChanges();

            return RedirectToAction("Inventory");
        }
    }
}
