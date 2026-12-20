namespace Chatbot.Models;

/// <summary>
/// Bir sohbet mesajını kimin yazdığı. LLM servisleri bu rolleri "system", "user" ve "assistant" adlarıyla bekler.
/// </summary>
public enum MesajRolu
{
    /// <summary>Botun nasıl davranacağını belirleyen sistem talimatı.</summary>
    Sistem,

    /// <summary>Kullanıcının yazdığı mesaj.</summary>
    Kullanici,

    /// <summary>Modelin (botun) cevabı.</summary>
    Asistan,
}

public static class MesajRoluUzantilari
{
    /// <summary>Rolün API'ye gönderilen adı.</summary>
    public static string ApiAdi(this MesajRolu rol) => rol switch
    {
        MesajRolu.Sistem => "system",
        MesajRolu.Kullanici => "user",
        MesajRolu.Asistan => "assistant",
        _ => throw new ArgumentOutOfRangeException(nameof(rol), rol, "Bilinmeyen mesaj rolü."),
    };

    /// <summary>Rolün sohbet penceresinde görünen adı.</summary>
    public static string GorunenAd(this MesajRolu rol) => rol switch
    {
        MesajRolu.Sistem => "Sistem",
        MesajRolu.Kullanici => "Sen",
        MesajRolu.Asistan => "Bot",
        _ => rol.ToString(),
    };
}
