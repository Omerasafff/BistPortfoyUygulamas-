using BistPortfoyUygulaması.Models;
using BistPortfoyUygulaması.Services;
using BistPortfoyUygulaması.ViewModels;
using Microsoft.AspNetCore.Mvc;
using static System.Collections.Specialized.BitVector32;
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
            var yeni=Request.Cookies["SonArananHisse"];
            if(yeni != null)
            {
               var sonArananHisse = _hisseServisi.TumHisseleriGetir().FirstOrDefault(h => h.Kod.Equals(yeni, StringComparison.CurrentCultureIgnoreCase));
               ViewBag.SonArananHisse = sonArananHisse;
            }
            ViewBag.IzlemeListesi = HttpContext.Session.NesneOku<List<string>>("IzlemeListesi") ?? [];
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
            string kontrol = _hisseServisi.HisseKontrol(hisse.Kod, hisse.Ad);
            if (kontrol == "KOD_MEVCUT")
            {
                ModelState.AddModelError(nameof(HisseEkleVM.Kod), "Bu hisse kodu portföyde zaten mevcut.");
            }
            else if (kontrol == "AD_MEVCUT")
            {
                ModelState.AddModelError(nameof(HisseEkleVM.Ad), "Bu şirket adı portföyde zaten mevcut.");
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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IzlemeListesiDegistir(string kod)
        {
            // 1. Kapı kontrolü: Kod boşsa veya portföyde böyle bir hisse yoksa işlem yapmadan dön
            if (string.IsNullOrWhiteSpace(kod) ||
                !_hisseServisi.TumHisseleriGetir().Any(h => h.Kod.Equals(kod.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                return RedirectToAction(nameof(Index));
            }

            string temizKod = kod.Trim().ToUpper();

            
            var izlemeListesi = HttpContext.Session.NesneOku<List<string>>("IzlemeListesi") ?? new List<string>();

            // 3. Listede zaten varsa çıkar, yoksa ekle
            if (izlemeListesi.Contains(temizKod))
            {
                izlemeListesi.Remove(temizKod);
                TempData["BasariliMesaj"] = $"{temizKod} izleme listesinden çıkarıldı.";
            }
            else
            {
                izlemeListesi.Add(temizKod);
                TempData["BasariliMesaj"] = $"{temizKod} izleme listesine eklendi.";
            }

            // 4. Değişen listeyi Session'a mutlaka geri yaz
            HttpContext.Session.NesneYaz("IzlemeListesi", izlemeListesi);

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Detay(string kod)
        {
            if (string.IsNullOrWhiteSpace(kod))
            {
              return   RedirectToAction(nameof(Index));
            }
            else
            {
                string temizKod = kod.Trim().ToUpper();
              var  arama= _hisseServisi.TumHisseleriGetir().FirstOrDefault(h => h.Kod.Equals(temizKod, StringComparison.CurrentCultureIgnoreCase));
                if (arama == null)
                {
                    TempData["HataMesaji"] = $"{temizKod} kodlu hisse portföyde bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    Response.Cookies.Append("SonArananHisse", temizKod, new CookieOptions
                    {
                        SameSite = SameSiteMode.Lax,
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddDays(7),
                    });
                    
                        return View(arama);
                    
                }



            }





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
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(string kod)
        {
            _hisseServisi.HisseSil(kod);

            TempData["BasariliMesaj"] = $"{kod?.Trim().ToUpper()} portföyden silindi.";
            return RedirectToAction(nameof(Index));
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
