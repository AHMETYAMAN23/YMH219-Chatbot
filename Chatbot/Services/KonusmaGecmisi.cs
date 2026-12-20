using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Konuşma geçmişini bir koleksiyonda (List&lt;ChatMesaji&gt;) tutar. Bot önceki mesajları "hatırlayabilsin" diye
/// her istekte bu geçmişin son mesajları modele bağlam olarak gönderilir. Geçmiş JSON dosyasına kaydedilip
/// tekrar açılabilir veya düz metin olarak dışa aktarılabilir.
/// </summary>
public sealed class KonusmaGecmisi
{
    private static readonly JsonSerializerOptions DosyaJsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly List<ChatMesaji> _mesajlar = new();

    /// <summary>Geçmiş değiştiğinde (ekleme, silme, temizleme, yükleme) tetiklenir.</summary>
    public event EventHandler? Degisti;

    /// <summary>Mesajlar (salt okunur görünüm; değiştirmek için sınıfın metotları kullanılır).</summary>
    public IReadOnlyList<ChatMesaji> Mesajlar => _mesajlar;

    public int Sayi => _mesajlar.Count;

    public bool BosMu => _mesajlar.Count == 0;

    public void Ekle(ChatMesaji mesaj)
    {
        ArgumentNullException.ThrowIfNull(mesaj);
        if (mesaj.Rol == MesajRolu.Sistem)
        {
            throw new ArgumentException("Sistem talimatı geçmişe eklenmez; ChatServisi.SistemTalimati kullanılır.", nameof(mesaj));
        }

        _mesajlar.Add(mesaj);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Verilen mesaj geçmişteki son mesajsa onu siler (ör. cevap alınamayan kullanıcı mesajı).</summary>
    public bool SonMesajiGeriAl(ChatMesaji mesaj)
    {
        if (_mesajlar.Count == 0 || !ReferenceEquals(_mesajlar[^1], mesaj))
        {
            return false;
        }

        _mesajlar.RemoveAt(_mesajlar.Count - 1);
        Degisti?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void Temizle()
    {
        _mesajlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Modele gönderilecek bağlamı oluşturur: en başta sistem talimatı, ardından geçmişin son
    /// <paramref name="maksimumMesaj"/> mesajı. Modellerin bağlam penceresi sınırlı olduğu için çok eski
    /// mesajlar gönderilmez. Bağlam her zaman bir kullanıcı mesajıyla başlar.
    /// </summary>
    public IReadOnlyList<ChatMesaji> BaglamOlustur(string? sistemTalimati, int maksimumMesaj)
    {
        if (maksimumMesaj < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maksimumMesaj), "En az 1 mesaj gönderilmelidir.");
        }

        int baslangic = Math.Max(0, _mesajlar.Count - maksimumMesaj);
        while (baslangic < _mesajlar.Count && _mesajlar[baslangic].Rol != MesajRolu.Kullanici)
        {
            baslangic++;
        }

        var baglam = new List<ChatMesaji>(_mesajlar.Count - baslangic + 1);
        if (!string.IsNullOrWhiteSpace(sistemTalimati))
        {
            baglam.Add(new ChatMesaji(MesajRolu.Sistem, sistemTalimati.Trim()));
        }

        for (int i = baslangic; i < _mesajlar.Count; i++)
        {
            baglam.Add(_mesajlar[i]);
        }

        return baglam;
    }

    /// <summary>Geçmişi, model ve sistem talimatıyla birlikte JSON dosyasına yazar.</summary>
    public void JsonOlarakKaydet(string dosyaYolu, string? model, string? sistemTalimati)
    {
        var dosya = new SohbetDosyasi
        {
            KayitZamani = DateTime.Now,
            Model = model,
            SistemTalimati = sistemTalimati,
            Mesajlar = _mesajlar.ToList(),
        };

        try
        {
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(dosya, DosyaJsonAyarlari), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ChatException(ChatHataTuru.DosyaHatasi, $"Sohbet dosyaya kaydedilemedi: {ex.Message}", ic: ex);
        }
    }

    /// <summary>JSON dosyasındaki sohbeti okur ve geçmişin yerine koyar.</summary>
    /// <returns>Dosyanın tamamı (model ve sistem talimatı da gerekirse kullanılsın diye).</returns>
    public SohbetDosyasi JsonDosyasindanYukle(string dosyaYolu)
    {
        SohbetDosyasi? dosya;
        try
        {
            dosya = JsonSerializer.Deserialize<SohbetDosyasi>(File.ReadAllText(dosyaYolu, Encoding.UTF8), DosyaJsonAyarlari);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ChatException(ChatHataTuru.DosyaHatasi, $"Sohbet dosyası okunamadı: {ex.Message}", ic: ex);
        }
        catch (JsonException ex)
        {
            throw new ChatException(ChatHataTuru.DosyaHatasi,
                "Seçilen dosya bu uygulamanın kaydettiği bir sohbet dosyası değil veya bozuk.", ic: ex);
        }

        if (dosya?.Mesajlar is null)
        {
            throw new ChatException(ChatHataTuru.DosyaHatasi, "Sohbet dosyasında mesaj bulunamadı.");
        }

        _mesajlar.Clear();
        _mesajlar.AddRange(dosya.Mesajlar.Where(m => m.Rol != MesajRolu.Sistem && !string.IsNullOrWhiteSpace(m.Icerik)));
        Degisti?.Invoke(this, EventArgs.Empty);
        return dosya;
    }

    /// <summary>Geçmişi okunabilir düz metne çevirir.</summary>
    public string MetinOlarak(string? model, string? sistemTalimati)
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Sohbet Botu - Konuşma Kaydı");
        sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
        if (!string.IsNullOrWhiteSpace(model))
        {
            sb.AppendLine($"Model: {model}");
        }

        if (!string.IsNullOrWhiteSpace(sistemTalimati))
        {
            sb.AppendLine($"Sistem talimatı: {sistemTalimati}");
        }

        sb.AppendLine(new string('-', 60));
        foreach (ChatMesaji m in _mesajlar)
        {
            sb.AppendLine($"[{m.Zaman:HH:mm}] {m.Rol.GorunenAd()}:");
            sb.AppendLine(m.Icerik + (m.YaridaKesildi ? " (yarıda kesildi)" : string.Empty));
            sb.AppendLine();
        }

        return sb.ToString();
    }

    public void MetinOlarakKaydet(string dosyaYolu, string? model, string? sistemTalimati)
    {
        try
        {
            File.WriteAllText(dosyaYolu, MetinOlarak(model, sistemTalimati), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ChatException(ChatHataTuru.DosyaHatasi, $"Metin dosyası yazılamadı: {ex.Message}", ic: ex);
        }
    }
}
