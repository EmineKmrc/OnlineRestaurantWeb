using Microsoft.AspNetCore.Mvc;
// BU KISIM DA GİRİŞ YAPILDIKTAN SONRASINDA GİRİŞ YAPILAN KİŞİNİN İSMİNİN GÖZÜKMESİ İÇİN BU KISMI SEN SONRASINDA DOLDUR
using Microsoft.AspNetCore.Identity;

namespace OnlineRestaurant.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
