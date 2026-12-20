namespace Chatbot.Models;

/// <summary>
/// "Sohbeti Kaydet" ile yazılan JSON dosyasının yapısı. Dosya açıldığında mesajlar, model ve
/// sistem talimatı geri yüklenir.
/// </summary>
public sealed class SohbetDosyasi
{
    public const int GuncelSurum = 1;

    public int Surum { get; set; } = GuncelSurum;

    public DateTime KayitZamani { get; set; } = DateTime.Now;

    public string? Model { get; set; }

    public string? SistemTalimati { get; set; }

    public List<ChatMesaji> Mesajlar { get; set; } = new();
}
