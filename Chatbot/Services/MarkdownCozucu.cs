using System.Text.RegularExpressions;

namespace Chatbot.Services;

public enum MetinParcasiTuru
{
    Normal,
    Kalin,
    Baslik,
    SatirIciKod,
    KodBlogu,
    Madde,
}

/// <summary>Biçimlendirilmiş bir metin parçası (ör. kalın bir kelime veya bir kod satırı).</summary>
public readonly record struct MetinParcasi(string Metin, MetinParcasiTuru Tur);

/// <summary>
/// Modeller cevaplarını genellikle Markdown ile yazar (```kod```, `kod`, **kalın**, # başlık, - madde).
/// Bu sınıf, sohbet penceresinde düzgün gösterilebilmesi için metni biçim türü belli parçalara ayırır.
/// Yalnızca sık kullanılan basit Markdown öğelerini destekler.
/// </summary>
public static partial class MarkdownCozucu
{
    public static IReadOnlyList<MetinParcasi> Coz(string metin)
    {
        var parcalar = new List<MetinParcasi>();
        string[] satirlar = (metin ?? string.Empty).Replace("\r\n", "\n").Split('\n');
        bool kodBlogunda = false;

        for (int i = 0; i < satirlar.Length; i++)
        {
            string satir = satirlar[i];
            string satirSonu = i < satirlar.Length - 1 ? "\n" : string.Empty;

            if (satir.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                // ``` satırının kendisi gösterilmez; kod bloğu başlar veya biter.
                kodBlogunda = !kodBlogunda;
                continue;
            }

            if (kodBlogunda)
            {
                parcalar.Add(new MetinParcasi("  " + satir + satirSonu, MetinParcasiTuru.KodBlogu));
                continue;
            }

            Match baslik = BaslikDeseni().Match(satir);
            if (baslik.Success)
            {
                parcalar.Add(new MetinParcasi(baslik.Groups[1].Value.Replace("**", string.Empty) + satirSonu, MetinParcasiTuru.Baslik));
                continue;
            }

            Match madde = MaddeDeseni().Match(satir);
            if (madde.Success)
            {
                parcalar.Add(new MetinParcasi(madde.Groups[1].Value + "• ", MetinParcasiTuru.Madde));
                satir = madde.Groups[2].Value;
            }

            SatirIciCoz(satir + satirSonu, parcalar);
        }

        return parcalar;
    }

    private static void SatirIciCoz(string satir, List<MetinParcasi> parcalar)
    {
        foreach (string parca in SatirIciDeseni().Split(satir))
        {
            if (parca.Length == 0)
            {
                continue;
            }

            if (parca.Length > 4 && parca.StartsWith("**", StringComparison.Ordinal) && parca.EndsWith("**", StringComparison.Ordinal))
            {
                parcalar.Add(new MetinParcasi(parca[2..^2], MetinParcasiTuru.Kalin));
            }
            else if (parca.Length > 2 && parca[0] == '`' && parca[^1] == '`')
            {
                parcalar.Add(new MetinParcasi(parca[1..^1], MetinParcasiTuru.SatirIciKod));
            }
            else
            {
                parcalar.Add(new MetinParcasi(parca, MetinParcasiTuru.Normal));
            }
        }
    }

    [GeneratedRegex(@"^\s{0,3}#{1,6}\s+(.+)$")]
    private static partial Regex BaslikDeseni();

    [GeneratedRegex(@"^(\s*)[-*+]\s+(.*)$")]
    private static partial Regex MaddeDeseni();

    [GeneratedRegex(@"(\*\*[^*\n]+\*\*|`[^`\n]+`)")]
    private static partial Regex SatirIciDeseni();
}
