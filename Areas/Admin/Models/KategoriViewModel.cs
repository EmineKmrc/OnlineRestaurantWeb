using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OnlineRestaurant.Areas.Admin.Models
{
    public class KategoriViewModel
    {
        [Required(ErrorMessage = "Kategori adı boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Ad { get; set; }
       

        [Display(Name = "Kategori Görseli")]
        public IFormFile? GorselDosyasi { get; set; }
       

        // Düzenleme işlemi için mevcut resmin yolunu tutar
        public string? MevcutGorselYolu { get; set; }
    
    }
}