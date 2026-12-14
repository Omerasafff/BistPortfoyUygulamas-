using BistPortfoyUygulaması.Models;
namespace BistPortfoyUygulaması.Services
{
    public interface IHisseServisi
    {
           List<Hisse> TumHisseleriGetir();
        Hisse? HisseGetir(int id);
        void HisseSil(string kod);
        string HisseKontrol(string? kod, string? ad);
        void HisseEkle(Hisse yeniHisse);
    }
}
