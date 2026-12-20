using System.Diagnostics;
using System.Globalization;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot;

/// <summary>
/// Sohbet penceresi. Mesaj gönderme, cevabı canlı (parça parça) gösterme, model/rol seçimi, komutlar,
/// geçmişi kaydetme/açma/temizleme ve hata mesajlarını göstermekten sorumludur. Sohbet mantığının kendisi
/// <see cref="ChatServisi"/> sınıfındadır.
/// </summary>
public partial class MainForm : Form
{
    private static readonly Color RenkKullanici = Color.FromArgb(25, 90, 170);
    private static readonly Color RenkBot = Color.FromArgb(18, 120, 72);
    private static readonly Color RenkMetin = Color.FromArgb(33, 33, 33);
    private static readonly Color RenkBilgi = Color.FromArgb(115, 115, 115);
    private static readonly Color RenkHata = Color.Firebrick;
    private static readonly Color RenkKod = Color.FromArgb(150, 30, 80);
    private static readonly Color KodArkaPlani = Color.FromArgb(243, 244, 246);
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly UygulamaAyarlari _ayarlar;
    private readonly ChatServisi _servis;
    private readonly Stopwatch _beklemeSayaci = new();
    private readonly Font _baslikFont;
    private readonly Font _metinFont;
    private readonly Font _kucukFont;
    private readonly Font _kodFont;

    private CancellationTokenSource? _iptalKaynagi;
    private bool _botBasligiYazildi;
    private int _botMetniBaslangici = -1;
    private bool _programDegistiriyor;
    private bool _acildi;
    private bool _kapatIstendi;

    public MainForm()
        : this(UygulamaAyarlari.Yukle())
    {
    }

