using BistPortfoyUygulaması.Models;
namespace BistPortfoyUygulaması.Services
{
    public interface IHisseServisi
    {
           List<Hisse> TumHisseleriGetir();
        Hisse? HisseGetir(int id);
        string HisseKontrol(string? kod);
        void HisseSil(string kod);
        string HisseKontrol(string? kod, string? ad);
        void HisseEkle(Hisse yeniHisse);
    }
}
