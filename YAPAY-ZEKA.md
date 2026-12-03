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
| <gg.aa> | <araç adı> | <kısa özet> | <kısa özet> | <kısa açıklama> | <test, çalıştırma, belge> |

## Değişiklik isteği

Son teslimden sonra reponuza bir **issue** açılacak ve sizden bir değişiklik
istenecek. O değişikliği yaparken kullandığınız yapay zekâ adımlarını da bu
tabloya ekleyin ve pull request açıklamasında bu bölüme bağlantı verin.
