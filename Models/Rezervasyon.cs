namespace OnlineRestaurant.Models
{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public int KisiSayisi { get; set; }
        public DateTime Tarih { get; set; }
        public bool Onayli { get; set; }
    }
}