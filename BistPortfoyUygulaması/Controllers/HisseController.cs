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
            if (!ModelState.IsValid)
            {
                return View(hisse);
            }
            Hisse yeniHisse = new Hisse
            {
                Ad = hisse.Ad,
                Kod = hisse.Kod.ToUpper(),
                Fiyat = hisse.Fiyat,
                Miktar = hisse.Miktar,
                Sektor = hisse.Sektor,
                GunlukDegisim = hisse.GunlukDegisim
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
