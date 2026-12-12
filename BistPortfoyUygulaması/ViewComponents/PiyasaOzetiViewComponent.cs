using Microsoft.AspNetCore.Mvc;
using BistPortfoyUygulaması.Services;
namespace BistPortfoyUygulaması.ViewComponents
{
    public class PiyasaOzetiViewComponent:ViewComponent
    {
        private readonly IHisseServisi hisseServisi;
    public PiyasaOzetiViewComponent(IHisseServisi hisseServisi)
        {
            this.hisseServisi = hisseServisi;
        }
        public IViewComponentResult Invoke()
        {
         var hisseler= hisseServisi.TumHisseleriGetir();
            return View(hisseler);  
        }


    }
}
