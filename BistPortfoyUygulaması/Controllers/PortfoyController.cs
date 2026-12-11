using Microsoft.AspNetCore.Mvc;

namespace BistPortfoyUygulaması.Controllers
{
    public class PortfoyController : Controller
    {
        public IActionResult Index()
        {
            return Content("Portföy Sayfasına Hoşgeldiniz Portföy listeleniyor");
        }
        public IActionResult Detay(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound("Geçersiz portföy ID");
            }
            else
            {
                return Content($"Portföy Detay Sayfasına Hoşgeldiniz Portföy Id: {id}");
            }
        }
        public IActionResult Ara(string? kod, int sayfa = 1)
        {
            return Content($"Portföy Arama Sayfasına Hoşgeldiniz Portföy Kod: {kod} Sayfa: {sayfa}");
        }
        public IActionResult Al(string? kod, int adet = 1)
        {
            if ( string.IsNullOrWhiteSpace(kod) || adet<=0)
                        {
                    return        BadRequest("Geçersiz portföy kodu veya adet");
            }
            return Content($"Portföy Alış Sayfasına Hoşgeldiniz Portföy Kod: {kod} Adet: {adet}");
        }
        public IActionResult Sat(string? kod, int adet = 1)
        {
            if ( string.IsNullOrWhiteSpace(kod) || adet<=0)
            {
                return BadRequest("Geçersiz portföy kodu veya adet");
            }
            return Content($"Portföy Satış Sayfasına Hoşgeldiniz Portföy Kod: {kod} Adet: {adet}");
        }
        public IActionResult IslemGecmisi(string? kod, int sayfa = 1)
        {
            return Content($"İşlem Geçmiş Sayfasına Hoşgeldiniz Portföy Kod: {kod} Sayfa: {sayfa}");
        }

    }
    
}
