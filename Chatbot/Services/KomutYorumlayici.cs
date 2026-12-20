namespace Chatbot.Services;

public enum KomutTuru
{
    /// <summary>Mesaj bir komut değil; modele gönderilecek.</summary>
    Yok,
    Temizle,
    Yardim,
    Model,
    Rol,
    Kaydet,
    Bilinmeyen,
}

/// <summary>Çözümlenmiş sohbet komutu ve (varsa) argümanı. Ör. "/model qwen2.5:7b" → (Model, "qwen2.5:7b").</summary>
public readonly record struct Komut(KomutTuru Tur, string Arguman, string Ad);

/// <summary>
/// Mesaj kutusuna yazılan "/" ile başlayan komutları çözümler (ör. "/temizle" geçmişi temizler).
/// </summary>
public static class KomutYorumlayici
{
    public const string YardimMetni =
        "Kullanılabilen komutlar:\n" +
        "  /temizle         Konuşma geçmişini temizler (yeni sohbet). Kısayol: Ctrl+L\n" +
        "  /model <ad>      Modeli değiştirir. Örnek: /model qwen2.5:7b  (ad yazılmazsa yüklü modeller listelenir)\n" +
        "  /rol <ad|no>     Bot rolünü değiştirir. Örnek: /rol 2  veya  /rol ders  (ad yazılmazsa roller listelenir)\n" +
        "  /kaydet          Sohbeti dosyaya kaydeder. Kısayol: Ctrl+S\n" +
        "  /yardim          Bu listeyi gösterir. Kısayol: F1\n" +
        "Enter: gönder · Shift+Enter: yeni satır · Esc: cevabı durdur";

    public static Komut Coz(string? metin)
    {
        string temiz = (metin ?? string.Empty).Trim();
        if (!temiz.StartsWith('/') || temiz.Length == 1)
        {
            return new Komut(KomutTuru.Yok, string.Empty, string.Empty);
        }

        int bosluk = temiz.IndexOfAny(new[] { ' ', '\t', '\n' });
        string ad = (bosluk < 0 ? temiz[1..] : temiz[1..bosluk]).ToLowerInvariant();
        string arguman = bosluk < 0 ? string.Empty : temiz[(bosluk + 1)..].Trim();

        KomutTuru tur = ad switch
        {
            "temizle" or "clear" or "yeni" => KomutTuru.Temizle,
            "yardim" or "yardım" or "help" or "komutlar" => KomutTuru.Yardim,
            "model" => KomutTuru.Model,
            "rol" or "role" => KomutTuru.Rol,
            "kaydet" or "save" => KomutTuru.Kaydet,
            _ => KomutTuru.Bilinmeyen,
        };

        return new Komut(tur, arguman, ad);
    }
}
