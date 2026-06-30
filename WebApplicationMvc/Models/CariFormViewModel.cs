using System.ComponentModel.DataAnnotations;

namespace WebApplicationMvc.Models
{
    public class CariFormViewModel
    {
        [Display(Name = "Firma Adı")]
        public string FirmaAdi {  get; set; }
        public string FirmaVKN { get; set; }
        public string FirmaVD { get; set; }
        public string? FirmaTel { get; set; }
        public string? FirmaIl { get; set; }

        public string? FirmaAdres { get; set; }

        //viewi model ile çalışır hale getirmek için viewde @model deriz bu sayede bağlamış oluruz.
        //inputları model ile eşleştirmek için html içine asp-for kullanılır.


    }
}
