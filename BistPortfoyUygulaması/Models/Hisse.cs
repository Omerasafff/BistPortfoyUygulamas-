
using System.ComponentModel.DataAnnotations;

namespace BistPortfoyUygulaması.Models
 
{
    public class Hisse
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Hisse Adı boş geçilemez.")]
public string Ad { get; set; } = string.Empty;
        [Required(ErrorMessage = "Hisse Kodu boş geçilemez.")]
public string Kod { get; set; } = string.Empty;
        [Required(ErrorMessage = "Hisse Fiyatı boş geçilemez."), Range(0.01, double.MaxValue, ErrorMessage = "Hisse Fiyatı 0'dan büyük olmalıdır.")]
        public decimal Fiyat { get; set; }
        [Required(ErrorMessage = "Hisse Miktarı boş geçilemez."), Range(0, int.MaxValue, ErrorMessage = "Hisse Miktarı 0'dan büyük veya eşit olmalıdır.")]
        public int Miktar { get; set; } 
        
        public string? Sektor { get; set; }
        [Required, Range(-100, 100, ErrorMessage = "Hisse Günlük Değişim -100 ile 100 arasında olmalıdır.")]
        public decimal GunlukDegisim { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Hisse Hacmi 0'dan büyük olmalıdır.")]
        public decimal Hacim { get; set; } = 0.0m;
        [Range(0, double.MaxValue, ErrorMessage = "Piyasa Değeri 0'dan büyük olmalıdır.")]
        public decimal PiyasaDegeri { get; set; } = 0;
        [Range(0, double.MaxValue, ErrorMessage = "Hisse Dolaşımdaki Lot 0'dan büyük olmalıdır.")]
        public long  DolasimdakiLot { get; set; }
        [Range(0,100 , ErrorMessage = "Hisse Fiili Dolaşım Oranı 0 ile 100 arasında olmalıdır.")]
        public decimal FiiliDolasimOrani { get; set; }
        [Range(double.MinValue, double.MaxValue)]
        public decimal FKOrani { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Hisse PDDD 0'dan büyük olmalıdır.")]
        public decimal PDDD { get; set; }
        [Range(0, 100, ErrorMessage = "Temettü Verimi 0 ile 100 arasında olmalıdır.")]
        public decimal TemettuVerimi { get; set; }
        [Range(0, double.MaxValue)]
        public decimal YillikEnYuksek { get; set; }
        [Range(0, double.MaxValue)]
        public decimal YillikEnDusuk { get; set; }
    }
}
