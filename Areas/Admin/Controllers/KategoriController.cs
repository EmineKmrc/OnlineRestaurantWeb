using Microsoft.AspNetCore.Mvc;
using OnlineRestaurant.Areas.Admin.Models; // ViewModel'in olduğu yer

namespace OnlineRestaurant.Areas.Admin.Controllers
{
    
    [Area("Admin")] // Hocanın istediği Area isteri için zorunludur 
    public class KategoriController : Controller
    {
        // Sayfayı ilk açan metod (GET)
        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new KategoriViewModel());
        }

        // Form gönderildiğinde çalışan metod (POST)
        [HttpPost]
        public IActionResult Ekle(KategoriViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Burada veritabanına kayıt ve resim yükleme işlemleri yapılacak
               
                return RedirectToAction("Index", "Dashboard");
            }
            return View(model);
        }
    }
}