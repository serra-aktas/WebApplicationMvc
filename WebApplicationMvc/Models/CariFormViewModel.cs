using System.ComponentModel.DataAnnotations;

namespace WebApplicationMvc.Models
{
    public class CariFormViewModel
    {
        [Display(Name = "Firma Adı")]
        [MinLength(10)]
        public string FirmaAdi {  get; set; }
        [MaxLength(11), MinLength(10)]
        public string FirmaVKN { get; set; }
        public string FirmaVD { get; set; }
        [MinLength(10)]
        public string? FirmaTel { get; set; }
        public string? FirmaIl { get; set; }
        public string? FirmaAdres { get; set; }

        
        //veri tabanının c# karşılığını oluşturmak içi data klasörü açıyoruz

    }
}
