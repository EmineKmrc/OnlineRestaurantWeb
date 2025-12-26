using Microsoft.AspNetCore.Mvc;

namespace OnlineRestaurant.Components
{
    public class KategoriListesiViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var kategoriler = new List<string> {
           "Ev Yemekleri", "Kahvaltı", "Köfte", "Kebap",
           "Pasta & Tatlı", "Pizza", "Döner", "Börek",
           "Burger", "İçecek"
    };
            return View(kategoriler);
        }
    }
}