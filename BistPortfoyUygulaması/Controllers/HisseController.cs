using Microsoft.AspNetCore.Mvc;
using BistPortfoyUygulaması.Services;
using BistPortfoyUygulaması.Models;
using BistPortfoyUygulaması.ViewModels;
namespace BistPortfoyUygulaması.Controllers
{
    public class HisseController : Controller
    {
        private readonly IHisseServisi _hisseServisi;
        public HisseController(IHisseServisi hisseServisi)
        {
            _hisseServisi = hisseServisi;
        }


        public IActionResult Index()
        {
            List<Hisse> hisseler = _hisseServisi.TumHisseleriGetir();
            return View(hisseler);

        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(HisseEkleVM hisse)
        {
            string kontrol = _hisseServisi.HisseKontrol(hisse.Kod);
            if (kontrol != "OK")
            {
                ModelState.AddModelError(string.Empty, kontrol);
            }
            if (!ModelState.IsValid)
            {
                return View(hisse);
            }

            Hisse yeniHisse = new Hisse
            {
                Ad = hisse.Ad,
                Kod = hisse.Kod.ToUpper(),
                Fiyat = hisse.Fiyat.Value,
                Miktar = hisse.Miktar.Value,
                Sektor = hisse.Sektor,
                GunlukDegisim = hisse.GunlukDegisim.Value
            };
            _hisseServisi.HisseEkle(yeniHisse);
            TempData["BasariliMesaj"] = $"{yeniHisse.Ad} ({yeniHisse.Kod}) başarıyla eklendi.";
            return RedirectToAction("Index");
        }
        public IActionResult Detay(int? id)
        {



            if (id == null || id <= 0)
            {
                return NotFound("Geçersiz hisse ID");
            }
            else
            {
                var hisse = _hisseServisi.HisseGetir(id.Value);
                if (hisse == null)
                {
                    return NotFound("Hisse bulunamadı");
                }
                else
                {
                    return View(hisse);
                }

            }
        }
        public IActionResult Ara(string? kod, int sayfa = 1)
        {
            return Content($"Hisse Arama Sayfasına Hoşgeldiniz Hisse Kod: {kod} Sayfa: {sayfa}");
        }
        public IActionResult PiyasaOzeti()
        {
            return View();

        }
    }
}
