namespace Chatbot.Models;

/// <summary>
/// Konuşma geçmişindeki tek bir mesaj. Geçmiş JSON dosyasına bu sınıfla yazılır ve okunur.
/// </summary>
public sealed class ChatMesaji
{
    public ChatMesaji()
    {
    }

    public ChatMesaji(MesajRolu rol, string icerik, string? model = null)
    {
        Rol = rol;
        Icerik = icerik;
        Model = model;
    }

    public MesajRolu Rol { get; set; }

    public string Icerik { get; set; } = string.Empty;

    public DateTime Zaman { get; set; } = DateTime.Now;

    /// <summary>Bot mesajında cevabı üreten modelin adı (kullanıcı mesajında boştur).</summary>
    public string? Model { get; set; }

    /// <summary>Kullanıcı yanıtı "Durdur" ile kestiyse true olur; mesaj yarım kalmıştır.</summary>
    public bool YaridaKesildi { get; set; }

    public override string ToString() => $"[{Zaman:HH:mm}] {Rol.GorunenAd()}: {Icerik}";
}
