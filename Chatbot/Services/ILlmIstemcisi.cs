using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Bir dil modeli servisine (LLM) erişen istemcinin arayüzü. <see cref="ChatServisi"/> yalnızca bu arayüzü
/// bilir; böylece Ollama yerine bulut tabanlı bir API'ye geçmek için yalnızca yeni bir sınıfın bu arayüzü
/// uygulaması yeterlidir.
/// </summary>
public interface ILlmIstemcisi
{
    /// <summary>Kullanıcıya gösterilen servis adı (ör. "Ollama (yerel)").</summary>
    string ServisAdi { get; }

    /// <summary>Servisin adresi.</summary>
    string Adres { get; }

    /// <summary>Serviste kullanılabilen modelleri getirir.</summary>
    /// <exception cref="ChatException">Servise ulaşılamazsa veya cevap geçersizse.</exception>
    Task<IReadOnlyList<ModelBilgisi>> ModelleriGetirAsync(CancellationToken iptal = default);

    /// <summary>
    /// Mesaj listesini (sistem talimatı + konuşma geçmişi) modele gönderir ve cevabı döndürür.
    /// </summary>
    /// <param name="model">Kullanılacak model.</param>
    /// <param name="mesajlar">Bağlam: modele gönderilecek mesajlar (eskiden yeniye).</param>
    /// <param name="parcaGeldi">Cevap parça parça geldikçe her parça buraya bildirilir (null olabilir).</param>
    /// <param name="iptal">Kullanıcının "Durdur" işlemi.</param>
    /// <exception cref="ChatException">Her türlü servis/ağ/JSON hatasında.</exception>
    Task<ChatYaniti> SohbetEtAsync(
        string model,
        IReadOnlyList<ChatMesaji> mesajlar,
        IProgress<string>? parcaGeldi = null,
        CancellationToken iptal = default);
}
