using Microsoft.AspNetCore.Mvc;

namespace OnlineRestaurant.Areas.Admin.Controllers // Namespace kontrolü kritik
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}