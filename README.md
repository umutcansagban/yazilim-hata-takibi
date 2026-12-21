<!--
  BU DOSYA BİR TASLAKTIR. Köşeli parantez < > içindeki her yeri kendi
  projenize göre doldurun, bu yorum bloğunu silin.
  Rozetteki <kullanici> ve <repo> kısımlarını kendi GitHub adresinizle
  değiştirin; rozet testlerinizin son durumunu gösterir.
-->

# Yazılım-Hata-Takibi

![Testler](https://github.com/umutcansagban/yazilim-hata-takibi/actions/workflows/test.yml/badge.svg)

Yazılım projelerindeki hataları (bug) kayıt altına alan, hata türüne (`Derleme`, `Runtime`, `Mantik`) ve önem derecesine göre önceliklendirip geliştiricilere atayan katmanlı bir konsol uygulamasıdır. Hataların yaşam döngüsü boyunca durum geçişlerini iş kurallarıyla denetler, kritik hata veya kapasite dolumu durumlarında olay tabanlı uyarı üretir ve ekip iş yükü ile çözüm süresi raporları sunar.

**Alan:** Yazılım Hata (Bug) Takibi · **Geliştiren:** Umut Can ŞAĞBAN

İleri Programlama I (C# · .NET 10) dersinin dönem projesi olarak geliştirildi.

## Çalıştırma

.NET 10 SDK gerekir (`dotnet --version`).

```
dotnet run --project src/Uygulama
```

Testler:

```
dotnet test
```

## Örnek kullanım

=== Yazılım Hata Takip Sistemi ===
1) Geliştirici Ekle
2) Geliştiricileri Listele
3) Yeni Hata Kaydı Aç
4) Hataya Geliştirici Ata
5) Hata Durumu Güncelle
6) Rapor: Öncelikli Bekleyen Hatalar
7) Rapor: Geliştirici İş Yükü
8) Rapor: Hata Türü Dağılımı & Çözüm Süresi
0) Çıkış <br>
Seçiminiz: 3

Başlık: Actions Hatasi<br>
Açıklama: Github Actions Hatasi<br>
Tür (0: Derleme, 1: Runtime, 2: Mantik): 0<br>
Önem (0: Dusuk, 1: Orta, 2: Yuksek, 3: Kritik): 3

```
info: Altyapi.JsonDepo[0] veri\HataKaydi.json henüz yok; boş liste dönülüyor
info: Altyapi.JsonDepo[0] 1 kayıt veri\HataKaydi.json dosyasına yazıldı
info: Cekirdek.HataServisi[0] Hata açıldı: 670e49cf-e8d4-4dcf-b3e5-2859ea4450c7 - Actions Hatasi [Acil]

[UYARI - OLAY] Kritik seviyede hata açıldı: 'Actions Hatasi' (Öncelik: Acil)
Hata kaydı açıldı: 670e49cf-e8d4-4dcf-b3e5-2859ea4450c7 | Öncelik: Acil | Durum: Acik
```

## Mimari

| Proje | Sorumluluk |
| ----- | ---------- |
| `src/Cekirdek` | `HataKaydi`, `Gelistirici` ve `rapor record` modelleri; `HataKurallari` desen eşleme kuralları; `HataServisi`, `GelistiriciServisi`, `RaporServisi` ve `KritikHataAcildi` / `GelistiriciKapasitesiDoldu` olayları |
| `src/Altyapi` | `IDepo<T>` arayüzünün JSON dosya tabanlı gerçekleştirmesi (`JsonDepo<T>`) |
| `src/Uygulama` | Konsol menüsü (`Menu`), Generic Host DI kayıtları (`Program.cs`) ve `appsettings.json` yapılandırması |
| `tests/Testler` | xUnit birim testleri (`BellekDepo<T>` ve `SahteSaat` ile servis ve rapor testleri) |

Uygulamada sorumluluklar servis bazında ayrılmıştır: `GelistiriciServisi` ekip üyelerinin kaydını ve mükerrer kayıt kontrolünü yürütürken, `HataServisi` hata açma, `appsettings.json` üzerinden okunan aktif hata kapasite sınırına göre geliştirici atama ve durum geçişlerini yönetir. `RaporServisi` ise verileri değiştirmeden LINQ (`GroupBy, Where, OrderByDescending, Average`) kullanarak öncelik sıralaması, geliştirici iş yükü, tür dağılımı ve ortalama çözüm süresi raporlarını üretir.

Hata yönetiminde programcı hatası ile olağan iş kuralı ihlalleri birbirinden ayrılmıştır. Geçersiz kimlik veya boş nesne referansı gibi programlama hatalarında kurucu metotlar koruma cümleleriyle (`ArgumentException`, `ArgumentNullException`) istisna fırlatır. Kapasite dolumu, pasif geliştiriciye atama veya Acik durumundaki bir hatayı doğrudan Cozuldu yapma gibi beklenen iş kuralı başarısızlıklarında ise istisna fırlatmak yerine `Sonuc<T>` (`Basarili<T>` / `Hatali<T>`) kalıbı döndürülerek akışın güvenli biçimde yönetilmesi sağlanmıştır.

## Yapay zekâ kullanımı

Bu projede yapay zekâ araçlarını nasıl kullandığım [`YAPAY-ZEKA.md`](YAPAY-ZEKA.md) dosyasında.
