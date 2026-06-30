using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplicationMvc.Models;

namespace WebApplicationMvc.Controllers
{
    public class HomeController : Controller
    {
        //controlelr da yönetici kontrol edendir, isteği alır işlemleri yapar ve view aracılııyla bunu döndürür
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CariForm()
        {
            //if (!ModelState.IsValid) // modelstate doğru değilse ana sayfaya yönlendiriyorsun, ama daha ilk yüklemede bura tabiki false dönecek çünkü daha veri girişi bile yapmadı

            //{
            //    return Redirect(url:"/");
            //}

            //bura ise ilk get isteğini alıp sayfayı yollayacak bu sayede yüklenan sayfada formu post edip diğer actiona yönlendirebilecek
            return View();
        }

        [HttpPost]
        public IActionResult CariForm(CariFormViewModel model)
        {
            if (!ModelState.IsValid) // htttppost ile buraya gelecek post demek formu submit edip verilerin gelmesi, haliyle burada kontrol edebilirsin bilginin dorğuluğunu

            {
                return Redirect(url: "/");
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
