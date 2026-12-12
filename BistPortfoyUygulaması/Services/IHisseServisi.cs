using BistPortfoyUygulaması.Models;
namespace BistPortfoyUygulaması.Services
{
    public interface IHisseServisi
    {
           List<Hisse> TumHisseleriGetir();
        Hisse? HisseGetir(int id);
        void HisseEkle(Hisse yeniHisse);
    }
}
