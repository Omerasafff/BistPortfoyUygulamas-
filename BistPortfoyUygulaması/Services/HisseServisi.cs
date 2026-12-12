using BistPortfoyUygulaması.Models;

namespace BistPortfoyUygulaması.Services
{
    public class HisseServisi : IHisseServisi
    {
      
        private readonly List<Hisse> _hisseler = new()
        {
            new Hisse { Id = 1, Kod = "ASTOR", Ad = "Astor Enerji", Fiyat = 100.0m, Sektor = "Endüstri", GunlukDegisim = 1.0m },
            new Hisse { Id = 2, Kod = "THYAO", Ad = "Türk Hava Yolları", Fiyat = 200.0m, Sektor = "Ulaştırma", GunlukDegisim = 2.0m },
            new Hisse { Id = 3, Kod = "TUPRS", Ad = "Tüpraş", Fiyat = 150.0m, Sektor = "Enerji", GunlukDegisim = -3.0m },
            new Hisse { Id = 4, Kod = "AKBNK", Ad = "Akbank", Fiyat = 300.0m, Sektor = "Finans", GunlukDegisim = 2.0m }
        };

        public List<Hisse> TumHisseleriGetir()
        {
            return _hisseler;
        }

        public Hisse? HisseGetir(int id)
        {
            return _hisseler.FirstOrDefault(h => h.Id == id);
        }
    }
}