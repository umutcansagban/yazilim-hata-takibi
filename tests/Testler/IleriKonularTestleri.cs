using Cekirdek;
using Xunit;

namespace Testler;

public sealed class IleriKonularTestleri
{
    [Fact]
    public async Task BildirimKuyrugu_EklenenBildirimiSiraylaTuketir()
    {
        var kuyruk = new BildirimKuyrugu(kapasite: 10);
        var bildirim = new HataBildirimi(Guid.NewGuid(), "Kritik Test", Oncelik.Acil, DateTimeOffset.UtcNow);

        bool eklendi = kuyruk.Ekle(bildirim);
        kuyruk.Tamamla();

        var okunanlar = new List<HataBildirimi>();
        await foreach (var b in kuyruk.TumunuOkuAsync())
            okunanlar.Add(b);

        Assert.True(eklendi);
        Assert.Single(okunanlar);
        Assert.Equal(bildirim.HataId, okunanlar[0].HataId);
    }

    [Fact]
    public void EtiketAyristirici_GecerliBasliktanModulVeKoduAlir()
    {
        bool basarili = EtiketAyristirici.TryAyristir("[API-404] Kullanici bulunamadi", out var sonuc);

        Assert.True(basarili);
        Assert.Equal("API", sonuc.Modul);
        Assert.Equal(404, sonuc.Kod);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Etiketsiz normal baslik")]
    [InlineData("[API-] Eksik kod")]
    [InlineData("[API-abc] Sayi olmayan kod")]
    public void EtiketAyristirici_GecersizGirdideFalseDoner(string girdi)
    {
        bool basarili = EtiketAyristirici.TryAyristir(girdi, out _);

        Assert.False(basarili);
    }
}