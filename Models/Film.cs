using System.ComponentModel.DataAnnotations;

namespace Bil122_Lab_Odevi.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [Display(Name = "Film Adı")]
        public string FilmAdi { get; set; }

        [Required(ErrorMessage = "Tür alanı zorunludur.")]
        [Display(Name = "Tür")]
        public string Tur { get; set; }

        [Required(ErrorMessage = "Yönetmen alanı zorunludur.")]
        [Display(Name = "Yönetmen")]
        public string Yonetmen { get; set; }

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        [Range(1888, 2030, ErrorMessage = "Lütfen geçerli bir yıl giriniz.")]
        [Display(Name = "Yayın Yılı")]
        public int YayinYili { get; set; }

        [Required(ErrorMessage = "Puan zorunludur.")]
        [Range(0, 10, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int Puan { get; set; }
    }
}