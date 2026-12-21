using Cekirdek;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Testler;

public sealed class GelistiriciVeKuralTestleri
{
    private static (GelistiriciServisi servis, BellekDepo<Gelistirici> depo) GelistiriciOrtami()
    {
        var depo = new BellekDepo<Gelistirici>();
        var servis = new GelistiriciServisi(depo, NullLogger<GelistiriciServisi>.Instance);
        return (servis, depo);
    }

    [Fact]
    public async Task GelistiriciEkle_BosIsim_HataliDoner()
    {
        var (servis, _) = GelistiriciOrtami();

        var sonuc = await servis.EkleAsync("   ", HataTuru.Runtime);

        Assert.IsType<Hatali<Gelistirici>>(sonuc);
    }

    [Fact]
    public async Task GelistiriciEkle_AyniIsimBuyukKucukHarfDuyarsiz_HataliDoner()
    {
        var (servis, _) = GelistiriciOrtami();

        await servis.EkleAsync("Mehmet Oz", HataTuru.Derleme);
        var tekrar = await servis.EkleAsync("mehmet oz", HataTuru.Mantik);

        Assert.IsType<Hatali<Gelistirici>>(tekrar);
    }

    [Fact]
    public void HataKaydi_PasifGelistiriciyeAtanamaz()
    {
        var pasif = new Gelistirici(Guid.NewGuid(), "Pasif Uye", HataTuru.Mantik, aktifMi: false);
        var hata = HataKaydi.YeniAc("Test Hata", "Aciklama", HataTuru.Mantik, OnemDerecesi.Dusuk);

        var sonuc = hata.GelistiriciAta(pasif);

        Assert.IsType<Hatali<HataKaydi>>(sonuc);
    }

    [Fact]
    public void HataKaydi_KapaliHataninDurumuDegistirilemez()
    {
        var hata = HataKaydi.YeniAc("Test", "Aciklama", HataTuru.Runtime, OnemDerecesi.Orta);
        var inceleniyor = ((Basarili<HataKaydi>)hata.DurumDegistir(HataDurumu.Inceleniyor)).Deger;
        var cozuldu = ((Basarili<HataKaydi>)inceleniyor.DurumDegistir(HataDurumu.Cozuldu)).Deger;
        var kapali = ((Basarili<HataKaydi>)cozuldu.DurumDegistir(HataDurumu.Kapali)).Deger;

        var sonuc = kapali.DurumDegistir(HataDurumu.YenidenAcildi);

        Assert.IsType<Hatali<HataKaydi>>(sonuc);
    }

    [Theory]
    [InlineData(HataTuru.Derleme, OnemDerecesi.Yuksek, Oncelik.Acil)]
    [InlineData(HataTuru.Runtime, OnemDerecesi.Yuksek, Oncelik.Yuksek)]
    [InlineData(HataTuru.Mantik, OnemDerecesi.Yuksek, Oncelik.Normal)]
    [InlineData(HataTuru.Mantik, OnemDerecesi.Dusuk, Oncelik.Dusuk)]
    public void OncelikBelirle_TurVeOnemeGoreDogruOncelikDoner(
        HataTuru tur,
        OnemDerecesi onem,
        Oncelik beklenen)
    {
        var sonuc = HataKurallari.OncelikBelirle(tur, onem);

        Assert.Equal(beklenen, sonuc);
    }

    [Theory]
    [InlineData(-1, "Geçersiz süre")]
    [InlineData(1.5, "Çok Hızlı (SLA İçi)")]
    [InlineData(12, "Normal (1 Gün İçi)")]
    [InlineData(48, "Gecikmeli")]
    [InlineData(96, "Kritik Gecikme")]
    public void CozumSuresiDegerlendir_SureyeGoreDogruMetniDoner(double saat, string beklenen)
    {
        var sonuc = HataKurallari.CozumSuresiDegerlendir(TimeSpan.FromHours(saat));

        Assert.Equal(beklenen, sonuc);
    }
}