using System.ComponentModel.DataAnnotations;

namespace WebApplicationMvc.Models
{
    public class StokFormViewModel
    {
        [Display(Name = "StokKodu")]
        
        public int StokKodu { get; set; }
        [MaxLength(11), MinLength(10)]
        public string StokAdi { get; set; }
        public string Barkod { get; set; }
        [MinLength(10)]
        public string BirimAdi { get; set; }
        public string Adet { get; set; }
        public string AlisFiyati { get; set; }
        public string SatisFiyati { get; set; }
        public string KDVOran { get; set; }


    }
}
