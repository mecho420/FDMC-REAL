using System.Diagnostics;
using FDMC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FDMC.Controllers
{
    public class CatController : Controller
    {
        private readonly FdmcDBContext _context;
        private readonly ILogger<CatController> _logger;

        public CatController(ILogger<CatController> logger, FdmcDBContext context)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Cat> catsList = _context.Cats.ToList();
            return View(catsList);
        }

        public IActionResult CreateCat()
        {
              return View(new Cat());
        }

        public IActionResult CreateCatForm(Cat cat)
        {
            _context.Cats.Add(cat);

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult CatDetails(int? Id)
        {
              Cat selectCat = _context.Cats.First(c => c.Id == Id);
              return View(selectCat);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
