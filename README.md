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
1. Geliştirici Ekle
2. Yeni Hata Kaydı Aç
3. Hataya Geliştirici Ata
4. Hata Durumu Güncelle
5. Öncelikli Bekleyen Hatalar (LINQ)
6. Geliştirici İş Yükü Raporu (LINQ)
7. Hata Türü Dağılımı ve Çözüm Süresi Özeti (LINQ)
0. Çıkış

Seçiminiz: 2
Başlık: NullReferenceException - Sipariş servisi
Açıklama: Sepet boşken ödeme adımında nesne başvurusu hatası oluşuyor
Tür (0: Derleme, 1: Runtime, 2: Mantik): 1
Önem (0: Dusuk, 1: Orta, 2: Yuksek, 3: Kritik): 3

[UYARI] Kritik seviyede yeni bir hata açıldı! Öncelik otomatik 'Acil' olarak atandı.

```
<konsol çıktısı>
```

## Mimari

| Proje | Sorumluluk |
| ----- | ---------- |
| `src/Cekirdek` | <Kayıtlarınız, servisleriniz, olaylarınız> |
| `src/Altyapi` | JSON dosya deposu <ve eklediğiniz başka şeyler> |
| `src/Uygulama` | Konsol menüsü, DI kayıtları, `appsettings.json` |
| `tests/Testler` | xUnit testleri |

<Bir iki paragraf: hangi servis neyi yapıyor, başarısızlıkları nasıl
ele aldınız (istisna, Try kalıbı, Sonuc<T>), neden?>

## Yapay zekâ kullanımı

Bu projede yapay zekâ araçlarını nasıl kullandığım [`YAPAY-ZEKA.md`](YAPAY-ZEKA.md) dosyasında.
