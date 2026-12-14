using BistPortfoyUygulaması.Attributes;
using System.ComponentModel.DataAnnotations;

namespace BistPortfoyUygulaması.ViewModels
{
    public class HisseEkleVM : IValidatableObject
    {
        [Display(Name = "Hisse Adı")]
        [BuyukHarfleBaslar(ErrorMessage = "{0} büyük harfle başlamalıdır.")]
        [Required(ErrorMessage = "{0} boş geçilemez.")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Hisse Kodu")]
        [Required(ErrorMessage = "{0} boş geçilemez.")]
        [RegularExpression(@"^[A-Za-z]{3,6}$", ErrorMessage = "Kod 3-6 harften oluşmalıdır.")]
        public string Kod { get; set; } = string.Empty;

        [Display(Name = "Fiyat (₺)")]
        [Required(ErrorMessage = "{0} boş geçilemez.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "{0} {1}'dan büyük olmalıdır.")]
        public decimal? Fiyat { get; set; }

        [Display(Name = "Miktar (Lot)")]
        [Required(ErrorMessage = "{0} boş geçilemez.")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} en az {1} olmalıdır.")]
        public int? Miktar { get; set; }

        [Display(Name = "Sektör")]
        public string? Sektor { get; set; }

        [Display(Name = "Günlük Değişim (%)")]
        [Required(ErrorMessage = "{0} boş geçilemez.")]
        [Range(-100, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
        public decimal? GunlukDegisim { get; set; }
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                if (Fiyat.HasValue && Miktar.HasValue && Fiyat.Value < 1m && Miktar.Value < 100)
                {
                    yield return new ValidationResult(
                        "Fiyatı 1,00 ₺ altında olan hisselerde en az 100 lot girilmelidir.",
                        [nameof(Fiyat), nameof(Miktar)]
                    );
                }
            }
        }
    }

