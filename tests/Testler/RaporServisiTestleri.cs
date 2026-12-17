using Cekirdek;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Testler;

public sealed class RaporServisiTestleri
{
    private static (HataServisi hataServisi, RaporServisi raporServisi, BellekDepo<Gelistirici> gelistiriciDepo, SahteSaat saat)
        OrtamiHazirla()
    {
        var hataDepo = new BellekDepo<HataKaydi>();
        var gelistiriciDepo = new BellekDepo<Gelistirici>();
        var ayarlar = Options.Create(new HataYonetimiAyarlari { GelistiriciMaxAktifHata = 5 });
        var saat = new SahteSaat(new DateTimeOffset(2026, 12, 16, 9, 0, 0, TimeSpan.Zero));

        var hataServisi = new HataServisi(hataDepo, gelistiriciDepo, ayarlar, saat, NullLogger<HataServisi>.Instance);
        var raporServisi = new RaporServisi(hataDepo, gelistiriciDepo);

        return (hataServisi, raporServisi, gelistiriciDepo, saat);
    }

    [Fact]
    public async Task OncelikliBekleyenHatalar_OnceOncelikSonraTariheGoreSiralar()
    {
        var (hataServisi, raporServisi, _, saat) = OrtamiHazirla();

        var dusuk = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("Düşük Hata", "Detay", HataTuru.Mantik, OnemDerecesi.Dusuk)).Deger;
        saat.Ilerlet(TimeSpan.FromMinutes(10));
        var acilYeni = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("Acil Yeni", "Detay", HataTuru.Runtime, OnemDerecesi.Kritik)).Deger;
        saat.Ilerlet(TimeSpan.FromMinutes(-5));
        var acilEski = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("Acil Eski", "Detay", HataTuru.Derleme, OnemDerecesi.Kritik)).Deger;

        var liste = await raporServisi.OncelikliBekleyenHatalarAsync();

        Assert.Equal(3, liste.Count);
        Assert.Equal(acilEski.Id, liste[0].Id);
        Assert.Equal(acilYeni.Id, liste[1].Id);
        Assert.Equal(dusuk.Id, liste[2].Id);
    }

    [Fact]
    public async Task GelistiriciIsYukuRaporu_AktifVeCozulenSayilariniDogruGruplar()
    {
        var (hataServisi, raporServisi, gelistiriciDepo, _) = OrtamiHazirla();
        var dev1 = Gelistirici.YeniOlustur("Zeynep Kaya", HataTuru.Runtime);
        var dev2 = Gelistirici.YeniOlustur("Ali Demir", HataTuru.Mantik);
        await gelistiriciDepo.YazAsync([dev1, dev2]);

        var h1 = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("H1", "A1", HataTuru.Runtime, OnemDerecesi.Yuksek)).Deger;
        var h2 = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("H2", "A2", HataTuru.Runtime, OnemDerecesi.Orta)).Deger;

        await hataServisi.GelistiriciAtaAsync(h1.Id, dev1.Id);
        await hataServisi.GelistiriciAtaAsync(h2.Id, dev1.Id);
        await hataServisi.DurumGuncelleAsync(h2.Id, HataDurumu.Cozuldu);

        var rapor = await raporServisi.GelistiriciIsYukuRaporuAsync();

        var dev1Rapor = rapor.Single(r => r.GelistiriciId == dev1.Id);
        var dev2Rapor = rapor.Single(r => r.GelistiriciId == dev2.Id);

        Assert.Equal(1, dev1Rapor.AktifHataSayisi);
        Assert.Equal(1, dev1Rapor.CozulenHataSayisi);
        Assert.Equal(0, dev2Rapor.AktifHataSayisi);
    }

    [Fact]
    public async Task HataTurDagilimi_BosDepodaBosListeDoner()
    {
        var (_, raporServisi, _, _) = OrtamiHazirla();

        var dagilim = await raporServisi.HataTurDagilimiAsync();

        Assert.Empty(dagilim);
    }

    [Fact]
    public async Task OrtalamaCozumSuresi_CozulenHatalarinSaatOrtalamasiniHesaplar()
    {
        var (hataServisi, raporServisi, _, saat) = OrtamiHazirla();

        var h1 = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("H1", "A1", HataTuru.Derleme, OnemDerecesi.Yuksek)).Deger;
        await hataServisi.DurumGuncelleAsync(h1.Id, HataDurumu.Inceleniyor);
        saat.Ilerlet(TimeSpan.FromHours(2));
        await hataServisi.DurumGuncelleAsync(h1.Id, HataDurumu.Cozuldu);

        var h2 = ((Basarili<HataKaydi>)await hataServisi.HataAcAsync("H2", "A2", HataTuru.Runtime, OnemDerecesi.Yuksek)).Deger;
        await hataServisi.DurumGuncelleAsync(h2.Id, HataDurumu.Inceleniyor);
        saat.Ilerlet(TimeSpan.FromHours(4));
        await hataServisi.DurumGuncelleAsync(h2.Id, HataDurumu.Cozuldu);

        var ozet = await raporServisi.OrtalamaCozumSuresiAsync();

        Assert.Equal(2, ozet.CozulenToplamHata);
        Assert.Equal(3.0, ozet.OrtalamaSaat);
    }
}