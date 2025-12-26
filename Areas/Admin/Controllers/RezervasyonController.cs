using Microsoft.AspNetCore.Mvc;
using OnlineRestaurant.Models; // Rezervasyon modelinin olduğu klasör

namespace OnlineRestaurant.Areas.Admin.Controllers
{
    [Area("Admin")] // Bu satır olmazsa 404 hatası almaya devam edersin
    public class RezervasyonController : Controller
    {
        public IActionResult Index()
        {
            // Şimdilik boş bir liste gönderiyoruz, hata vermemesi için
            var rezervasyonlar = new List<Rezervasyon>();
            return View(rezervasyonlar);
        }
    }
}

