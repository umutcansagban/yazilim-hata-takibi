# Yapay Zekâ Kullanım Günlüğü

Bu projede yapay zekâ araçlarını kullanmanız serbesttir. Bu dosya, onları
**nasıl** kullandığınızı gösterir: ne istediniz, ne aldınız, neyi kabul
ettiniz, neyi düzelttiniz ya da reddettiniz ve doğru olduğundan nasıl emin
oldunuz.

İyi bir kayıt kısa ve dürüsttür. "Hepsini yapay zekâ yazdı, çalıştı" bir
kayıt değildir; "testim kırıldı, nedeni şuydu, şöyle düzelttim" bir
kayıttır. **Reddettiğiniz ya da düzelttiğiniz öneriler, kabul ettiklerinizden
daha değerlidir.**

Her önemli adımda (yeni bir servis, bir hata, bir tasarım kararı) tabloya
bir satır ekleyin. Commit'lerinizle aynı gün yazın; sonradan hatırlamak zordur.

| Tarih | Araç | Ne istedim | Ne aldım | Ne yaptım: kabul / düzelttim / reddettim, neden | Nasıl doğruladım |
| ----- | ---- | ---------- | -------- | ----------------------------------------------- | ---------------- |
| 29.11 | Gemini | Projemi haftalara bölmesini istedim | Her haftaya yapılacaklar listesi çıkarttı | Attığı listeyi inceledim ve buna göre haftalara böldüm | - |
| 03.12 | Gemini | `dotnet build` sırasında `NU1301: Microsoft Visual Studio\Shared\NuGetPackages mevcut değil` hatası aldım, nedenini sordum | Sistemde artık bulunmayan Visual Studio çevrimdışı NuGet kaynağının yapılandırmada kaldığını belirtti | `dotnet nuget remove source` komutuyla geçersiz kaynağı temizledim ve ana dizinden derledim | `dotnet build` ve `dotnet test` komutlarının hatasız çalıştığını doğruladım |
| 03.12 | Gemini | `Oncelik` enum değerlerini `P1_Acil` şeklinde tanımlayınca `CA1707` çözümleyici uyarısı aldım, nedenini sordum | .NET adlandırma kurallarına göre genel üyelerde alt çizgi (`_`) kullanılmaması gerektiğini belirtti | Enum üyelerini `Acil`, `Yuksek`, `Normal`, `Dusuk` olarak yeniden adlandırdım | `dotnet build` ile 0 uyarıyla derlendiğini doğruladım |
| 09.12 | Gemini | `HataServisi` ve `GelistiriciServisi` tasarımında `DateTime.UtcNow` bağımlılığını testlerde nasıl izole edebileceğimi ve `Program.cs` ömür (lifetime) uyumluluğunu sordum | `TimeProvider` soyutlaması ile `SahteSaat` yazılmasını; `Menu` sınıfı `AddSingleton` olduğu için servislerin de `AddSingleton` kaydedilmesini önerdi | `HataServisi` kurucusuna `TimeProvider` enjekte ettim, `AddSingleton` ile kaydettim; `appsettings.json` ayarlarını `HataYonetimiAyarlari.cs` olarak ayırdım | `dotnet run` ile DI grafiğinin (`ValidateOnBuild`) hatasız açıldığını ve `dotnet test` ile testlerin geçtiğini doğruladım |
| 16.12 | Gemini | Raporlama sorgularını `HataServisi` içine mi koymalıyım yoksa ayrı bir servis mi açmalıyım diye fikir danıştım | Okuma/analiz sorgularını sorumluluk ayrımı için ayrı bir `RaporServisi` sınıfında toplamamı önerdi | `RaporServisi` ve `RaporModelleri` sınıflarını oluşturup `GroupBy`, `OrderByDescending` ve `Average` içeren 4 LINQ raporu yazdım | `RaporServisiTestleri` altında 4 birim testi yazıp `dotnet test` ile 15 testin tamamının geçtiğini doğruladım |
| 19.12 | Gemini | Konsol menüsünde `event` aboneliklerini nasıl temiz şekilde yönetmem gerektiğini sordum | `try / finally` bloğu içinde abone olup çıkışta `-=` ile abonelikten çıkılmasını önerdi | `Menu.cs` içinde `KritikHataAcildi` ve `GelistiriciKapasitesiDoldu` olaylarını `try / finally` ile bağladım | `dotnet run --project src/Uygulama` ile kritik hata açıp uyarı mesajının çıktığını doğruladım |
| 20.12 | Gemini | Actions kısmında 2 commit'im hata gösteriyordu | `HataServisiTestleri` dosyasının yanlış olması yüzünden hata veriyordu | `HataServisiTestleri` dosyasını taşıdım | Actions Doğrulandı.. |
| 01.01 | Gemini | Artı puan (12–14. haftalar) için projeye anlamlı oturacak özellikleri eklemek istedim | Kritik hatalar için `Channel<T>` tabanlı `BackgroundService` kuyruğu ve başlık etiketleri için `ReadOnlySpan<char>` ayrıştırıcı önerdi | `BildirimKuyrugu.cs`, `BildirimIsleyicisi.cs`, `EtiketAyristirici.cs` ve `IleriKonularTestleri.cs` dosyalarını ekleyip `Menu` ve `Program.cs` ile bağladım | `dotnet build` (0 uyarı) ve `dotnet test` (24/24 test) ile doğruladım |
| <gg.aa> | <araç adı> | <kısa özet> | <kısa özet> | <kısa açıklama> | <test, çalıştırma, belge> |

## Değişiklik isteği

Son teslimden sonra reponuza bir **issue** açılacak ve sizden bir değişiklik
istenecek. O değişikliği yaparken kullandığınız yapay zekâ adımlarını da bu
tabloya ekleyin ve pull request açıklamasında bu bölüme bağlantı verin.
