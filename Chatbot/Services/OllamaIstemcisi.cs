using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Bilgisayarda yerel çalışan Ollama (https://ollama.com) servisine HttpClient ile bağlanan istemci.
/// <list type="bullet">
/// <item>GET  /api/tags : yüklü modelleri listeler.</item>
/// <item>POST /api/chat : mesaj listesini JSON gövdeyle gönderir; cevap akış (stream) olarak satır satır gelir.</item>
/// </list>
/// Ağ, zaman aşımı ve JSON hataları anlaşılır bir <see cref="ChatException"/>'a çevrilir.
/// </summary>
public sealed class OllamaIstemcisi : ILlmIstemcisi, IDisposable
{
    public const string VarsayilanAdres = "http://localhost:11434/";

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    private static readonly TimeSpan ModelListesiZamanAsimi = TimeSpan.FromSeconds(10);

    private readonly HttpClient _http;
    private readonly bool _httpBizim;
    private readonly TimeSpan _zamanAsimi;

    /// <param name="adres">Ollama adresi (varsayılan http://localhost:11434/).</param>
    /// <param name="zamanAsimi">Bir cevabın tamamı için beklenecek en uzun süre (varsayılan 180 sn). Model ilk
    /// kullanımda belleğe yüklenirken ilk cevap uzun sürebildiği için bu süre geniş tutulur.</param>
    /// <param name="http">Dışarıdan verilen HttpClient (verilmezse istemci kendi nesnesini oluşturur).</param>
    public OllamaIstemcisi(string? adres = null, TimeSpan? zamanAsimi = null, HttpClient? http = null)
    {
        string temizAdres = string.IsNullOrWhiteSpace(adres) ? VarsayilanAdres : adres.Trim();
        if (!temizAdres.EndsWith('/'))
        {
            temizAdres += "/";
        }

        if (!Uri.TryCreate(temizAdres, UriKind.Absolute, out Uri? uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"Geçersiz servis adresi: {adres}", nameof(adres));
        }

        _httpBizim = http is null;
        _http = http ?? new HttpClient();
        _http.BaseAddress ??= uri;

        // Zaman aşımını HttpClient yerine kendimiz yönetiyoruz: akış uzun sürebilir ve
        // kullanıcı iptali ile zaman aşımını birbirinden ayırt edebilmek istiyoruz.
        _http.Timeout = Timeout.InfiniteTimeSpan;
        _zamanAsimi = zamanAsimi is { TotalSeconds: > 0 } sure ? sure : TimeSpan.FromSeconds(180);
    }

    public string ServisAdi => "Ollama (yerel)";

    public string Adres => _http.BaseAddress!.ToString();

    public async Task<IReadOnlyList<ModelBilgisi>> ModelleriGetirAsync(CancellationToken iptal = default)
    {
        using var zamanAsimiKaynagi = new CancellationTokenSource(ModelListesiZamanAsimi);
        using var bagliKaynak = CancellationTokenSource.CreateLinkedTokenSource(iptal, zamanAsimiKaynagi.Token);

        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync("api/tags", bagliKaynak.Token).ConfigureAwait(false);
            string govde = await cevap.Content.ReadAsStringAsync(bagliKaynak.Token).ConfigureAwait(false);

            if (!cevap.IsSuccessStatusCode)
            {
                throw HttpHatasiniCevir(cevap.StatusCode, govde, model: null);
            }

            OllamaModelListesi liste = JsonSerializer.Deserialize<OllamaModelListesi>(govde, JsonAyarlari)
                ?? throw new JsonException("Boş model listesi.");

            return liste.Modeller
                .Where(m => !string.IsNullOrWhiteSpace(m.Ad))
                .Select(m => new ModelBilgisi(m.Ad, m.Boyut, m.Ayrinti?.ParametreSayisi))
                .OrderBy(m => m.Ad, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            throw new ChatException(ChatHataTuru.Iptal, "Model listesi alınması iptal edildi.");
        }
        catch (OperationCanceledException ex)
        {
            throw new ChatException(ChatHataTuru.ZamanAsimi,
                $"Ollama {ModelListesiZamanAsimi.TotalSeconds:0} saniye içinde model listesini göndermedi.",
                "Ollama uygulamasının açık olduğundan emin olup \"Modelleri Yenile\" ile tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw BaglantiHatasi(ex);
        }
        catch (JsonException ex)
        {
            throw new ChatException(ChatHataTuru.GecersizYanit,
                "Servisten gelen model listesi okunamadı (beklenmeyen JSON biçimi).",
                $"{Adres} adresinde gerçekten Ollama'nın çalıştığını kontrol edin.", ex);
        }
    }

    public async Task<ChatYaniti> SohbetEtAsync(
        string model,
        IReadOnlyList<ChatMesaji> mesajlar,
        IProgress<string>? parcaGeldi = null,
        CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ChatException(ChatHataTuru.ModelSecilmedi, "Kullanılacak model seçilmedi.");
        }

        if (mesajlar.Count == 0)
        {
            throw new ArgumentException("Gönderilecek mesaj yok.", nameof(mesajlar));
        }

        // 1) JSON gövdeyi hazırla.
        var istek = new OllamaChatIstegi
        {
            Model = model,
            Akis = true,
            Dusun = false,
            Secenekler = new OllamaSecenekleri { Sicaklik = 0.7 },
            Mesajlar = mesajlar.Select(m => new OllamaMesaj { Rol = m.Rol.ApiAdi(), Icerik = m.Icerik }).ToList(),
        };
        string json = JsonSerializer.Serialize(istek, JsonAyarlari);

        using var zamanAsimiKaynagi = new CancellationTokenSource(_zamanAsimi);
        using var bagliKaynak = CancellationTokenSource.CreateLinkedTokenSource(iptal, zamanAsimiKaynagi.Token);
        CancellationToken token = bagliKaynak.Token;

        var cevapMetni = new StringBuilder();
        var kronometre = Stopwatch.StartNew();
        bool cevapBasladi = false;

        try
        {
            // 2) POST isteğini gönder. ResponseHeadersRead: gövdenin tamamını beklemeden akışı okumaya başla.
            using var httpIstegi = new HttpRequestMessage(HttpMethod.Post, "api/chat")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
            using HttpResponseMessage cevap = await _http
                .SendAsync(httpIstegi, HttpCompletionOption.ResponseHeadersRead, token)
                .ConfigureAwait(false);

            if (!cevap.IsSuccessStatusCode)
            {
                string hataGovdesi = await cevap.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                throw HttpHatasiniCevir(cevap.StatusCode, hataGovdesi, model);
            }

            cevapBasladi = true;

            // 3) Akışı satır satır oku: her satır ayrı bir JSON nesnesidir.
            await using Stream akis = await cevap.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
            using var okuyucu = new StreamReader(akis, Encoding.UTF8);

            OllamaChatParcasi? sonParca = null;
            string? satir;
            while ((satir = await okuyucu.ReadLineAsync(token).ConfigureAwait(false)) is not null)
            {
                if (string.IsNullOrWhiteSpace(satir))
                {
                    continue;
                }

                OllamaChatParcasi parca = JsonSerializer.Deserialize<OllamaChatParcasi>(satir, JsonAyarlari)
                    ?? throw new JsonException("Boş cevap satırı.");

                if (!string.IsNullOrEmpty(parca.Hata))
                {
                    throw new ChatException(ChatHataTuru.ServisHatasi, $"Ollama cevap üretirken hata verdi: {parca.Hata}",
                        kismiYanit: cevapMetni.ToString());
                }

                string parcaMetni = parca.Mesaj?.Icerik ?? string.Empty;
                if (parcaMetni.Length > 0)
                {
                    cevapMetni.Append(parcaMetni);
                    parcaGeldi?.Report(parcaMetni);
                }

                if (parca.Bitti)
                {
                    sonParca = parca;
                    break;
                }
            }

            if (sonParca is null)
            {
                throw new ChatException(ChatHataTuru.BaglantiKesildi,
                    "Cevap tamamlanmadan bağlantı kapandı.",
                    "Ollama kapanmış veya yeniden başlamış olabilir. Mesajı tekrar gönderin.",
                    kismiYanit: cevapMetni.ToString());
            }

            kronometre.Stop();
            TimeSpan? uretimSuresi = sonParca.UretimSuresiNs is long ns && ns > 0 ? TimeSpan.FromTicks(ns / 100) : null;
            return new ChatYaniti(cevapMetni.ToString(), sonParca.Model ?? model, sonParca.UretilenToken, kronometre.Elapsed, uretimSuresi);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            throw new ChatException(ChatHataTuru.Iptal, "Yanıt durduruldu.", kismiYanit: cevapMetni.ToString());
        }
        catch (OperationCanceledException ex) when (zamanAsimiKaynagi.IsCancellationRequested)
        {
            throw new ChatException(ChatHataTuru.ZamanAsimi,
                $"Model {_zamanAsimi.TotalSeconds:0} saniye içinde cevabı tamamlamadı.",
                "Model ilk kullanımda belleğe yüklenirken veya bilgisayar yavaşsa bu olabilir. Daha küçük bir model seçin " +
                "ya da ayar dosyasındaki ZamanAsimiSaniye değerini artırın.",
                ex, cevapMetni.ToString());
        }
        catch (HttpRequestException ex) when (!cevapBasladi)
        {
            throw BaglantiHatasi(ex);
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException)
        {
            throw new ChatException(ChatHataTuru.BaglantiKesildi,
                "Cevap gelirken Ollama ile bağlantı koptu.",
                "Ollama uygulamasının açık olduğunu kontrol edip mesajı tekrar gönderin.",
                ex, cevapMetni.ToString());
        }
        catch (JsonException ex)
        {
            throw new ChatException(ChatHataTuru.GecersizYanit,
                "Servisten gelen cevap okunamadı (beklenmeyen JSON biçimi).",
                $"{Adres} adresinde gerçekten Ollama'nın çalıştığını kontrol edin.",
                ex, cevapMetni.ToString());
        }
    }

    public void Dispose()
    {
        if (_httpBizim)
        {
            _http.Dispose();
        }
    }

    private ChatException BaglantiHatasi(HttpRequestException ex)
    {
        bool reddedildi = ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused };
        string mesaj = reddedildi
            ? $"Ollama servisine bağlanılamadı ({Adres}). Servis çalışmıyor görünüyor."
            : $"Ollama servisine ulaşılamadı ({Adres}): {ex.Message}";

        return new ChatException(ChatHataTuru.ServiseUlasilamadi, mesaj,
            "Ollama'nın kurulu ve açık olduğundan emin olun (Başlat menüsünden Ollama'yı açın veya komut satırında " +
            "\"ollama serve\" çalıştırın). Ardından Sohbet > Modelleri Yenile (F5) ile tekrar deneyin.", ex);
    }

    private static ChatException HttpHatasiniCevir(HttpStatusCode durum, string govde, string? model)
    {
        string? servisMesaji = null;
        try
        {
            servisMesaji = JsonSerializer.Deserialize<OllamaHataYaniti>(govde, JsonAyarlari)?.Hata;
        }
        catch (JsonException)
        {
            // Gövde JSON değilse ham metni kullanırız.
        }

        servisMesaji ??= string.IsNullOrWhiteSpace(govde) ? durum.ToString() : govde.Trim();

        if (durum == HttpStatusCode.NotFound && model is not null && servisMesaji.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            return new ChatException(ChatHataTuru.ModelBulunamadi,
                $"\"{model}\" modeli Ollama'da yüklü değil.",
                $"Komut satırında \"ollama pull {model}\" ile modeli indirin veya listeden yüklü bir model seçin.");
        }

        string? cozum = servisMesaji.Contains("memory", StringComparison.OrdinalIgnoreCase)
            ? "Bilgisayarın belleği bu model için yetersiz olabilir. Daha küçük bir model seçin."
            : null;

        return new ChatException(ChatHataTuru.ServisHatasi,
            $"Ollama hata döndürdü (HTTP {(int)durum}): {servisMesaji}", cozum);
    }
}
