using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Sohbet mantığını kapsülleyen servis: konuşma geçmişini tutar, her mesajda sistem talimatı ve geçmişten
/// bağlam oluşturup modele gönderir, cevabı geçmişe ekler, hata durumunda geçmişi tutarlı bırakır.
/// Form yalnızca bu sınıfla konuşur; HttpClient, JSON veya Ollama ayrıntılarını bilmez.
/// </summary>
public sealed class ChatServisi : IDisposable
{
    /// <summary>Modele bağlam olarak gönderilen en fazla geçmiş mesaj sayısı (varsayılan).</summary>
    public const int VarsayilanBaglamMesajSayisi = 20;

    /// <summary>Tek bir kullanıcı mesajının en fazla uzunluğu.</summary>
    public const int MaksimumMesajUzunlugu = 4000;

    /// <summary>
    /// Her sistem talimatının sonuna eklenen güvenlik notu: uygulama yalnızca yasal ve eğitsel amaçla kullanılır.
    /// </summary>
    public const string GuvenlikTalimati =
        "Yasa dışı, zararlı, nefret içeren veya istismar amaçlı içerik üretme; böyle bir istek gelirse kibarca reddet.";

    private readonly ILlmIstemcisi _istemci;
    private int _baglamMesajSayisi = VarsayilanBaglamMesajSayisi;

