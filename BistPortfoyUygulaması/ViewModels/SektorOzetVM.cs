
namespace BistPortfoyUygulaması.ViewModels
{
    public class SektorOzetVM
    {
        public string SektorAdi { get; set; } = string.Empty;
        public int HisseSayisi { get; set; }
        public decimal ToplamHacim { get; set; }
        public decimal OrtalamaFiyat { get; internal set; }
    }
}
