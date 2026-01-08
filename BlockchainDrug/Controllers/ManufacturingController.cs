using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using BlockchainDrug.Data;
using BlockchainDrug.Models;

namespace BlockchainDrug.Controllers
{
    public class ManufacturingController : Controller
    {
        private readonly AppDbContext _context;

        public ManufacturingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Manufacturing/Index
        public IActionResult Index()
        {
            // Get logged-in Manufacturer UserId from JWT
            var userId = int.Parse(User.FindFirst("UserId").Value);

            // Fetch only this manufacturer's batches
            var batches = _context.DrugBatches
                .Include(b => b.Drug) // IMPORTANT for view
                .Where(b => b.ManufacturerId == userId)
                .ToList();

            return View(batches);
        }

        // GET: /Manufacturing/Create
        public IActionResult Create()
        {
            // Populate Drug dropdown
            ViewBag.Drugs = new SelectList(
                _context.Drugs,
                "DrugId",
                "DrugName"
            );

            return View();
        }

        // POST: /Manufacturing/Create

        [HttpPost]
        public IActionResult Create(DrugBatch batch)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            // Set required values FIRST
            batch.ManufacturerId = userId;
            batch.Status = BatchStatus.Produced;
            batch.CreatedAt = DateTime.Now;

            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View(batch);
            }

            _context.DrugBatches.Add(batch);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        //public IActionResult Create(DrugBatch batch)
        //{
        //    throw new Exception("POST HIT");
        //    if (!ModelState.IsValid)
        //    {
        //        // Reload dropdown if validation fails
        //        ViewBag.Drugs = new SelectList(
        //            _context.Drugs,
        //            "DrugId",
        //            "DrugName"
        //        );
        //        return View(batch);
        //    }

        //    // Set manufacturer & default status
        //    batch.ManufacturerId = int.Parse(User.FindFirst("UserId").Value);

        //    batch.Status = BatchStatus.Produced;
        //    batch.CreatedAt = DateTime.Now;

        //    _context.DrugBatches.Add(batch);
        //    _context.SaveChanges();

        //    return RedirectToAction("Index");
        //}
    }
}
