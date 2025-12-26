using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineRestaurant.Helpers
{
    public static class CustomHtmlHelpers
    {
        // Bu helper, siparişin durumuna göre farklı renkte bootstrap rozeti basar
        public static IHtmlContent SiparisDurumRozeti(this IHtmlHelper htmlHelper, string durum)
        {
            string renk = durum.ToLower() switch
            {
                "hazırlanıyor" => "warning",
                "yolda" => "info",
                "teslim edildi" => "success",
                "iptal edildi" => "danger",
                _ => "secondary"
            };

            string html = $"<span class='badge bg-{renk}'>{durum.ToUpper()}</span>";
            return new HtmlString(html);
        }
    }
}