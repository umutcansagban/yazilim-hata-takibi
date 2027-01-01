using Cekirdek;
using Microsoft.Extensions.Logging;

namespace Uygulama;
// Konsol menüsü. Yalnızca kullanıcıyla konuşur: girdiyi okur, servisi

// çağırır, sonucu yazar. İş kuralı BURADA DEĞİL, Cekirdek'teki servislerde

// durur; böylece kurallar konsol olmadan test edilebilir.

//

// TODO: Kendi servislerinizi kurucuya parametre olarak ekleyin; DI kabı

// onları kendisi verir. Örnek:

// public sealed class Menu(RezervasyonServisi rezervasyonlar, ILogger<Menu> gunluk)
public sealed class Menu(
    GelistiriciServisi gelistiriciler,
    HataServisi hatalar,
    RaporServisi raporlar,
    BildirimKuyrugu bildirimKuyrugu,
    ILogger<Menu> gunluk)
{
    public async Task CalistirAsync(CancellationToken iptal)
    {
        gunluk.LogInformation("Uygulama başladı");

        // Olay (event) abonelikleri
        hatalar.KritikHataAcildi += KritikHataUyarisiYaz;
        hatalar.GelistiriciKapasitesiDoldu += KapasiteUyarisiYaz;

        try
        {
            while (!iptal.IsCancellationRequested)
            {
                Console.WriteLine();
                Console.WriteLine("=== Yazılım Hata Takip Sistemi ===");
                Console.WriteLine("1) Geliştirici Ekle");
                Console.WriteLine("2) Geliştiricileri Listele");
                Console.WriteLine("3) Yeni Hata Kaydı Aç");
                Console.WriteLine("4) Hataya Geliştirici Ata");
                Console.WriteLine("5) Hata Durumu Güncelle");
                Console.WriteLine("6) Rapor: Öncelikli Bekleyen Hatalar");
                Console.WriteLine("7) Rapor: Geliştirici İş Yükü");
                Console.WriteLine("8) Rapor: Hata Türü Dağılımı & Çözüm Süresi");
                Console.WriteLine("0) Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();
                if (secim is null or "0")
                    break;

                switch (secim.Trim())
                {
                    case "1":
                        await GelistiriciEkleAsync(iptal);
                        break;
                    case "2":
                        await GelistiricileriListeleAsync(iptal);
                        break;
                    case "3":
                        await HataAcAsync(iptal);
                        break;
                    case "4":
                        await GelistiriciAtaAsync(iptal);
                        break;
                    case "5":
                        await DurumGuncelleAsync(iptal);
                        break;
                    case "6":
                        await BekleyenHatalarRaporuAsync(iptal);
                        break;
                    case "7":
                        await IsYukuRaporuAsync(iptal);
                        break;
                    case "8":
                        await DagilimVeSureRaporuAsync(iptal);
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }
        finally
        {
            // Bellek sızıntısını önlemek için abonelikten çıkılır
            hatalar.KritikHataAcildi -= KritikHataUyarisiYaz;
            hatalar.GelistiriciKapasitesiDoldu -= KapasiteUyarisiYaz;
        }

        gunluk.LogInformation("Uygulama kapanıyor");
    }

    private void KritikHataUyarisiYaz(HataKaydi hata)
    {
        Console.WriteLine($"\n[UYARI - OLAY] Kritik seviyede hata açıldı: '{hata.Baslik}' (Öncelik: {hata.Oncelik})");
        bildirimKuyrugu.Ekle(new HataBildirimi(hata.Id, hata.Baslik, hata.Oncelik, hata.OlusturmaTarihi));
    }

    private static void KapasiteUyarisiYaz(Gelistirici gelistirici, int aktifSayi)
    {
        Console.WriteLine($"\n[UYARI - OLAY] {gelistirici.AdSoyad} maksimum aktif hata kapasitesine ({aktifSayi}) ulaştı.");
    }

    private async Task GelistiriciEkleAsync(CancellationToken iptal)
    {
        Console.Write("Ad Soyad: ");
        string adSoyad = Console.ReadLine() ?? string.Empty;

        Console.Write("Uzmanlık (0: Derleme, 1: Runtime, 2: Mantik): ");
        if (!Enum.TryParse<HataTuru>(Console.ReadLine(), out var tur) || !Enum.IsDefined(tur))
        {
            Console.WriteLine("Geçersiz uzmanlık alanı.");
            return;
        }

        var sonuc = await gelistiriciler.EkleAsync(adSoyad, tur, iptal);
        Console.WriteLine(sonuc switch
        {
            Basarili<Gelistirici>(var g) => $"Geliştirici eklendi: {g.AdSoyad} (ID: {g.Id})",
            Hatali<Gelistirici>(var neden) => $"Hata: {neden}",
            _ => "Beklenmeyen sonuç."
        });
    }

    private async Task GelistiricileriListeleAsync(CancellationToken iptal)
    {
        var liste = await gelistiriciler.TumunuGetirAsync(iptal);
        if (liste.Count == 0)
        {
            Console.WriteLine("Kayıtlı geliştirici bulunmuyor.");
            return;
        }

        Console.WriteLine("\n--- Geliştiriciler ---");
        foreach (var g in liste)
        {
            Console.WriteLine($"{g.Id} | {g.AdSoyad} | {g.UzmanlikAlani} | {(g.AktifMi ? "Aktif" : "Pasif")}");
        }
    }

    private async Task HataAcAsync(CancellationToken iptal)
    {
        Console.Write("Başlık: ");
        string baslik = Console.ReadLine() ?? string.Empty;

        Console.Write("Açıklama: ");
        string aciklama = Console.ReadLine() ?? string.Empty;

        Console.Write("Tür (0: Derleme, 1: Runtime, 2: Mantik): ");
        if (!Enum.TryParse<HataTuru>(Console.ReadLine(), out var tur) || !Enum.IsDefined(tur))
        {
            Console.WriteLine("Geçersiz hata türü.");
            return;
        }

        Console.Write("Önem (0: Dusuk, 1: Orta, 2: Yuksek, 3: Kritik): ");
        if (!Enum.TryParse<OnemDerecesi>(Console.ReadLine(), out var onem) || !Enum.IsDefined(onem))
        {
            Console.WriteLine("Geçersiz önem derecesi.");
            return;
        }

        var sonuc = await hatalar.HataAcAsync(baslik, aciklama, tur, onem, iptal);
        Console.WriteLine(sonuc switch
        {
            Basarili<HataKaydi>(var h) => $"Hata kaydı açıldı: {h.Id} | Öncelik: {h.Oncelik} | Durum: {h.Durum}",
            Hatali<HataKaydi>(var neden) => $"Hata: {neden}",
            _ => "Beklenmeyen sonuç."
        });
    }

    private async Task GelistiriciAtaAsync(CancellationToken iptal)
    {
        await BekleyenHatalarRaporuAsync(iptal);
        Console.Write("\nAtanacak Hata ID: ");
        if (!Guid.TryParse(Console.ReadLine(), out var hataId))
        {
            Console.WriteLine("Geçersiz Hata ID formatı.");
            return;
        }

        await GelistiricileriListeleAsync(iptal);
        Console.Write("Geliştirici ID: ");
        if (!Guid.TryParse(Console.ReadLine(), out var gelistiriciId))
        {
            Console.WriteLine("Geçersiz Geliştirici ID formatı.");
            return;
        }

        var sonuc = await hatalar.GelistiriciAtaAsync(hataId, gelistiriciId, iptal);
        Console.WriteLine(sonuc switch
        {
            Basarili<HataKaydi>(var h) => $"Atama başarılı. Hatanın yeni durumu: {h.Durum}",
            Hatali<HataKaydi>(var neden) => $"Hata: {neden}",
            _ => "Beklenmeyen sonuç."
        });
    }

    private async Task DurumGuncelleAsync(CancellationToken iptal)
    {
        var liste = await hatalar.TumHatalariGetirAsync(iptal);
        if (liste.Count == 0)
        {
            Console.WriteLine("Kayıtlı hata bulunmuyor.");
            return;
        }

        foreach (var h in liste)
            Console.WriteLine($"{h.Id} | {h.Baslik} | Durum: {h.Durum}");

        Console.Write("\nGüncellenecek Hata ID: ");
        if (!Guid.TryParse(Console.ReadLine(), out var hataId))
        {
            Console.WriteLine("Geçersiz Hata ID formatı.");
            return;
        }

        Console.Write("Yeni Durum (0: Acik, 1: Inceleniyor, 2: Cozuldu, 3: Kapali, 4: YenidenAcildi): ");
        if (!Enum.TryParse<HataDurumu>(Console.ReadLine(), out var yeniDurum) || !Enum.IsDefined(yeniDurum))
        {
            Console.WriteLine("Geçersiz durum değeri.");
            return;
        }

        var sonuc = await hatalar.DurumGuncelleAsync(hataId, yeniDurum, iptal);
        Console.WriteLine(sonuc switch
        {
            Basarili<HataKaydi>(var h) => $"Durum güncellendi: {h.Durum}",
            Hatali<HataKaydi>(var neden) => $"Hata: {neden}",
            _ => "Beklenmeyen sonuç."
        });
    }

    private async Task BekleyenHatalarRaporuAsync(CancellationToken iptal)
    {
        var liste = await raporlar.OncelikliBekleyenHatalarAsync(iptal);
        if (liste.Count == 0)
        {
            Console.WriteLine("Bekleyen hata bulunmuyor.");
            return;
        }

        Console.WriteLine("\n--- Öncelikli Bekleyen Hatalar ---");
        foreach (var h in liste)
        {
            Console.WriteLine($"{h.Id} | [{h.Oncelik}] {h.Baslik} | Tür: {h.Tur} | Durum: {h.Durum} | Tarih: {h.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        }
    }

    private async Task IsYukuRaporuAsync(CancellationToken iptal)
    {
        var rapor = await raporlar.GelistiriciIsYukuRaporuAsync(iptal);
        if (rapor.Count == 0)
        {
            Console.WriteLine("Raporlanacak geliştirici bulunmuyor.");
            return;
        }

        Console.WriteLine("\n--- Geliştirici İş Yükü Raporu ---");
        foreach (var r in rapor)
        {
            Console.WriteLine($"{r.AdSoyad} ({r.UzmanlikAlani}) | Aktif: {r.AktifHataSayisi} | Çözülen: {r.CozulenHataSayisi}");
        }
    }

    private async Task DagilimVeSureRaporuAsync(CancellationToken iptal)
    {
        var dagilim = await raporlar.HataTurDagilimiAsync(iptal);
        Console.WriteLine("\n--- Hata Türü Dağılımı ---");
        if (dagilim.Count == 0)
        {
            Console.WriteLine("Henüz hata kaydı yok.");
        }
        else
        {
            foreach (var d in dagilim)
                Console.WriteLine($"{d.Tur}: Toplam {d.ToplamSayi} (Açık: {d.AcikSayi}) - %{d.Yuzde}");
        }

        var sureOzeti = await raporlar.OrtalamaCozumSuresiAsync(iptal);
        Console.WriteLine("\n--- Çözüm Süresi Özeti ---");
        Console.WriteLine($"Çözülen Hata: {sureOzeti.CozulenToplamHata} | Ortalama Süre: {sureOzeti.OrtalamaSaat} saat | {sureOzeti.PerformansDegerlendirmesi}");
    }
}