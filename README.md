# YMH219 – LLM ile Sohbet Botu (Chatbot)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Bilgisayarda **yerel olarak çalışan bir büyük dil modeline (LLM)** bağlanıp kullanıcıyla sohbet eden bir Windows Forms uygulamasıdır. Model, ücretsiz ve açık kaynaklı **[Ollama](https://ollama.com)** aracı üzerinden çalışır. Mesajlar **HttpClient** ile **JSON gövdeli POST isteği** olarak gönderilir. İstek **asenkron** (async/await) olduğu için cevap beklenirken arayüz donmaz. Cevap, model ürettikçe parça parça ekrana yazılır. **Konuşma geçmişi** bir koleksiyonda tutulur ve her istekte modele bağlam olarak gönderilir, böylece bot önceki mesajları hatırlar. Sohbet mantığı **`ChatServisi`** sınıfında kapsüllenmiştir. Servise erişilemediğinde uygulama çökmez, anlaşılır bir hata mesajı ve çözüm önerisi gösterir.

## Tercih: Yerel Model (Ollama), Bulut API Yok

| | |
|---|---|
| Servis | **Ollama** (yerel), varsayılan adres `http://localhost:11434` |
| Kullanılan uç noktalar | `POST /api/chat` (sohbet, akışlı cevap), `GET /api/tags` (yüklü modeller) |
| Denenen modeller | `qwen2.5:7b` (varsayılan, hızlı), `qwen3.5:9b`. Ollama'da yüklü her sohbet modeli listeden seçilebilir. |
| Neden yerel? | Ücretsiz, internet gerektirmez, **API anahtarı yoktur**, konuşmalar bilgisayardan dışarı çıkmaz. |
| API anahtarı | Kullanılmadı. Kaynak kodda veya depoda gizli bilgi **yok**. |

Kişisel ayarlar (Ollama adresi, varsayılan model, zaman aşımı) koda yazılmaz. `Chatbot/appsettings.example.json` dosyası `Chatbot/appsettings.local.json` adıyla kopyalanıp düzenlenir. Bu dosya **`.gitignore` ile repodan hariç tutulur** ve derlemede uygulamanın yanına kopyalanır. İleride bulut tabanlı bir API eklenirse anahtarı da bu dosyada tutulmalıdır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows` |
| Windows Forms | RichTextBox (renkli sohbet görünümü), TextBox, ComboBox, Button, MenuStrip, StatusStrip (Marquee ilerleme çubuğu), Timer, ToolTip |
| `System.Net.Http.HttpClient` | `POST /api/chat` isteği (`StringContent` ile JSON gövde), `HttpCompletionOption.ResponseHeadersRead` ile akışlı okuma, `GET /api/tags` |
| `System.Text.Json` | İstek gövdesinin serileştirilmesi, her cevap satırının `[JsonPropertyName]` ile işaretli sınıflara çözümlenmesi, sohbetin JSON dosyasına kaydedilmesi |
| async / await | İstek sürerken arayüz donmaz. `CancellationToken` ile cevap durdurulabilir, zaman aşımı ayrıca yönetilir. `IProgress<string>` ile gelen parçalar arayüz iş parçacığına aktarılır. |
| `List<ChatMesaji>` | Konuşma geçmişi (bağlam yönetimi) |
| `Regex` (kaynak üreteci) | Cevaptaki basit Markdown öğelerinin (kod bloğu, `kod`, **kalın**, başlık, madde) biçimlendirilmesi |
| NuGet paketi | **Gerekmedi.** Kullanılan her şey .NET 8'in kendi kütüphanelerinde var. |
| Ollama | Yerel LLM sunucusu (uygulamanın dışında, ayrıca kurulur) |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (17.8+, ".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK, [Ollama](https://ollama.com/download). Bilgisayarda en az 8 GB RAM olması önerilir (7B model yaklaşık 4,7 GB yer kaplar).

1. **Ollama'yı kurun:** https://ollama.com/download adresinden Windows sürümünü indirip kurun. Kurulumdan sonra Ollama arka planda çalışır (görev çubuğunda simgesi görünür).
2. **Bir model indirin** (yalnızca ilk sefer, komut satırında):

   ```bash
   ollama pull qwen2.5:7b
   ```

   Daha zayıf bilgisayarlar için daha küçük bir model de kullanılabilir: `ollama pull qwen2.5:3b` veya `ollama pull llama3.2:3b`.
3. **Projeyi indirip çalıştırın:**

   ```bash
   git clone https://github.com/AHMETYAMAN23/YMH219-Chatbot.git
   cd YMH219-Chatbot
   dotnet run --project Chatbot/Chatbot.csproj
   ```

   Ya da `Chatbot.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın.
