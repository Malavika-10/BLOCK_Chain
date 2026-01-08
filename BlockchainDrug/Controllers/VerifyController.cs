using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlockchainDrug.Data;

namespace BlockchainDrug.Controllers
{
    public class VerifyController : Controller
    {
        private readonly AppDbContext _context;

        public VerifyController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string batchCode)
        {
            if (string.IsNullOrEmpty(batchCode))
                return View();

            var batch = _context.DrugBatches
                .Include(b => b.Drug)
                .Include(b => b.Manufacturer)
                .FirstOrDefault(b => b.BatchCode == batchCode);

            if (batch == null)
                return View(null);

            return View(batch);
        }
    }
}
