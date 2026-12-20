using System.Text.Json;

namespace Chatbot.Services;

/// <summary>
/// Kişisel ayarlar. Repoya YÜKLENMEYEN "appsettings.local.json" dosyasından okunur (.gitignore ile hariç
/// tutulur). Dosya yoksa varsayılan ayarlar kullanılır. Örnek içerik için "appsettings.example.json" dosyasına bakın.
/// </summary>
public sealed class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.local.json";

    /// <summary>Ollama adresi. Boşsa http://localhost:11434/ kullanılır.</summary>
    public string? OllamaAdresi { get; set; }

    /// <summary>Açılışta seçilecek model (yüklüyse). Boşsa listedeki ilk model seçilir.</summary>
    public string? VarsayilanModel { get; set; }

    /// <summary>Bir cevabın tamamı için beklenecek en uzun süre (saniye). Boşsa 180.</summary>
    public int? ZamanAsimiSaniye { get; set; }

    /// <summary>Modele bağlam olarak gönderilecek en fazla geçmiş mesaj sayısı. Boşsa 20.</summary>
    public int? BaglamMesajSayisi { get; set; }

    /// <summary>Ayar dosyası okunurken bir sorun olduysa açıklaması (form uyarı olarak gösterir).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string? Uyari { get; private set; }

    public static UygulamaAyarlari Yukle()
    {
        string dosya = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(dosya))
        {
            return new UygulamaAyarlari();
        }

        try
        {
            var secenekler = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip };
            return JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(dosya), secenekler) ?? new UygulamaAyarlari();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Bozuk ayar dosyası uygulamayı durdurmaz; varsayılanlarla devam edilir.
            return new UygulamaAyarlari { Uyari = $"{DosyaAdi} okunamadı, varsayılan ayarlar kullanılıyor ({ex.Message})." };
        }
    }
}