4. *(İsteğe bağlı)* Ollama başka bir adreste çalışıyorsa veya açılışta başka bir model seçilsin istiyorsanız `Chatbot/appsettings.example.json` dosyasını `Chatbot/appsettings.local.json` adıyla kopyalayıp düzenleyin.

## Kullanım

1. Uygulama açılınca Ollama'daki yüklü modeller **Model** listesine gelir. İlk model (veya ayardaki model) seçilir.
2. **Bot rolü** listesinden bir rol seçin. İsterseniz **Sistem talimatı** kutusuna kendi talimatınızı yazın.
3. Mesajınızı alttaki kutuya yazıp **Enter** tuşuna (veya **Gönder** butonuna) basın. **Shift+Enter** yeni satır ekler.
4. Cevap gelirken metin canlı olarak akar. Durum çubuğunda geçen süre görünür. **Durdur** (veya **Esc**) cevabı keser.
5. Bot önceki mesajları hatırlar, örneğin *"Az önce sana hangi kavramı sormuştum?"* sorusuna doğru cevap verir.
6. **Yeni sohbet** (Ctrl+L) geçmişi temizler. **Dosya** menüsünden sohbet kaydedilir (Ctrl+S), açılır (Ctrl+O) veya `.txt` olarak dışa aktarılır (Ctrl+E).

**Komutlar** (mesaj kutusuna yazılır):

| Komut | İşlev |
|---|---|
| `/temizle` | Konuşma geçmişini temizler (yeni sohbet) |
| `/model <ad>` | Modeli değiştirir, ör. `/model qwen3.5:9b`. Ad yazılmazsa yüklü modeller listelenir. |
| `/rol <ad veya no>` | Bot rolünü değiştirir, ör. `/rol 2` veya `/rol ders`. Ad yazılmazsa roller listelenir. |
| `/kaydet` | Sohbeti dosyaya kaydeder |
| `/yardim` | Komut ve kısayol listesini gösterir (F1) |

## Özellikler

**Asgari gereksinimler**
- Kullanıcı mesaj yazıp gönderir. Botun cevabı sohbet penceresinde (renkli "Sen" / "Bot" başlıkları ve saatle) görünür.
- **Konuşma geçmişi** tutulur. Her istekte sistem talimatı ve geçmişin son 20 mesajı modele gönderilir, böylece bot bağlamı korur. Durum çubuğunda geçmişteki mesaj sayısı ve bağlama giden mesaj sayısı görünür.
- **Yerel model (Ollama)** kullanıldı. Tercih bu README'de belirtildi.
- **Hata yönetimi:** Ollama kapalı veya adres yanlış, model yüklü değil, hiç model yok, zaman aşımı, cevap gelirken bağlantının kopması, servis hata kodu, bozuk JSON, boş mesaj gibi durumlarda sohbet penceresinde kırmızı ve anlaşılır bir mesaj ile çözüm önerisi gösterilir. Uygulama kapanmaz. Cevabı alınamayan mesaj geçmişe eklenmez ve mesaj kutusuna geri konur, sorun giderilince tekrar gönderilebilir.
- Sohbet mantığı ayrı bir servis sınıfında: **`ChatServisi`**.

