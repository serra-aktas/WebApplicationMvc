using Microsoft.AspNetCore.Mvc;
using WebApplicationMvc.Data;
using WebApplicationMvc.Models;

namespace WebApplicationMvc.Controllers
{
    public class CariController : Controller
    {
        private DersDbContext dbContext;
        public CariController(DersDbContext db)
        {
            dbContext = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CariForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CariForm(CariFormViewModel a)

        {
            if (!ModelState.IsValid) 

            {
                return View(a);   
            }

            var cari = new Cari
            {
                VKN = a.FirmaVKN,
                Adi = a.FirmaAdi,
                VD = a.FirmaVD,
                Telefon = a.FirmaTel,
                Adres = a.FirmaAdres
            };
            dbContext.Cariler.Add(cari);
            dbContext.SaveChanges();
            return RedirectToAction("CariFormGuncelle", routeValues: new { id = cari.Id });

        }

        [HttpGet]
        public IActionResult CariGuncelleListesi()
        {
            var cariler = dbContext.Cariler.ToList();
            return View(cariler);
        }
        public IActionResult CariFormGuncelle(int id)
        {
            var cari = dbContext.Cariler.Where(cari => cari.Id == id).FirstOrDefault();

            if (cari != null)
            {
                var f = new CariFormViewModel
                {
                    FirmaAdi = cari.Adi,
                    FirmaAdres = cari.Adres,
                    FirmaTel = cari.Telefon,
                    FirmaVD = cari.VD,
                    FirmaVKN = cari.VKN,

                };
                return View(f);

            }

            return Redirect(url: "/");
        }

        [HttpPost]
        public IActionResult CariFormGuncelle(int id, CariFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var cari = dbContext.Cariler.Where(cari => cari.Id == id).FirstOrDefault();
            if (cari == null)
                return RedirectToAction("Index");

            cari.VKN = model.FirmaVKN;
            cari.Adi = model.FirmaAdi;
            cari.Adres = model.FirmaAdres;
            cari.Telefon = model.FirmaTel;
            cari.VD = model.FirmaVD;
            dbContext.SaveChanges();
            return RedirectToAction("CariFormGuncelle", routeValues: new { id = cari.Id });

        }

        [HttpGet]
        public IActionResult CariListesi()
        {
            var cariler = dbContext.Cariler.ToList();
            return View(cariler);
        }
    }
}
