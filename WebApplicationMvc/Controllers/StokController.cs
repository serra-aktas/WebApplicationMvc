using Microsoft.AspNetCore.Mvc;
using WebApplicationMvc.Data;
using WebApplicationMvc.Models;

namespace WebApplicationMvc.Controllers
{
    public class StokController : Controller
    {
        private DersDbContext dbContext;
        public StokController(DersDbContext db)
        {
            dbContext = db;
        }

        [HttpGet]
        public IActionResult StokForm()
        {
            return View();

        }

        [HttpPost]
        public IActionResult StokForm(StokFormViewModel b)

        {
            if (!ModelState.IsValid)

            {
                ModelState.AddModelError(key: "StokAdi", errorMessage: "yaz sen bir şeyler");
                return View(b);
            }

            var stok = new Stok
            {
                Adi = b.StokAdi,
                Barkod = b.Barkod,
                BirimAdi = b.BirimAdi,
                Adet = b.Adet,
                AlisFiyati = b.AlisFiyati,
                SatisFiyati = b.SatisFiyati,
                KDVOrani = b.KDVOran

            };
            dbContext.Stoklar.Add(stok);
            dbContext.SaveChanges();
            return RedirectToAction("StokForm", routeValues: new { id = stok.StokId });


        }
    }
}