**İsteğe bağlı geliştirmeler (hepsi yapıldı)**
- **Bota sistem talimatı / rol verme:** Genel asistan, Ders asistanı (NTP / C#), Kısa cevap, İngilizce konuşma pratiği veya kullanıcının yazdığı özel talimat. Her talimatın sonuna "yasa dışı / zararlı içerik üretme" güvenlik notu eklenir.
- **Sohbet geçmişini dosyaya kaydetme / okuma:** JSON olarak kaydedilir (mesajlar, model, sistem talimatı). Açıldığında konuşma kaldığı yerden devam eder. Ayrıca okunabilir `.txt` olarak dışa aktarılabilir.
- **Kullanılacak modeli seçme:** Ollama'daki yüklü modeller boyut ve parametre sayısıyla listelenir. Liste "Yenile" (F5) ile güncellenir. Sohbet sırasında model değiştirilebilir, geçmiş korunur.
- **Geçmişi temizleme komutu:** `/temizle` komutu, **Yeni sohbet** butonu ve Ctrl+L kısayolu.

**Ek olarak**
- Cevap **akış (stream)** olarak gelir ve yazıldıkça görünür. **Durdur** ile kesilebilir. Kesilen cevabın gelen kısmı "(durduruldu)" notuyla geçmişte kalır.
- Cevap tamamlanınca Markdown biçimlendirilir: kod blokları Consolas yazı tipi ve gri arka planla, satır içi `kod` renkli, **kalın** ifadeler kalın, maddeler "•" ile gösterilir.
- Durum çubuğunda bekleme süresi, son cevabın süresi, token sayısı ve hızı (token/sn) gösterilir. Model ilk kullanımda belleğe yüklenirken bekleme uzarsa bu durum bildirilir.
- Karakter sayacı (en fazla 4.000 karakter), klavye kısayolları ve araç ipuçları (tooltip).

## Ekran Görüntüleri

"Ders asistanı" rolüyle sohbet. Üçüncü soruda bot, konuşma geçmişi sayesinde ilk sorulan kavramı hatırlıyor. Liste ve kalın yazılar biçimlendirilmiş, durum çubuğunda geçmiş ve hız bilgisi var:

![Sohbet ve bağlam](docs/screenshots/01-sohbet-baglam.png)

Ollama servisine ulaşılamadığında gösterilen hata mesajı ve çözüm önerisi. Uygulama çökmüyor, gönderilen mesaj kutuya geri konuyor:

![Bağlantı hatası](docs/screenshots/02-baglanti-hatasi.png)

> İkinci görüntü için Ollama kapatılmadı. Yerel ayar dosyasında (`appsettings.local.json`) servis adresi geçici olarak ulaşılamayan bir adrese (`http://127.0.0.1:9/`) yönlendirildi. Uygulama, Ollama kapalıyken aldığı hatanın aynısını (bağlantı reddedildi) alır ve aynı mesajı gösterir.

Farklı model seçimi (`qwen3.5:9b`) ve kod içeren bir cevabın biçimlendirilmesi:

![Model seçimi ve kod biçimlendirme](docs/screenshots/03-kod-ornegi-model-secimi.png)

## Proje Yapısı ve Sınıf Tasarımı

```
Chatbot/
├── Program.cs
├── MainForm.cs                    Arayüz: mesaj gönderme, canlı cevap, durdurma, model/rol seçimi, komutlar, kaydet/aç
├── MainForm.Designer.cs           Form tasarımı
├── appsettings.example.json       Yerel ayar örneği (gerçek ayar dosyası repoya yüklenmez)
├── Models/
│   ├── MesajRolu.cs               Sistem / Kullanıcı / Asistan (+ API adı: system, user, assistant)
│   ├── ChatMesaji.cs              Geçmişteki bir mesaj (rol, içerik, zaman, model, yarıda kesildi mi)
│   ├── BotRolu.cs                 Rol (record) + HazirRoller: hazır sistem talimatları
│   ├── ModelBilgisi.cs            Yüklü model (ad, boyut, parametre sayısı)
│   ├── ChatYaniti.cs              Cevap + süre, token sayısı, token/sn
│   └── SohbetDosyasi.cs           Kaydedilen sohbet dosyasının yapısı
└── Services/
    ├── ChatServisi.cs             Sohbet mantığı: bağlam oluşturma, gönderme, hata/iptalde geçmişi tutarlı tutma
    ├── KonusmaGecmisi.cs          List<ChatMesaji>: ekle, geri al, temizle, son N mesajlık bağlam, JSON/.txt
    ├── ILlmIstemcisi.cs           LLM istemcisi arayüzü (Ollama yerine bulut API'ye geçmek için)
    ├── OllamaIstemcisi.cs         HttpClient: POST /api/chat (akışlı), GET /api/tags, hata çevirme
    ├── OllamaJsonModelleri.cs     İstek/cevap JSON sınıfları ([JsonPropertyName])
    ├── ChatException.cs           Hata türü (enum) + Türkçe mesaj, çözüm önerisi, kısmi cevap
    ├── KomutYorumlayici.cs        /temizle, /model, /rol, /kaydet, /yardim komutlarını çözümler
    ├── MarkdownCozucu.cs          Cevaptaki Markdown'u biçim parçalarına ayırır
    └── UygulamaAyarlari.cs        .gitignore'daki appsettings.local.json'dan yerel ayarlar
```

- **Kapsülleme:** Form; HttpClient'ı, JSON'u veya Ollama'yı tanımaz. Yalnızca `ChatServisi.GonderAsync(...)` metodunu çağırır ve `ChatException` yakalar. Geçmiş listesi dışarıya `IReadOnlyList` olarak açılır. Değişiklikler yalnızca `KonusmaGecmisi` metotlarıyla yapılır.
- **Soyutlama / bağımlılığın dışarıdan verilmesi:** `ChatServisi`, LLM istemcisini yapıcı metotla `ILlmIstemcisi` arayüzü olarak alır. Bulut tabanlı bir API'ye geçmek için yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir. Ne servis ne form değişir.
- **Bağlam yönetimi:** `KonusmaGecmisi.BaglamOlustur(...)` en başa sistem talimatını, ardından geçmişin son 20 mesajını koyar. Bağlam her zaman bir kullanıcı mesajıyla başlar. Bir istek hata verirse cevapsız kalan kullanıcı mesajı geçmişten geri alınır. İptalde gelen yarım cevap "yarıda kesildi" olarak saklanır.
- **Asenkron akış:** `SendAsync(..., ResponseHeadersRead)` ile cevabın başlığı gelir gelmez gövde satır satır (`ReadLineAsync`) okunur. Her satır ayrı bir JSON nesnesidir, `"done": true` olan son satırda token sayısı ve süre bulunur. Parçalar `IProgress<string>` ile forma iletilir. Servis içinde `ConfigureAwait(false)` kullanılır.
- **Hata yönetimi:** Bağlantı reddedildi (`HttpRequestException` + `SocketException`) → servise ulaşılamadı, HTTP 404 "model not found" → model yüklü değil, kendi `CancellationTokenSource` süremiz doldu → zaman aşımı, kullanıcının token'ı → iptal, akış sırasında `IOException` → bağlantı koptu, `JsonException` → geçersiz cevap. Hepsi `ChatException`'a çevrilip formda gösterilir.
- **Kaynak yönetimi:** `HttpClient`, `CancellationTokenSource` ve yazı tipleri `IDisposable` deseniyle serbest bırakılır. Cevap beklenirken pencere kapatılırsa önce istek durdurulur, sonra form kapanır.

## Bilinen Sınırlamalar / Geliştirme Notları

- **Ollama'nın kurulu ve açık olması ve en az bir modelin indirilmiş olması gerekir.** Uygulama modeli kendisi indirmez. Hiç model yoksa hangi komutun çalıştırılacağını söyler.
- Cevap hızı bilgisayarın donanımına bağlıdır. Bu bilgisayarda `qwen2.5:7b` saniyede yaklaşık 55-60, `qwen3.5:9b` yaklaşık 38-48 token üretti. Model ilk kullanımda belleğe yüklendiği için **ilk cevap** (özellikle büyük modellerde) 10-90 saniye sürebilir.
- Dil modelleri **yanlış veya uydurma bilgi** verebilir. Önemli bilgiler başka kaynaklardan doğrulanmalıdır.
- Modele en fazla son 20 mesaj gönderilir (ayar dosyasından değiştirilebilir). Çok uzun konuşmalarda daha eski mesajlar unutulur. Ayrıca Ollama'nın varsayılan bağlam penceresi sınırlıdır; çok uzun mesajlarda modelin en eski kısımları görmemesi mümkündür.
- Markdown desteği basittir. Tablolar ve iç içe biçimler (ör. kalın yazının içindeki `kod`) ham görünebilir. Cevap akarken düz metin olarak görünür, biçimlendirme cevap tamamlanınca uygulanır.
- "Düşünen" modellerde (ör. qwen3 ailesi) düşünme adımı hız için kapatıldı (`"think": false`).
- Sohbet otomatik kaydedilmez. Uygulama kapanınca konuşma kaybolur, saklamak için **Dosya → Sohbeti Kaydet** kullanılmalıdır.
- Uygulama yalnızca **yasal ve eğitsel amaçla** kullanılmalıdır. Her sistem talimatına zararlı içerik üretmeme notu eklenir, ancak bu yerel modelin her isteği doğru değerlendireceğini garanti etmez.
- Görsel (resim) gönderme desteklenmez, yalnızca metin sohbeti yapılır.

## Öğrenci Bilgileri

- **Ad Soyad:** Ahmet Yaman
- **Öğrenci No:** 250541014
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
