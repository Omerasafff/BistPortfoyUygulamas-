using System.ComponentModel.DataAnnotations;

namespace BistPortfoyUygulaması.ViewModels
{
    public class HisseEkleVM
    {
        [Display(Name = "Hisse Adı")]
        [Required(ErrorMessage = "Hisse Adı boş geçilemez.")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Hisse Kodu")]
        [Required(ErrorMessage = "Hisse Kodu boş geçilemez.")]
        public string Kod { get; set; } = string.Empty;

        [Display(Name = "Fiyat (₺)")]
        [Required(ErrorMessage = "Hisse Fiyatı boş geçilemez.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hisse Fiyatı 0'dan büyük olmalıdır.")]
        public decimal Fiyat { get; set; }

        [Display(Name = "Miktar (Lot)")]
        [Required(ErrorMessage = "Hisse Miktarı boş geçilemez.")]
        [Range(1, int.MaxValue, ErrorMessage = "Hisse Miktarı en az 1 olmalıdır.")]
        public int Miktar { get; set; }

        [Display(Name = "Sektör")]
        public string? Sektor { get; set; }

        [Display(Name = "Günlük Değişim (%)")]
        [Required(ErrorMessage = "Günlük değişim zorunludur.")]
        [Range(-100, 100, ErrorMessage = "Günlük Değişim -100 ile 100 arasında olmalıdır.")]
        public decimal GunlukDegisim { get; set; }
    }
}