    public MainForm(UygulamaAyarlari ayarlar)
    {
        InitializeComponent();
        _ayarlar = ayarlar;

        _baslikFont = new Font(rtbSohbet.Font, FontStyle.Bold);
        _metinFont = new Font(rtbSohbet.Font, FontStyle.Regular);
        _kucukFont = new Font(rtbSohbet.Font.FontFamily, 8.5F, FontStyle.Regular);
        _kodFont = new Font("Consolas", 10F, FontStyle.Regular);

        OllamaIstemcisi istemci;
        try
        {
            TimeSpan? zamanAsimi = ayarlar.ZamanAsimiSaniye is int saniye ? TimeSpan.FromSeconds(saniye) : null;
            istemci = new OllamaIstemcisi(ayarlar.OllamaAdresi, zamanAsimi);
        }
        catch (ArgumentException)
        {
            istemci = new OllamaIstemcisi();
            ayarlar.OllamaAdresi = null;
        }

        _servis = new ChatServisi(istemci);
        if (ayarlar.BaglamMesajSayisi is int baglam)
        {
            _servis.BaglamMesajSayisi = baglam;
        }

        _servis.Gecmis.Degisti += (_, _) => MesajSayisiniGuncelle();

        _programDegistiriyor = true;
        cmbRol.Items.AddRange(HazirRoller.Tumu.ToArray<object>());
        cmbRol.SelectedItem = HazirRoller.GenelAsistan;
        txtSistem.Text = HazirRoller.GenelAsistan.SistemTalimati;
        _programDegistiriyor = false;
        _servis.SistemTalimati = txtSistem.Text;

        ipucu.SetToolTip(txtSistem, "Botun nasıl davranacağını belirleyen talimat. Değiştirirsen bir sonraki mesajdan itibaren geçerli olur.");
        ipucu.SetToolTip(btnModelYenile, "Ollama'daki yüklü modelleri yeniden listele (F5)");
        ipucu.SetToolTip(btnTemizle, "Konuşma geçmişini siler; bot önceki mesajları artık hatırlamaz (Ctrl+L)");

        MesajSayisiniGuncelle();
        ArayuzuGuncelle();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        BilgiYaz("Merhaba! Bu uygulama bilgisayarında yerel olarak çalışan bir dil modeliyle (Ollama) sohbet eder. " +
                 "Mesajını aşağıya yazıp Enter'a bas. Bot konuşmanın geçmişini hatırlar. Komutlar için /yardim yaz.");
        if (_ayarlar.Uyari is not null)
        {
            BilgiYaz(_ayarlar.Uyari, RenkHata);
        }

        _acildi = true;
        await ModelleriYukleAsync();
        txtMesaj.Focus();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && _servis.YanitBekleniyor)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            Durdur();
            return;
        }

        base.OnKeyDown(e);
    }

    // ------------------------------------------------------------------ Mesaj gönderme

    private async Task GonderAsync()
    {
        if (_servis.YanitBekleniyor)
        {
            return;
        }

        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            DurumYaz("Boş mesaj gönderilemez. Önce bir şeyler yaz.", hata: true);
            txtMesaj.Focus();
            return;
        }

        Komut komut = KomutYorumlayici.Coz(metin);
        if (komut.Tur != KomutTuru.Yok)
        {
            txtMesaj.Clear();
            KomutCalistir(komut);
            return;
        }

        if (string.IsNullOrWhiteSpace(_servis.Model))
        {
            HataYaz(new ChatException(ChatHataTuru.ModelSecilmedi, "Henüz bir model seçilmedi, mesaj gönderilmedi.",
                "Ollama'nın açık olduğundan emin olup \"Yenile\" (F5) ile model listesini yükle. Hiç model yoksa komut " +
                "satırında \"ollama pull qwen2.5:7b\" çalıştır."));
            return;
        }

        txtMesaj.Clear();
        MesajYaz(new ChatMesaji(MesajRolu.Kullanici, metin));

        _iptalKaynagi = new CancellationTokenSource();
        _botBasligiYazildi = false;
        BeklemeyiBaslat();

        // Progress<T> arayüz iş parçacığında oluşturulduğu için parçalar arayüz iş parçacığına güvenle aktarılır.
        var ilerleme = new Progress<string>(ParcaGeldi);

        try
        {
            ChatYaniti yanit = await _servis.GonderAsync(metin, ilerleme, _iptalKaynagi.Token);

            if (!_botBasligiYazildi)
            {
                BotBasligiYaz(yanit.Model);
                _botMetniBaslangici = rtbSohbet.TextLength;
            }

            // Cevap akarken ham metin olarak yazıldı; tamamlanınca Markdown biçimiyle yeniden yazılır.
            BotMetniniBicimlendir(yanit.Icerik);
            Yaz("\n\n", RenkMetin, _metinFont);
            lblHiz.Text = HizMetni(yanit);
            DurumYaz($"Cevap alındı ({yanit.ToplamSure.TotalSeconds.ToString("0.0", Turkce)} sn).");
        }
        catch (ChatException ex) when (ex.Tur == ChatHataTuru.Iptal)
        {
            if (_botBasligiYazildi)
            {
                BotMetniniBicimlendir(ex.KismiYanit ?? string.Empty);
                Yaz(" … (durduruldu)\n\n", RenkBilgi, _kucukFont);
            }
            else
            {
                BilgiYaz("Cevap gelmeden durduruldu. Mesajın geçmişe eklenmedi; mesaj kutusuna geri kondu.");
                txtMesaj.Text = metin;
            }

            DurumYaz("Cevap durduruldu.");
        }
        catch (ChatException ex)
        {
            if (_botBasligiYazildi)
            {
                Yaz("\n", RenkMetin, _metinFont);
            }

            HataYaz(ex, mesajGeriKondu: true);
            txtMesaj.Text = metin;
            txtMesaj.SelectionStart = txtMesaj.TextLength;
        }
        catch (Exception ex)
        {
            // Beklenmeyen bir hata da uygulamayı kapatmaz.
            HataYaz(new ChatException(ChatHataTuru.ServisHatasi, $"Beklenmeyen bir hata oluştu: {ex.Message}", ic: ex), mesajGeriKondu: true);
            txtMesaj.Text = metin;
        }
        finally
        {
            _iptalKaynagi.Dispose();
            _iptalKaynagi = null;
            BeklemeyiBitir();
            ArayuzuGuncelle();
            MesajSayisiniGuncelle();
        }

        if (_kapatIstendi)
        {
            Close();
            return;
        }

        txtMesaj.Focus();
    }

    private void ParcaGeldi(string parca)
    {
        if (!_botBasligiYazildi)
        {
            BotBasligiYaz(_servis.Model);
            _botBasligiYazildi = true;
            _botMetniBaslangici = rtbSohbet.TextLength;
        }

        Yaz(parca, RenkMetin, _metinFont);
    }

    /// <summary>Akış sırasında ham yazılan bot metnini siler ve aynı metni Markdown biçimiyle yeniden yazar.</summary>
    private void BotMetniniBicimlendir(string icerik)
    {
        if (_botMetniBaslangici < 0 || _botMetniBaslangici > rtbSohbet.TextLength)
        {
            return;
        }

        // Salt okunur RichTextBox'ta seçili metin programdan da silinemez; silme anında ReadOnly kısa süre kapatılır.
        rtbSohbet.ReadOnly = false;
        rtbSohbet.Select(_botMetniBaslangici, rtbSohbet.TextLength - _botMetniBaslangici);
        rtbSohbet.SelectedText = string.Empty;
        rtbSohbet.ReadOnly = true;
        BicimliYaz(icerik.Trim());
        _botMetniBaslangici = -1;
    }

    private void BicimliYaz(string icerik)
    {
        foreach (MetinParcasi parca in MarkdownCozucu.Coz(icerik))
        {
            switch (parca.Tur)
            {
                case MetinParcasiTuru.Kalin:
                case MetinParcasiTuru.Baslik:
                    Yaz(parca.Metin, RenkMetin, _baslikFont);
                    break;
                case MetinParcasiTuru.SatirIciKod:
                    Yaz(parca.Metin, RenkKod, _kodFont, KodArkaPlani);
                    break;
                case MetinParcasiTuru.KodBlogu:
                    Yaz(parca.Metin, RenkMetin, _kodFont, KodArkaPlani);
                    break;
                default:
                    Yaz(parca.Metin, RenkMetin, _metinFont);
                    break;
            }
        }
    }

    private void Durdur()
    {
        if (_iptalKaynagi is { IsCancellationRequested: false })
        {
            _iptalKaynagi.Cancel();
            DurumYaz("Durduruluyor...");
        }
    }

    // ------------------------------------------------------------------ Komutlar

    private void KomutCalistir(Komut komut)
    {
        switch (komut.Tur)
        {
            case KomutTuru.Temizle:
                GecmisiTemizle(onayIste: false);
                break;

            case KomutTuru.Yardim:
                BilgiYaz(KomutYorumlayici.YardimMetni);
                break;

            case KomutTuru.Model:
                ModelKomutu(komut.Arguman);
                break;

            case KomutTuru.Rol:
                RolKomutu(komut.Arguman);
                break;

            case KomutTuru.Kaydet:
                SohbetiKaydet(metinOlarak: false);
                break;

            default:
                HataYaz(new ChatException(ChatHataTuru.GecersizMesaj, $"Bilinmeyen komut: /{komut.Ad}",
                    "Komut listesi için /yardim yaz. Mesajın \"/\" ile başlaması gerekiyorsa başına bir boşluk koy."));
                break;
        }
    }

    private void ModelKomutu(string arguman)
    {
        List<ModelBilgisi> modeller = cmbModel.Items.OfType<ModelBilgisi>().ToList();
        if (modeller.Count == 0)
        {
            HataYaz(new ChatException(ChatHataTuru.ModelSecilmedi, "Model listesi boş.", "Önce \"Yenile\" (F5) ile modelleri yükle."));
            return;
        }

        if (arguman.Length == 0)
        {
            BilgiYaz("Yüklü modeller:\n" + string.Join("\n", modeller.Select(m => $"  {m}")) + "\nÖrnek: /model " + modeller[0].Ad);
            return;
        }

        ModelBilgisi? bulunan = modeller.FirstOrDefault(m => m.Ad.Equals(arguman, StringComparison.OrdinalIgnoreCase))
            ?? modeller.FirstOrDefault(m => m.Ad.StartsWith(arguman, StringComparison.OrdinalIgnoreCase));
        if (bulunan is null)
        {
            HataYaz(new ChatException(ChatHataTuru.ModelBulunamadi, $"\"{arguman}\" adında yüklü bir model yok.",
                "Yüklü modelleri görmek için /model yaz veya \"ollama pull " + arguman + "\" ile modeli indir."));
            return;
        }

        cmbModel.SelectedItem = bulunan;
    }

    private void RolKomutu(string arguman)
    {
        if (arguman.Length == 0)
        {
            BilgiYaz("Roller:\n" + string.Join("\n", HazirRoller.Tumu.Select((r, i) => $"  {i + 1}. {r.Ad}")) + "\nÖrnek: /rol 2");
            return;
        }

        BotRolu? rol = int.TryParse(arguman, out int no) && no >= 1 && no <= HazirRoller.Tumu.Count
            ? HazirRoller.Tumu[no - 1]
            : HazirRoller.Tumu.FirstOrDefault(r => r.Ad.ToLower(Turkce).Contains(arguman.ToLower(Turkce)));

        if (rol is null)
        {
            HataYaz(new ChatException(ChatHataTuru.GecersizMesaj, $"\"{arguman}\" adında bir rol yok.", "Rolleri görmek için /rol yaz."));
            return;
        }

        cmbRol.SelectedItem = rol;
    }

    // ------------------------------------------------------------------ Model ve rol seçimi

    private async Task ModelleriYukleAsync()
    {
        if (_servis.YanitBekleniyor)
        {
            return;
        }

        string? secilecekAd = _servis.Model ?? _ayarlar.VarsayilanModel;
        btnModelYenile.Enabled = false;
        mnuModelYenile.Enabled = false;
        DurumYaz($"{_servis.ServisAdi} servisine bağlanılıyor ({_servis.ServisAdresi})...");

        try
        {
            IReadOnlyList<ModelBilgisi> modeller = await _servis.ModelleriGetirAsync();

            _programDegistiriyor = true;
            cmbModel.BeginUpdate();
            cmbModel.Items.Clear();
            cmbModel.Items.AddRange(modeller.ToArray<object>());
            cmbModel.EndUpdate();

            if (modeller.Count == 0)
            {
                _servis.Model = null;
                HataYaz(new ChatException(ChatHataTuru.ModelSecilmedi, "Ollama çalışıyor ama hiç model yüklü değil.",
                    "Komut satırında örneğin \"ollama pull qwen2.5:7b\" çalıştırıp \"Yenile\" (F5) butonuna bas."));
                return;
            }

            ModelBilgisi secilen = modeller.FirstOrDefault(m => m.Ad.Equals(secilecekAd, StringComparison.OrdinalIgnoreCase)) ?? modeller[0];
            cmbModel.SelectedItem = secilen;
            _servis.Model = secilen.Ad;
            DurumYaz($"Bağlandı: {_servis.ServisAdi} · {modeller.Count} model yüklü · seçili model: {secilen.Ad}");
        }
        catch (ChatException ex)
        {
            HataYaz(ex);

            // Liste alınamadı: daha önce seçilmiş bir model varsa korunur. Hiç yoksa ayar dosyasındaki model
            // denenir; böylece Ollama sonradan açılırsa mesaj yine gönderilebilir.
            if (cmbModel.Items.Count == 0 && !string.IsNullOrWhiteSpace(secilecekAd))
            {
                _programDegistiriyor = true;
                var ayardakiModel = new ModelBilgisi(secilecekAd, 0, null);
                cmbModel.Items.Add(ayardakiModel);
                cmbModel.SelectedItem = ayardakiModel;
                _servis.Model = ayardakiModel.Ad;
                BilgiYaz($"Model listesi alınamadı; ayar dosyasındaki model ({ayardakiModel.Ad}) kullanılacak. " +
                         "Ollama açılınca \"Yenile\" (F5) ile listeyi güncelleyebilirsin.");
            }
        }
        finally
        {
            _programDegistiriyor = false;
            btnModelYenile.Enabled = true;
            mnuModelYenile.Enabled = true;
            ArayuzuGuncelle();
        }
    }

    private void CmbModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbModel.SelectedItem is not ModelBilgisi model)
        {
            return;
        }

        _servis.Model = model.Ad;
        if (!_programDegistiriyor)
        {
            BilgiYaz($"Model değişti: {model.Ad}. Konuşma geçmişi korunur. İlk cevapta model belleğe yüklenirken biraz beklenebilir.");
            DurumYaz($"Seçili model: {model.Ad}");
        }
    }

    private void CmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_programDegistiriyor || cmbRol.SelectedItem is not BotRolu rol)
        {
            return;
        }

        _programDegistiriyor = true;
        if (rol != HazirRoller.Ozel)
        {
            txtSistem.Text = rol.SistemTalimati;
        }

        _programDegistiriyor = false;
        _servis.SistemTalimati = txtSistem.Text;

        if (_acildi)
        {
            BilgiYaz(rol == HazirRoller.Ozel
                ? "Özel rol: \"Sistem talimatı\" kutusuna kendi talimatını yaz. Bir sonraki mesajdan itibaren geçerli olur."
                : $"Bot rolü: {rol.Ad}. Yeni talimat bir sonraki mesajdan itibaren geçerli.");
        }

        if (rol == HazirRoller.Ozel)
        {
            txtSistem.Focus();
            txtSistem.SelectAll();
        }
    }

    private void TxtSistem_TextChanged(object? sender, EventArgs e)
    {
        _servis.SistemTalimati = txtSistem.Text;
        if (_programDegistiriyor)
        {
            return;
        }

        // Kullanıcı hazır bir rolün talimatını değiştirdiyse rol "Özel" olur.
        if (cmbRol.SelectedItem is BotRolu rol && rol != HazirRoller.Ozel && txtSistem.Text != rol.SistemTalimati)
        {
            _programDegistiriyor = true;
            cmbRol.SelectedItem = HazirRoller.Ozel;
            _programDegistiriyor = false;
        }
    }

    // ------------------------------------------------------------------ Geçmiş: temizle, kaydet, aç

    private void GecmisiTemizle(bool onayIste)
    {
        if (_servis.YanitBekleniyor)
        {
            DurumYaz("Cevap beklenirken geçmiş temizlenemez. Önce \"Durdur\".", hata: true);
            return;
        }

        if (onayIste && !_servis.Gecmis.BosMu &&
            MessageBox.Show(this, $"Konuşma geçmişindeki {_servis.Gecmis.Sayi} mesaj silinsin mi?\nBot önceki mesajları artık hatırlamayacak.",
                "Geçmişi Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        _servis.GecmisiTemizle();
        rtbSohbet.Clear();
        lblHiz.Text = string.Empty;
        BilgiYaz("Geçmiş temizlendi, yeni bir sohbet başladı. Bot önceki mesajları artık hatırlamaz.");
        DurumYaz("Geçmiş temizlendi.");
        txtMesaj.Focus();
    }

    private void SohbetiKaydet(bool metinOlarak)
    {
        if (_servis.Gecmis.BosMu)
        {
            DurumYaz("Kaydedilecek mesaj yok.", hata: true);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = metinOlarak ? "Sohbeti metin olarak dışa aktar" : "Sohbeti kaydet",
            Filter = "Sohbet dosyası (*.json)|*.json|Metin dosyası (*.txt)|*.txt",
            FilterIndex = metinOlarak ? 2 : 1,
            FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmm}",
            AddExtension = true,
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            bool txt = Path.GetExtension(dialog.FileName).Equals(".txt", StringComparison.OrdinalIgnoreCase);
            if (txt)
            {
                _servis.MetinOlarakDisaAktar(dialog.FileName);
            }
            else
            {
                _servis.SohbetiKaydet(dialog.FileName);
            }

            DurumYaz($"Sohbet kaydedildi: {dialog.FileName}");
            BilgiYaz($"Sohbet {(txt ? "metin dosyası olarak" : "JSON dosyası olarak")} kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (ChatException ex)
        {
            HataYaz(ex);
        }
    }

    private void SohbetAc()
    {
        if (_servis.YanitBekleniyor)
        {
            return;
        }

        if (!_servis.Gecmis.BosMu &&
            MessageBox.Show(this, "Açılan sohbet şu anki konuşmanın yerine geçecek. Devam edilsin mi?", "Sohbet Aç",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Sohbet dosyası aç",
            Filter = "Sohbet dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            SohbetDosyasi dosya = _servis.SohbetiYukle(dialog.FileName);

            _programDegistiriyor = true;
            cmbRol.SelectedItem = HazirRoller.TalimattanBul(_servis.SistemTalimati);
            txtSistem.Text = _servis.SistemTalimati;
            _programDegistiriyor = false;

            SohbetiYenidenCiz();
            BilgiYaz($"\"{Path.GetFileName(dialog.FileName)}\" açıldı ({dosya.Mesajlar.Count} mesaj, kayıt: {dosya.KayitZamani:dd.MM.yyyy HH:mm}). " +
                     "Bot bu konuşmanın devamı gibi cevap verecek.");

            if (!string.IsNullOrWhiteSpace(dosya.Model))
            {
                ModelBilgisi? model = cmbModel.Items.OfType<ModelBilgisi>()
                    .FirstOrDefault(m => m.Ad.Equals(dosya.Model, StringComparison.OrdinalIgnoreCase));
                if (model is not null)
                {
                    _programDegistiriyor = true;
                    cmbModel.SelectedItem = model;
                    _programDegistiriyor = false;
                }
                else
                {
                    BilgiYaz($"Not: Dosyadaki model ({dosya.Model}) şu an yüklü değil; seçili model ({_servis.Model ?? "yok"}) kullanılacak.");
                }
            }

            lblHiz.Text = string.Empty;
            DurumYaz($"Sohbet açıldı: {dialog.FileName}");
        }
        catch (ChatException ex)
        {
            _programDegistiriyor = false;
            HataYaz(ex);
        }
    }

    // ------------------------------------------------------------------ Sohbet penceresine yazma

    private void SohbetiYenidenCiz()
    {
        rtbSohbet.Clear();
        foreach (ChatMesaji mesaj in _servis.Gecmis.Mesajlar)
        {
            MesajYaz(mesaj);
        }
    }

    private void MesajYaz(ChatMesaji mesaj)
    {
        if (mesaj.Rol == MesajRolu.Asistan)
        {
            BotBasligiYaz(mesaj.Model, mesaj.Zaman);
            BicimliYaz(mesaj.Icerik);
            Yaz(mesaj.YaridaKesildi ? " … (durduruldu)\n\n" : "\n\n", RenkBilgi, _kucukFont);
            return;
        }

        Yaz("Sen", RenkKullanici, _baslikFont);
        Yaz($"   {mesaj.Zaman:HH:mm}\n", RenkBilgi, _kucukFont);
        Yaz(mesaj.Icerik + "\n\n", RenkMetin, _metinFont);
    }

    private void BotBasligiYaz(string? model, DateTime? zaman = null)
    {
        Yaz("Bot", RenkBot, _baslikFont);
        string ek = string.IsNullOrWhiteSpace(model) ? string.Empty : $" · {model}";
        Yaz($"   {(zaman ?? DateTime.Now):HH:mm}{ek}\n", RenkBilgi, _kucukFont);
    }

    private void BilgiYaz(string metin, Color? renk = null)
    {
        Yaz("ℹ " + metin + "\n\n", renk ?? RenkBilgi, _kucukFont);
    }

    private void HataYaz(ChatException ex, bool mesajGeriKondu = false)
    {
        Yaz("⚠ " + ex.Message + "\n", RenkHata, _baslikFont);
        if (!string.IsNullOrWhiteSpace(ex.Cozum))
        {
            Yaz("Çözüm: " + ex.Cozum + "\n", RenkHata, _kucukFont);
        }

        if (mesajGeriKondu)
        {
            Yaz("Mesajın geçmişe eklenmedi ve mesaj kutusuna geri kondu; sorunu giderince Enter ile tekrar gönderebilirsin.\n", RenkBilgi, _kucukFont);
        }

        Yaz("\n", RenkMetin, _kucukFont);
        DurumYaz(ex.Message, hata: true);
    }

    private void Yaz(string metin, Color renk, Font font, Color? arkaPlan = null)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.SelectionFont = font;
        rtbSohbet.SelectionBackColor = arkaPlan ?? rtbSohbet.BackColor;
        rtbSohbet.AppendText(metin);
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    // ------------------------------------------------------------------ Durum ve arayüz

    private void BeklemeyiBaslat()
    {
        _beklemeSayaci.Restart();
        tmrBekleme.Start();
        prgBekleme.Visible = true;
        DurumYaz("Bot düşünüyor...");
        ArayuzuGuncelle();
    }

    private void BeklemeyiBitir()
    {
        tmrBekleme.Stop();
        _beklemeSayaci.Stop();
        prgBekleme.Visible = false;
    }

    private void TmrBekleme_Tick(object? sender, EventArgs e)
    {
        double saniye = _beklemeSayaci.Elapsed.TotalSeconds;
        if (_botBasligiYazildi)
        {
            DurumYaz($"Bot yazıyor... {saniye:0} sn  (durdurmak için Esc)");
        }
        else
        {
            string ek = saniye > 8 ? " · model ilk kullanımda belleğe yükleniyor olabilir" : string.Empty;
            DurumYaz($"Bot düşünüyor... {saniye:0} sn{ek}");
        }
    }

    private void ArayuzuGuncelle()
    {
        bool bekliyor = _servis.YanitBekleniyor || _iptalKaynagi is not null;
        btnGonder.Enabled = !bekliyor;
        btnDurdur.Enabled = bekliyor;
        mnuDurdur.Enabled = bekliyor;
        btnTemizle.Enabled = !bekliyor;
        mnuTemizle.Enabled = !bekliyor;
        mnuAc.Enabled = !bekliyor;
        mnuKaydet.Enabled = !bekliyor;
        mnuMetinDisaAktar.Enabled = !bekliyor;
        cmbModel.Enabled = !bekliyor && cmbModel.Items.Count > 0;
        btnModelYenile.Enabled = !bekliyor;
        mnuModelYenile.Enabled = !bekliyor;
        cmbRol.Enabled = !bekliyor;
        txtSistem.ReadOnly = bekliyor;
    }

    private void MesajSayisiniGuncelle()
    {
        int sayi = _servis.Gecmis.Sayi;
        lblMesajSayisi.Text = sayi == 0
            ? "Geçmiş: boş"
            : $"Geçmiş: {sayi} mesaj · bağlama giden: son {Math.Min(sayi, _servis.BaglamMesajSayisi)}";
    }

    private void DurumYaz(string metin, bool hata = false)
    {
        lblDurum.Text = metin;
        lblDurum.ForeColor = hata ? RenkHata : SystemColors.ControlText;
    }

    private static string HizMetni(ChatYaniti yanit)
    {
        string sure = $"{yanit.ToplamSure.TotalSeconds.ToString("0.0", Turkce)} sn";
        if (yanit.UretilenToken is int token && yanit.TokenHizi is double hiz)
        {
            return $"Son cevap: {sure} · {token} token · {hiz.ToString("0.0", Turkce)} token/sn";
        }

        return $"Son cevap: {sure}";
    }

    // ------------------------------------------------------------------ Olay işleyiciler

    private async void BtnGonder_Click(object? sender, EventArgs e) => await GonderAsync();

    private void BtnDurdur_Click(object? sender, EventArgs e) => Durdur();

    private void BtnTemizle_Click(object? sender, EventArgs e) => GecmisiTemizle(onayIste: true);

    private async void BtnModelYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

    private void MnuKaydet_Click(object? sender, EventArgs e) => SohbetiKaydet(metinOlarak: false);

    private void MnuMetinDisaAktar_Click(object? sender, EventArgs e) => SohbetiKaydet(metinOlarak: true);

    private void MnuAc_Click(object? sender, EventArgs e) => SohbetAc();

    private void MnuKomutlar_Click(object? sender, EventArgs e) => BilgiYaz(KomutYorumlayici.YardimMetni);

    private void MnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "YMH219 – LLM ile Sohbet Botu\n\n" +
            "Nesne Tabanlı Programlama dersi ek uygulama ödevi.\n" +
            $"Servis: {_servis.ServisAdi} – {_servis.ServisAdresi}\n" +
            $"Bağlam: son {_servis.BaglamMesajSayisi} mesaj\n\n" +
            "Uygulama yalnızca yasal ve eğitsel amaçla kullanılmalıdır. Modelin cevapları hatalı olabilir; " +
            "önemli bilgileri başka kaynaklardan doğrulayın.",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            if (!_servis.YanitBekleniyor)
            {
                await GonderAsync();
            }
        }
    }

    private void TxtMesaj_TextChanged(object? sender, EventArgs e)
    {
        lblKarakter.Text = $"{txtMesaj.TextLength} / {txtMesaj.MaxLength}";
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_servis.YanitBekleniyor || _iptalKaynagi is not null)
        {
            // Önce bekleyen isteği durdur; istek bitince form kendini kapatır.
            e.Cancel = true;
            _kapatIstendi = true;
            Durdur();
            return;
        }

        _servis.Dispose();
        _baslikFont.Dispose();
        _metinFont.Dispose();
        _kucukFont.Dispose();
        _kodFont.Dispose();
    }
}
