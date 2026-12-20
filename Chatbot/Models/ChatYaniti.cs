namespace Chatbot.Models;

/// <summary>
/// Modelden gelen tam cevap ve cevapla ilgili ölçümler (durum çubuğunda gösterilir).
/// </summary>
/// <param name="Icerik">Cevabın metni.</param>
/// <param name="Model">Cevabı üreten model.</param>
/// <param name="UretilenToken">Modelin ürettiği token sayısı (servis bildirmezse null).</param>
/// <param name="ToplamSure">İsteğin gönderilmesinden son parçanın gelmesine kadar geçen süre.</param>
/// <param name="UretimSuresi">Modelin yalnızca cevabı üretirken harcadığı süre (servis bildirmezse null).</param>
public sealed record ChatYaniti(
    string Icerik,
    string Model,
    int? UretilenToken,
    TimeSpan ToplamSure,
    TimeSpan? UretimSuresi)
{
    /// <summary>Saniyedeki token sayısı (hesaplanamazsa null).</summary>
    public double? TokenHizi =>
        UretilenToken is > 0 && UretimSuresi is { TotalSeconds: > 0 } sure ? UretilenToken.Value / sure.TotalSeconds : null;
}
