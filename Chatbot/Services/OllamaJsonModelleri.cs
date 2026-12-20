using System.Text.Json.Serialization;

namespace Chatbot.Services;

// Ollama REST API'sinin (https://github.com/ollama/ollama/blob/main/docs/api.md) istek ve cevap gövdelerini
// karşılayan sınıflar. Alan adları API ile birebir aynı olmalıdır; bu yüzden [JsonPropertyName] kullanılır.

/// <summary>POST /api/chat isteğinin JSON gövdesi.</summary>
internal sealed class OllamaChatIstegi
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<OllamaMesaj> Mesajlar { get; set; } = new();

    /// <summary>true: cevap parça parça (her satırda bir JSON nesnesi) gelir.</summary>
    [JsonPropertyName("stream")]
    public bool Akis { get; set; } = true;

    /// <summary>
    /// "Düşünen" modellerde (ör. qwen3) uzun iç muhakeme metnini kapatır; böylece cevap daha hızlı gelir.
    /// Düşünme desteği olmayan modeller bu alanı yok sayar.
    /// </summary>
    [JsonPropertyName("think")]
    public bool? Dusun { get; set; }

    [JsonPropertyName("options")]
    public OllamaSecenekleri? Secenekler { get; set; }
}

internal sealed class OllamaSecenekleri
{
    /// <summary>0 = tutarlı, 1+ = daha yaratıcı cevaplar.</summary>
    [JsonPropertyName("temperature")]
    public double? Sicaklik { get; set; }
}

/// <summary>Bir sohbet mesajı: { "role": "user", "content": "..." }.</summary>
internal sealed class OllamaMesaj
{
    [JsonPropertyName("role")]
    public string Rol { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = string.Empty;
}

/// <summary>Akış (stream) modunda gelen her satır. Son satırda "done": true ve istatistikler bulunur.</summary>
internal sealed class OllamaChatParcasi
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("message")]
    public OllamaMesaj? Mesaj { get; set; }

    [JsonPropertyName("done")]
    public bool Bitti { get; set; }

    [JsonPropertyName("done_reason")]
    public string? BitisNedeni { get; set; }

    /// <summary>Üretilen token sayısı.</summary>
    [JsonPropertyName("eval_count")]
    public int? UretilenToken { get; set; }

    /// <summary>Üretim süresi (nanosaniye).</summary>
    [JsonPropertyName("eval_duration")]
    public long? UretimSuresiNs { get; set; }

    /// <summary>Akış sırasında hata olursa Ollama bu alanı doldurur.</summary>
    [JsonPropertyName("error")]
    public string? Hata { get; set; }
}

/// <summary>GET /api/tags cevabı: yüklü modellerin listesi.</summary>
internal sealed class OllamaModelListesi
{
    [JsonPropertyName("models")]
    public List<OllamaModel> Modeller { get; set; } = new();
}

internal sealed class OllamaModel
{
    [JsonPropertyName("name")]
    public string Ad { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Boyut { get; set; }

    [JsonPropertyName("details")]
    public OllamaModelAyrintisi? Ayrinti { get; set; }
}

internal sealed class OllamaModelAyrintisi
{
    [JsonPropertyName("parameter_size")]
    public string? ParametreSayisi { get; set; }

    [JsonPropertyName("family")]
    public string? Aile { get; set; }
}

/// <summary>Hata cevaplarının gövdesi: { "error": "model 'x' not found" }.</summary>
internal sealed class OllamaHataYaniti
{
    [JsonPropertyName("error")]
    public string? Hata { get; set; }
}
