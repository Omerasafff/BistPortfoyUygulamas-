using BistPortfoyUygulaması.Services;
using Microsoft.AspNetCore.Mvc;

namespace BistPortfoyUygulaması.ViewComponents
{
    public class IzlemeSayaciViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var izlemeListesi = HttpContext.Session.NesneOku<List<string>>("IzlemeListesi") ?? new List<string>();
            return View(izlemeListesi.Count);
        }
    }
}