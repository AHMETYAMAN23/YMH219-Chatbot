namespace Chatbot.Services;

/// <summary>
/// Sohbet sırasında oluşabilecek hata türleri. Form, türe göre kullanıcıya uygun mesajı gösterir.
/// </summary>
public enum ChatHataTuru
{
    /// <summary>Servise (Ollama) bağlanılamadı: uygulama kapalı, adres yanlış veya ağ yok.</summary>
    ServiseUlasilamadi,

    /// <summary>Cevap gelirken bağlantı koptu.</summary>
    BaglantiKesildi,

    /// <summary>Belirlenen sürede cevap gelmedi.</summary>
    ZamanAsimi,

    /// <summary>Seçilen model serviste yüklü değil.</summary>
    ModelBulunamadi,

    /// <summary>Hiç model seçilmedi veya serviste hiç model yok.</summary>
    ModelSecilmedi,

    /// <summary>Servis bir hata kodu veya hata mesajı döndürdü.</summary>
    ServisHatasi,

    /// <summary>Servisin cevabı beklenen JSON biçiminde değil ya da boş.</summary>
    GecersizYanit,

    /// <summary>Kullanıcı yanıtı "Durdur" ile kesti.</summary>
    Iptal,

    /// <summary>Gönderilen mesaj boş veya çok uzun.</summary>
    GecersizMesaj,

    /// <summary>Önceki mesajın cevabı beklenirken yeni mesaj gönderilmek istendi.</summary>
    Mesgul,

    /// <summary>Sohbet dosyası okunamadı veya yazılamadı.</summary>
    DosyaHatasi,
}

/// <summary>
/// Sohbet servisinin fırlattığı, kullanıcıya gösterilebilecek Türkçe mesajı ve çözüm önerisini taşıyan hata.
/// Alt katmandaki teknik hatalar (HttpRequestException, JsonException...) bu türe çevrilir; böylece form
/// HttpClient veya JSON ayrıntılarını bilmek zorunda kalmaz.
/// </summary>
public sealed class ChatException : Exception
{
    public ChatException(ChatHataTuru tur, string mesaj, string? cozum = null, Exception? ic = null, string? kismiYanit = null)
        : base(mesaj, ic)
    {
        Tur = tur;
        Cozum = cozum;
        KismiYanit = kismiYanit;
    }

    public ChatHataTuru Tur { get; }

    /// <summary>Kullanıcıya önerilen çözüm (yoksa null).</summary>
    public string? Cozum { get; }

    /// <summary>Hata/iptal anına kadar modelden gelmiş olan metin (varsa).</summary>
    public string? KismiYanit { get; }
}
