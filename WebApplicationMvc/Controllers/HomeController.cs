using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplicationMvc.Models;
using System.IO;
using System.Text;
using WebApplicationMvc.Data;


namespace WebApplicationMvc.Controllers
{
    public class HomeController : Controller
    {
        private DersDbContext dbContext;
        public HomeController(DersDbContext db)
        {
            dbContext = db;
        }


        ////controlelr da yönetici kontrol edendir, isteği alır işlemleri yapar ve view aracılııyla bunu döndürür
        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        //public IActionResult CariForm()
        //{
        //        return View();
        //    //bulamazsa boş bir view döner
        //    //if (!ModelState.IsValid) // modelstate doğru değilse ana sayfaya yönlendiriyorsun, ama daha ilk yüklemede bura tabiki false dönecek çünkü daha veri girişi bile yapmadı
        //    //{
        //    //    return Redirect(url:"/");
        //    //}
        //    //bura ise ilk get isteğini alıp sayfayı yollayacak bu sayede yüklenan sayfada formu post edip diğer actiona yönlendirebilecek
        //}
        //// get ve post farkı nedir?
        //// get body sahibi değildir ama postta body vardır
        //// veri alıyorsak bu post ile gelmeli
        ////httpde istekler birbirinden bağımsızdır

    
        //[HttpPost]//atribute
        //public IActionResult CariForm(CariFormViewModel a)
                                      
        //{
        //    if (!ModelState.IsValid) // htttppost ile buraya gelecek post demek formu submit edip verilerin gelmesi, haliyle burada kontrol edebilirsin bilginin dorğuluğunu

        //    {
        //        return View(a);
        //        //class içine eklemek istemediğimiz şeyleri bu şekilde de çekebiliriz.
        //        //var firmaAdi = HttpContext.Request.Form["FirmaAdi"];
        //    }

        //    var cari = new Cari
        //    {
        //        VKN = a.FirmaVKN,
        //        Adi = a.FirmaAdi,
        //        VD = a.FirmaVD,
        //        Telefon = a.FirmaTel,
        //        Adres = a.FirmaAdres
        //    };
        //    dbContext.Cariler.Add(cari);
        //    dbContext.SaveChanges();
        //    return RedirectToAction("CariFormGuncelle", routeValues:new { id = cari.Id });
        //    //return.View(a);
        //    //string veri = $"{a.FirmaAdi} | {a.FirmaVKN} | {a.FirmaVD} | {a.FirmaTel} | {a.FirmaIl} | {a.FirmaAdres}\n ";
        //    //acaba ne yollandı diye de form içinde foreach dönebiliriz ama zaten alınacak veriler de parametre olarak kısıtlanmış
        //    //string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cariler.txt");
        //    //System.IO.File.AppendAllLines(dosyaYolu, new[] { veri }, System.Text.Encoding.UTF8);

        //}

        //public IActionResult CariFormGuncelle(int id)
        //{
        //    var cari = dbContext.Cariler.Where(cari => cari.Id == id).FirstOrDefault();

        //    if (cari != null)
        //    {
        //        var f = new CariFormViewModel
        //        {
        //            FirmaAdi = cari.Adi,
        //            FirmaAdres = cari.Adres,
        //            FirmaTel = cari.Telefon,
        //            FirmaVD = cari.VD,
        //            FirmaVKN = cari.VKN,

        //        };
        //        return View(f);

        //    }

        //    return Redirect(url: "/");
        //}

        //[HttpPost]
        //public IActionResult CariFormGuncelle(int id, CariFormViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    var cari = dbContext.Cariler.Where(cari => cari.Id == id).FirstOrDefault();
        //    if (cari == null)
        //       return RedirectToAction("Index");

        //    cari.VKN = model.FirmaVKN;
        //    cari.Adi = model.FirmaAdi;
        //    cari.Adres = model.FirmaAdres;
        //    cari.Telefon = model.FirmaTel;
        //    cari.VD = model.FirmaVD;
        //    dbContext.SaveChanges();
        //    return RedirectToAction("CariFormGuncelle", routeValues: new { id = cari.Id });

        //}




        //[HttpGet]
        //public IActionResult StokForm()
        //{
        //    return View();
        
        //}

        //[HttpPost]//atribute
        //public IActionResult StokForm(StokFormViewModel b)

        //{
        //    if (!ModelState.IsValid) 

        //    {
        //        ModelState.AddModelError(key: "StokAdi", errorMessage: "yaz sen bir şeyler");
        //        return View(b);
        //    }

        //    var stok = new Stok
        //    {
        //        Adi = b.StokAdi,
        //        Barkod = b.Barkod,
        //        BirimAdi = b.BirimAdi,
        //        Adet = b.Adet,
        //        AlisFiyati = b.AlisFiyati,
        //        SatisFiyati = b.SatisFiyati,
        //        KDVOrani = b.KDVOran

        //    };
        //    dbContext.Stoklar.Add(stok);
        //    dbContext.SaveChanges();
        //    return RedirectToAction("StokForm", routeValues: new { id = stok.StokId });
            

        //}











        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        
        //bu kısımda hata aldım yeniden derleyince düzeldi
        public IActionResult Deneme(string? deneme, int id)
        {
            return Content("Düz bir içerik");
        }
        
    }
}
