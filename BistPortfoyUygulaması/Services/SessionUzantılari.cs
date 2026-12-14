using System.Text.Json;

namespace BistPortfoyUygulaması.Services
{
    public static class SessionUzantilari
    {
        // Verilen listeyi veya nesneyi JSON metnine çevirip Session'a kaydeder
        public static void NesneYaz<T>(this ISession session, string anahtar, T deger)
        {
            string jsonMetni = JsonSerializer.Serialize(deger);
            session.SetString(anahtar, jsonMetni);
        }

        // Session'da JSON olarak tutulan metni okuyup tekrar eski tipine (ör. List<string>) dönüştürür
        public static T? NesneOku<T>(this ISession session, string anahtar)
        {
            string? jsonMetni = session.GetString(anahtar);
            if (string.IsNullOrEmpty(jsonMetni))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(jsonMetni);
        }
    }
} 
//json metıne cevırıp sessıona kaydedıyoz tekrar donmeyı unutma buraya
