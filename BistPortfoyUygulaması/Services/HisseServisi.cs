using BistPortfoyUygulaması.Models;
using Microsoft.AspNetCore.Mvc;

namespace BistPortfoyUygulaması.Services
{
    public class HisseServisi : IHisseServisi
    {

        private readonly List<Hisse> _hisseler = new()
        {
            new Hisse { Id = 1, Kod = "ASTOR", Ad = "Astor Enerji", Fiyat = 100.0m, Sektor = "Endüstri", GunlukDegisim = 1.0m, Hacim = 1000.0m, PiyasaDegeri = 100000.0m, DolasimdakiLot = 1000L, FiiliDolasimOrani = 50.0m, FKOrani = 1.5m, PDDD = 2.0m, TemettuVerimi = 5.0m, YillikEnYuksek = 120.0m, YillikEnDusuk = 80.0m },
            new Hisse { Id = 2, Kod = "THYAO", Ad = "Türk Hava Yolları", Fiyat = 200.0m, Sektor = "Ulaştırma", GunlukDegisim = 2.0m, Hacim = 2000.0m, PiyasaDegeri = 200000.0m, DolasimdakiLot = 2000L, FiiliDolasimOrani = 60.0m, FKOrani = 2.5m, PDDD = 3.0m, TemettuVerimi = 6.0m, YillikEnYuksek = 240.0m, YillikEnDusuk = 160.0m },
            new Hisse { Id = 3, Kod = "TUPRS", Ad = "Tüpraş", Fiyat = 150.0m, Sektor = "Enerji", GunlukDegisim = -3.0m, Hacim = 1500.0m, PiyasaDegeri = 150000.0m, DolasimdakiLot = 1500L, FiiliDolasimOrani = 40.0m, FKOrani = 1.2m, PDDD = 1.5m, TemettuVerimi = 4.0m, YillikEnYuksek = 180.0m, YillikEnDusuk = 120.0m },
            new Hisse { Id = 4, Kod = "AKBNK", Ad = "Akbank", Fiyat = 300.0m, Sektor = "Finans", GunlukDegisim = 2.0m, Hacim = 3000.0m, PiyasaDegeri = 300000.0m, DolasimdakiLot = 3000L, FiiliDolasimOrani = 70.0m, FKOrani = 3.5m, PDDD = 4.0m, TemettuVerimi = 7.0m, YillikEnYuksek = 360.0m, YillikEnDusuk = 240.0m }
        };
        public List<Hisse> TumHisseleriGetir()
        {
            return _hisseler;
        }
        public string HisseKontrol(string? kod, string? ad)
        {
            if (!string.IsNullOrWhiteSpace(kod) &&
                _hisseler.Any(h => h.Kod.Equals(kod.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                return "KOD_MEVCUT";
            }

            if (!string.IsNullOrWhiteSpace(ad) &&
                _hisseler.Any(h => h.Ad.Equals(ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                return "AD_MEVCUT";
            }

            return "OK";
        }
        public void HisseSil(string? kod)
        {
            if (string.IsNullOrWhiteSpace(kod))
            {
                return;
            }

            var silinecekHisse = _hisseler.FirstOrDefault(h =>
                h.Kod.Equals(kod.Trim(), StringComparison.CurrentCultureIgnoreCase));

            if (silinecekHisse != null)
            {
                _hisseler.Remove(silinecekHisse);
            }
        }

        public Hisse? HisseGetir(int id)
        {
            return _hisseler.FirstOrDefault(h => h.Id == id);
        }
        public void HisseEkle(Hisse yeniHisse)
        {
            yeniHisse.Id = _hisseler.Max(h => h.Id) + 1; // Yeni hisseye benzersiz bir Id atama
            _hisseler.Add(yeniHisse);
        }
    }
}