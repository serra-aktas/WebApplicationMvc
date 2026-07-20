namespace WebApplicationMvc.Data
{
    public class Cari
    {
        public int Id { get; set; }
        public string Adi { get; set; }
        public string VKN { get; set; }
        public string VD { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        // bu kısım veritabanıyla da ilişkilenmeli
        //entity framework kullanılacağı için ona uygun hareket ediyoruz

    }
}
