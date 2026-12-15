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


        public IActionResult Index(bool IzlemeListesiMi = false,string? SecilenSektor = null,string? Secenek = null,int SayfaNumarasi = 1)
        {
           
            List<Hisse> hisseler = _hisseServisi.TumHisseleriGetir();
            var yeni=Request.Cookies["SonArananHisse"];
            if(yeni != null)
            {
               var sonArananHisse = _hisseServisi.TumHisseleriGetir().FirstOrDefault(h => h.Kod.Equals(yeni, StringComparison.CurrentCultureIgnoreCase));
               ViewBag.SonArananHisse = sonArananHisse;
            }
         
            var izlemeListesi = HttpContext.Session.NesneOku<List<string>>("IzlemeListesi") ?? [];
            ViewBag.IzlemeListesi = izlemeListesi;
            IEnumerable<Hisse> sorgu = hisseler;
            if (IzlemeListesiMi)
            {
                sorgu = sorgu.Where(h => izlemeListesi.Contains(h.Kod));
            }
            if (!string.IsNullOrWhiteSpace(SecilenSektor))
            {
                sorgu = sorgu.Where(h => h.Sektor != null && h.Sektor.Equals(SecilenSektor, StringComparison.CurrentCultureIgnoreCase));
            }
            sorgu = Secenek switch
            {
                "EnYuksek" => sorgu.OrderByDescending(h => h.Fiyat),
                "EnDusuk" => sorgu.OrderBy(h => h.Fiyat),
                _=> sorgu.OrderBy(h => h.Ad)
            };
            int toplamKayit = sorgu.Count();
            int toplamSayfa = Math.Max(1, (int)Math.Ceiling((double)toplamKayit / 10));
            SayfaNumarasi = Math.Clamp(SayfaNumarasi, 1, toplamSayfa);
            sorgu = sorgu.Skip((SayfaNumarasi - 1) * 10).Take(10);
            var vm = new HisseListeVM
            {
                Hisseler = sorgu.ToList(),
                IzlemeListesiMi = IzlemeListesiMi,
                SecilenSektor = SecilenSektor,
                Secenek = Secenek,
                SayfaNumarasi = SayfaNumarasi,
                Sektorler = hisseler.Select(h => h.Sektor).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList(),
                ToplamKayit = toplamKayit,
                ToplamSayfa = toplamSayfa
            };
            return View(vm);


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
                return RedirectToAction(nameof(Index));
            }
            else
            {
                string temizKod = kod.Trim().ToUpper();
                var arama = _hisseServisi.TumHisseleriGetir().FirstOrDefault(h => h.Kod.Equals(temizKod, StringComparison.CurrentCultureIgnoreCase));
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
                    var tumHisseler = _hisseServisi.TumHisseleriGetir();

                    if (!string.IsNullOrWhiteSpace(arama.Sektor))
                    {
                        ViewBag.BenzerHisseler = tumHisseler
                            .Where(h => h.Sektor != null
                                     && h.Sektor.Equals(arama.Sektor, StringComparison.CurrentCultureIgnoreCase)
                                     && !h.Kod.Equals(temizKod, StringComparison.CurrentCultureIgnoreCase))
                            .Take(3)
                            .ToList();
                    }
                    else
                    {
                        ViewBag.BenzerHisseler = new List<Hisse>();
                    }

                    return View(arama);



                }





            }

        }
    /*    public IActionResult Detay(int? id)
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
      */ 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(string kod)
        {
            _hisseServisi.HisseSil(kod);

            TempData["BasariliMesaj"] = $"{kod?.Trim().ToUpper()} portföyden silindi.";
            return RedirectToAction(nameof(Index));
        }
       public IActionResult PiyasaOzeti()
{
    var tumHisseler = _hisseServisi.TumHisseleriGetir();

    var sektorOzetleri = tumHisseler
        .Where(h => !string.IsNullOrWhiteSpace(h.Sektor))
        .GroupBy(h => h.Sektor!)
        .Select(g => new SektorOzetVM
        {
            SektorAdi = g.Key,
            HisseSayisi = g.Count(),
            OrtalamaFiyat = g.Average(h => h.Fiyat), // SektorOzetVM içinde OrtalamaDegisim yazdıysan ikisini aynı isim yap
            ToplamHacim = g.Sum(h => h.Hacim)
        })
        .OrderByDescending(s => s.ToplamHacim)
        .ToList();

    return View(sektorOzetleri);
}
    }
}
