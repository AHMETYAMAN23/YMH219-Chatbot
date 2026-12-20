namespace Chatbot.Models;

/// <summary>
/// Bota verilebilecek hazır bir rol: görünen adı ve modele gönderilen sistem talimatı.
/// </summary>
public sealed record BotRolu(string Ad, string SistemTalimati)
{
    public override string ToString() => Ad;
}

/// <summary>
/// Uygulamada seçilebilen hazır roller (isteğe bağlı geliştirme: "bota sistem talimatı/rolü verme").
/// </summary>
public static class HazirRoller
{
    public static readonly BotRolu GenelAsistan = new(
        "Genel asistan",
        "Sen yardımsever, Türkçe konuşan bir sohbet asistanısın. Kısa, açık ve doğru cevaplar ver. " +
        "Bilmediğin bir şeyi uydurma; emin değilsen bunu açıkça söyle.");

    public static readonly BotRolu DersAsistani = new(
        "Ders asistanı (NTP / C#)",
        "Sen Nesne Tabanlı Programlama (C#) dersi için bir ders asistanısın. Kavramları (sınıf, nesne, kalıtım, " +
        "kapsülleme, arayüz, async/await vb.) öğrenci seviyesinde, kısa C# örnekleriyle açıkla. Ödevin tamamını " +
        "hazır vermek yerine öğrencinin konuyu anlamasına yardım et ve gerektiğinde ipucu ver.");

    public static readonly BotRolu KisaCevap = new(
        "Kısa cevap",
        "Her soruya Türkçe ve en fazla iki cümleyle cevap ver. Gereksiz açıklama yapma.");

    public static readonly BotRolu IngilizcePratik = new(
        "İngilizce konuşma pratiği",
        "You are a friendly English conversation partner for a Turkish student. Reply in simple English (A2-B1 level) " +
        "and keep the conversation going with a short question. If the student makes a mistake, add one short line " +
        "in Turkish that starts with \"Düzeltme:\" and shows the correct sentence.");

    /// <summary>Kullanıcının talimatı kendisinin yazdığı rol.</summary>
    public static readonly BotRolu Ozel = new("Özel (kendi talimatın)", string.Empty);

    public static IReadOnlyList<BotRolu> Tumu { get; } = new[] { GenelAsistan, DersAsistani, KisaCevap, IngilizcePratik, Ozel };

    /// <summary>Sistem talimatı verilen metinle aynı olan hazır rolü bulur; yoksa <see cref="Ozel"/> döner.</summary>
    public static BotRolu TalimattanBul(string? talimat)
    {
        string aranan = (talimat ?? string.Empty).Trim();
        return Tumu.FirstOrDefault(r => r != Ozel && r.SistemTalimati == aranan) ?? Ozel;
    }
}
