namespace Chatbot.Models;

/// <summary>
/// Serviste kullanılabilen bir dil modeli (ör. "qwen2.5:7b"). Model seçim kutusunda listelenir.
/// </summary>
public sealed record ModelBilgisi(string Ad, long BoyutBayt, string? ParametreSayisi)
{
    public string BoyutMetni => BoyutBayt <= 0 ? "?" : $"{BoyutBayt / 1024d / 1024d / 1024d:0.0} GB";

    public override string ToString()
    {
        if (BoyutBayt <= 0)
        {
            return Ad;
        }

        return string.IsNullOrWhiteSpace(ParametreSayisi) ? $"{Ad}  ({BoyutMetni})" : $"{Ad}  ({ParametreSayisi}, {BoyutMetni})";
    }
}
