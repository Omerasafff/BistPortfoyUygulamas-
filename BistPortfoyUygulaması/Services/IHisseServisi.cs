using BistPortfoyUygulaması.Models;
namespace BistPortfoyUygulaması.Services
{
    public interface IHisseServisi
    {
           List<Hisse> TumHisseleriGetir();
        Hisse? HisseGetir(int id);
        string HisseKontrol(string? kod);
        void HisseEkle(Hisse yeniHisse);
    }
}
