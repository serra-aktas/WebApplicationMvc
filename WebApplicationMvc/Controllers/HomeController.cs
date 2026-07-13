using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplicationMvc.Models;
using System.IO;
using System.Text;


namespace WebApplicationMvc.Controllers
{
    public class HomeController : Controller
    {
        //controlelr da yönetici kontrol edendir, isteği alır işlemleri yapar ve view aracılııyla bunu döndürür
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CariForm(int? id)
        {
            if(id.HasValue)
            {
                //dosyayı oku
                //ara
                //kayıt dosyasından cariyi bulup viewden döndürme
            }

            //bulamazsa boş bir view döner
            
            //if (!ModelState.IsValid) // modelstate doğru değilse ana sayfaya yönlendiriyorsun, ama daha ilk yüklemede bura tabiki false dönecek çünkü daha veri girişi bile yapmadı

            //{
            //    return Redirect(url:"/");
            //}

            //bura ise ilk get isteğini alıp sayfayı yollayacak bu sayede yüklenan sayfada formu post edip diğer actiona yönlendirebilecek
            return View();
        }
        // get ve post farkı nedir?
        // get body sahibi değildir ama postta body vardır
        // veri alıyorsak bu post ile gelmeli
        //httpde istekler birbirinden bağımsızdır
        [HttpPost]//atribute
        public IActionResult CariForm(CariFormViewModel model)
                                      
        {
            if (!ModelState.IsValid) // htttppost ile buraya gelecek post demek formu submit edip verilerin gelmesi, haliyle burada kontrol edebilirsin bilginin dorğuluğunu

            {    //class içine eklemek istemediğimiz şeyleri bu şekilde de çekebiliriz.
                //var firmaAdi = HttpContext.Request.Form["FirmaAdi"];
                return Redirect(url: "/");

            }
            string veri = $"{model.FirmaAdi} | {model.FirmaVKN} | {model.FirmaVD} | {model.FirmaTel} | {model.FirmaIl} | {model.FirmaAdres}\n ";
            //acaba ne yollandı diye de form içinde foreach dönebiliriz ama zaten alınacak veriler de parametre olarak kısıtlanmış
            string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cariler.txt");
            System.IO.File.AppendAllLines(dosyaYolu, new[] { veri }, System.Text.Encoding.UTF8);

            if (System.IO.File.Exists(dosyaYolu))
            {
                ViewBag.Mesaj = "Dosya bulundu ve kayıt işlendi.";
            }
            else
            {
                ViewBag.Hata = "Dosya oluşturulamadı!";
            }
            return View();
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
        
        //bu kısımda hata aldım yeniden derleyince düzeldi
        public IActionResult Deneme(string? deneme, int id)
        {
            return Content("Düz bir içerik");
        }
        
    }
}