    public ChatServisi(ILlmIstemcisi istemci)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
    }

    /// <summary>Konuşma geçmişi.</summary>
    public KonusmaGecmisi Gecmis { get; } = new();

    /// <summary>Kullanılan model (ör. "qwen2.5:7b").</summary>
    public string? Model { get; set; }

    /// <summary>Botun rolünü belirleyen sistem talimatı. Bir sonraki mesajdan itibaren geçerli olur.</summary>
    public string SistemTalimati { get; set; } = HazirRoller.GenelAsistan.SistemTalimati;

    /// <summary>Modele bağlam olarak gönderilecek en fazla geçmiş mesaj sayısı (2-200).</summary>
    public int BaglamMesajSayisi
    {
        get => _baglamMesajSayisi;
        set => _baglamMesajSayisi = Math.Clamp(value, 2, 200);
    }

    /// <summary>Bir cevap beklenirken true olur.</summary>
    public bool YanitBekleniyor { get; private set; }

    public string ServisAdi => _istemci.ServisAdi;

    public string ServisAdresi => _istemci.Adres;

    public Task<IReadOnlyList<ModelBilgisi>> ModelleriGetirAsync(CancellationToken iptal = default) =>
        _istemci.ModelleriGetirAsync(iptal);

    /// <summary>
    /// Kullanıcı mesajını geçmişe ekler, bağlamla birlikte modele gönderir ve cevabı geçmişe ekler.
    /// </summary>
    /// <param name="metin">Kullanıcının mesajı.</param>
    /// <param name="parcaGeldi">Cevap parça parça geldikçe çağrılır (arayüzde canlı göstermek için).</param>
    /// <param name="iptal">"Durdur" işlemi.</param>
    /// <exception cref="ChatException">Mesaj geçersizse veya servis hata verirse. Bu durumda cevap alınamayan
    /// kullanıcı mesajı geçmişten geri alınır; iptalde ise o ana kadar gelen yarım cevap korunur.</exception>
    public async Task<ChatYaniti> GonderAsync(string metin, IProgress<string>? parcaGeldi = null, CancellationToken iptal = default)
    {
        string temizMetin = (metin ?? string.Empty).Trim();
        if (temizMetin.Length == 0)
        {
            throw new ChatException(ChatHataTuru.GecersizMesaj, "Boş mesaj gönderilemez.", "Mesaj kutusuna bir şeyler yazın.");
        }

        if (temizMetin.Length > MaksimumMesajUzunlugu)
        {
            throw new ChatException(ChatHataTuru.GecersizMesaj,
                $"Mesaj çok uzun ({temizMetin.Length} karakter). En fazla {MaksimumMesajUzunlugu} karakter gönderilebilir.",
                "Mesajı kısaltın veya birkaç parçaya bölerek gönderin.");
        }

        if (string.IsNullOrWhiteSpace(Model))
        {
            throw new ChatException(ChatHataTuru.ModelSecilmedi, "Henüz bir model seçilmedi.",
                "Ollama açıksa Sohbet > Modelleri Yenile (F5) ile listeyi yükleyip bir model seçin. Hiç model yoksa " +
                "komut satırında örneğin \"ollama pull qwen2.5:7b\" çalıştırın.");
        }

        if (YanitBekleniyor)
        {
            throw new ChatException(ChatHataTuru.Mesgul, "Önceki mesajın cevabı hâlâ bekleniyor.",
                "Cevabın bitmesini bekleyin veya \"Durdur\" butonuna basın.");
        }

        string model = Model;
        var kullaniciMesaji = new ChatMesaji(MesajRolu.Kullanici, temizMetin);
        Gecmis.Ekle(kullaniciMesaji);
        YanitBekleniyor = true;

        try
        {
            IReadOnlyList<ChatMesaji> baglam = Gecmis.BaglamOlustur(TamSistemTalimati(), BaglamMesajSayisi);
            ChatYaniti yanit = await _istemci.SohbetEtAsync(model, baglam, parcaGeldi, iptal);

            if (string.IsNullOrWhiteSpace(yanit.Icerik))
            {
                throw new ChatException(ChatHataTuru.GecersizYanit, "Model boş bir cevap döndürdü.",
                    "Mesajı farklı bir şekilde yazıp tekrar deneyin veya başka bir model seçin.");
            }

            Gecmis.Ekle(new ChatMesaji(MesajRolu.Asistan, yanit.Icerik.Trim(), yanit.Model));
            return yanit;
        }
        catch (ChatException ex) when (ex.Tur == ChatHataTuru.Iptal && !string.IsNullOrWhiteSpace(ex.KismiYanit))
        {
            // Kullanıcı durdurdu ama cevabın bir kısmı gelmişti: soru ve yarım cevap bağlamda kalsın.
            Gecmis.Ekle(new ChatMesaji(MesajRolu.Asistan, ex.KismiYanit.Trim(), model) { YaridaKesildi = true });
            throw;
        }
        catch
        {
            // Cevap alınamadı: geçmişte cevapsız bir kullanıcı mesajı kalmasın.
            Gecmis.SonMesajiGeriAl(kullaniciMesaji);
            throw;
        }
        finally
        {
            YanitBekleniyor = false;
        }
    }

    /// <summary>Konuşma geçmişini temizler (yeni sohbet).</summary>
    public void GecmisiTemizle()
    {
        if (YanitBekleniyor)
        {
            throw new ChatException(ChatHataTuru.Mesgul, "Cevap beklenirken geçmiş temizlenemez.", "Önce \"Durdur\" butonuna basın.");
        }

        Gecmis.Temizle();
    }

    /// <summary>Sohbeti (mesajlar, model, sistem talimatı) JSON dosyasına kaydeder.</summary>
    public void SohbetiKaydet(string dosyaYolu) => Gecmis.JsonOlarakKaydet(dosyaYolu, Model, SistemTalimati);

    /// <summary>Sohbeti düz metin (.txt) olarak dışa aktarır.</summary>
    public void MetinOlarakDisaAktar(string dosyaYolu) => Gecmis.MetinOlarakKaydet(dosyaYolu, Model, SistemTalimati);

    /// <summary>JSON dosyasındaki sohbeti yükler; dosyadaki sistem talimatını geri getirir.</summary>
    /// <returns>Dosyanın içeriği (form, dosyadaki modeli seçebilsin diye).</returns>
    public SohbetDosyasi SohbetiYukle(string dosyaYolu)
    {
        if (YanitBekleniyor)
        {
            throw new ChatException(ChatHataTuru.Mesgul, "Cevap beklenirken sohbet dosyası açılamaz.", "Önce \"Durdur\" butonuna basın.");
        }

        SohbetDosyasi dosya = Gecmis.JsonDosyasindanYukle(dosyaYolu);
        if (dosya.SistemTalimati is not null)
        {
            SistemTalimati = dosya.SistemTalimati;
        }

        return dosya;
    }

    public void Dispose()
    {
        (_istemci as IDisposable)?.Dispose();
    }

    private string TamSistemTalimati() =>
        string.IsNullOrWhiteSpace(SistemTalimati) ? GuvenlikTalimati : $"{SistemTalimati.Trim()}\n\n{GuvenlikTalimati}";
}
