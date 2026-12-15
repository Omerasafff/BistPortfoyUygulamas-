using BistPortfoyUygulaması.Models;
namespace BistPortfoyUygulaması.ViewModels
{
    public class HisseListeVM
    {
        public List<Hisse> Hisseler { get; set; } = new List<Hisse>();
       public bool IzlemeListesiMi { get; set; }
        public string? SecilenSektor { get; set; }
        public string? Secenek { get; set; }
        public int SayfaNumarasi { get; set; } = 1;
        public List<string> Sektorler { get; set; } = new();
        public int ToplamKayit { get; set; }
        public int ToplamSayfa { get; set; } = 1;
    }

}
