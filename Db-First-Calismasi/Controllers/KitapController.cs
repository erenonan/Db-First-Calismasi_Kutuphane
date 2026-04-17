using Db_First_Calismasi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Db_First_Calismasi.Controllers
{
    public class KitapController : Controller
    {
        private readonly KutuphaneDbFirstContext _context;

        public KitapController()
        {
            _context = new KutuphaneDbFirstContext();
        }

        public IActionResult Index()
        {
            var kitapListe = _context.Kitaplars.ToList();
            return View(kitapListe);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Kitaplar kitap)
        {
            if (ModelState.IsValid)
            {
                _context.Kitaplars.Add(kitap);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            return View(kitap);
        }

    
    }
}
