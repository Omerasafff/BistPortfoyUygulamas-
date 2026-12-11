using Microsoft.AspNetCore.Mvc;   
using BistPortfoyUygulaması.Services;
namespace BistPortfoyUygulaması.Controllers
{
    public class HisseController: Controller
    {
        private readonly IHisseServisi _hisseServisi;
        public HisseController(IHisseServisi hisseServisi)
        {
           _hisseServisi = hisseServisi;
        }


        public IActionResult Index()
        {
            return Content($"Hisse Sayfasına Hoşgeldiniz Hisseler listeleniyor: {_hisseServisi.TumHisseleriGetir()}");
        }


        public IActionResult Detay(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound("Geçersiz hisse ID");
            }
            else
            {
                return Content($"Hisse Detay Sayfasına Hoşgeldiniz Hisse Id: {id}");
            }
        }
        public IActionResult Ara(string? kod, int sayfa = 1)
        {
            return Content($"Hisse Arama Sayfasına Hoşgeldiniz Hisse Kod: {kod} Sayfa: {sayfa}");
        }

    }
}
