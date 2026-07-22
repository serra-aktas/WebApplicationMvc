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
        public IActionResult Index()
        {
            return View();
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

        [HttpGet]
        public IActionResult StokGuncelleListesi()
        {
            var stoklar = dbContext.Stoklar.ToList();
            return View(stoklar);
        }
        public IActionResult StokFormGuncelle(int id)
        {
            var stok = dbContext.Stoklar.Where(stok => stok.StokId == id).FirstOrDefault();

            if (stok != null)
            {
                var t = new StokFormViewModel
                {
                    StokAdi = stok.Adi,
                    Barkod = stok.Barkod,
                    BirimAdi = stok.BirimAdi,
                    Adet = stok.Adet,
                    AlisFiyati = stok.AlisFiyati,
                    SatisFiyati = stok.SatisFiyati,
                    KDVOran = stok.KDVOrani,

                };
                return View(t);

            }

            return Redirect(url: "/");
        }

        [HttpPost]
        public IActionResult StokFormGuncelle(int id, StokFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var stok = dbContext.Stoklar.Where(stok => stok.StokId == id).FirstOrDefault();
            if (stok == null)
                return RedirectToAction("Index");

            stok.Adi= model.StokAdi;
            stok.Barkod = model.Barkod;
            stok.BirimAdi = model.BirimAdi;
            stok.Adet = model.Adet;
            stok.AlisFiyati = model.AlisFiyati;
            stok.SatisFiyati = model.SatisFiyati;
            stok.KDVOrani = model.KDVOran; 

            dbContext.SaveChanges();
            return RedirectToAction("StokFormGuncelle", routeValues: new { id = stok.StokId});

        }

        [HttpGet]
        public IActionResult StokListesi()
        {
            var stoklar = dbContext.Stoklar.ToList();
            return View(stoklar);
        }
    }
}
