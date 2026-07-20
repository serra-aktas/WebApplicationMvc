namespace WebApplicationMvc.Data
{
    public class Stok
    {
        public int StokId { get; set; }
        public string Adi { get; set; }
        public string Barkod { get; set; }
        public string BirimAdi { get; set; }
        public string Adet { get; set; }
        public string AlisFiyati { get; set; }
        public string SatisFiyati { get; set; }
        public string KDVOrani { get; set; }


        // bu kısım veritabanıyla da ilişkilenmeli
        //entity framework kullanılacağı için ona uygun hareket ediyoruz

    }
}