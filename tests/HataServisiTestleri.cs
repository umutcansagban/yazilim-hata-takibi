using Cekirdek;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Testler;

public sealed class BellekDepo<T> : IDepo<T>
{
    private List<T> _veriler = [];

    public Task<IReadOnlyList<T>> OkuAsync(CancellationToken iptal = default)
        => Task.FromResult<IReadOnlyList<T>>(_veriler.ToList());

    public Task YazAsync(IReadOnlyList<T> ogeler, CancellationToken iptal = default)
    {
        _veriler = ogeler.ToList();
        return Task.CompletedTask;
    }
}

public sealed class SahteSaat : TimeProvider
{
    private DateTimeOffset _simdi;

    public SahteSaat(DateTimeOffset baslangic) => _simdi = baslangic;

    public override DateTimeOffset GetUtcNow() => _simdi;

    public void Ilerlet(TimeSpan sure) => _simdi = _simdi.Add(sure);
}

public sealed class HataServisiTestleri
{
    private static (HataServisi servis, BellekDepo<HataKaydi> hataDepo, BellekDepo<Gelistirici> gelistiriciDepo, SahteSaat saat)
        ServisOlustur(int maxAktifHata = 2)
    {
        var hataDepo = new BellekDepo<HataKaydi>();
        var gelistiriciDepo = new BellekDepo<Gelistirici>();
        var ayarlar = Options.Create(new HataYonetimiAyarlari { GelistiriciMaxAktifHata = maxAktifHata });
        var saat = new SahteSaat(new DateTimeOffset(2026, 12, 9, 10, 0, 0, TimeSpan.Zero));
        var servis = new HataServisi(hataDepo, gelistiriciDepo, ayarlar, saat, NullLogger<HataServisi>.Instance);
        return (servis, hataDepo, gelistiriciDepo, saat);
    }

    [Fact]
    public async Task HataAc_DerlemeVeYuksekOnem_AcilOncelikAtar()
    {
        var (servis, _, _, _) = ServisOlustur();

        var sonuc = await servis.HataAcAsync("CS0103 Hatası", "Değişken tanımlı değil", HataTuru.Derleme, OnemDerecesi.Yuksek);

        var basarili = Assert.IsType<Basarili<HataKaydi>>(sonuc);
        Assert.Equal(Oncelik.Acil, basarili.Deger.Oncelik);
        Assert.Equal(HataDurumu.Acik, basarili.Deger.Durum);
    }

    [Fact]
    public async Task HataAc_KritikOnem_KritikHataAcildiOlayiniTetikler()
    {
        var (servis, _, _, _) = ServisOlustur();
        HataKaydi? yakalanan = null;
        servis.KritikHataAcildi += h => yakalanan = h;

        await servis.HataAcAsync("NullReferenceException", "Servis çöktü", HataTuru.Runtime, OnemDerecesi.Kritik);

        Assert.NotNull(yakalanan);
        Assert.Equal("NullReferenceException", yakalanan.Baslik);
    }

    [Fact]
    public async Task GelistiriciAta_KapasiteDoluysa_HataliDoner()
    {
        var (servis, _, gelistiriciDepo, _) = ServisOlustur(maxAktifHata: 1);
        var dev = Gelistirici.YeniOlustur("Ahmet Yılmaz", HataTuru.Runtime);
        await gelistiriciDepo.YazAsync([dev]);

        var h1 = ((Basarili<HataKaydi>)await servis.HataAcAsync("Hata 1", "Açıklama 1", HataTuru.Runtime, OnemDerecesi.Orta)).Deger;
        var h2 = ((Basarili<HataKaydi>)await servis.HataAcAsync("Hata 2", "Açıklama 2", HataTuru.Mantik, OnemDerecesi.Dusuk)).Deger;

        var ilkAtama = await servis.GelistiriciAtaAsync(h1.Id, dev.Id);
        var ikinciAtama = await servis.GelistiriciAtaAsync(h2.Id, dev.Id);

        Assert.IsType<Basarili<HataKaydi>>(ilkAtama);
        Assert.IsType<Hatali<HataKaydi>>(ikinciAtama);
    }

    [Fact]
    public async Task DurumGuncelle_AcikHatayiDogrudanCozulduYapmayaIzinVermez()
    {
        var (servis, _, _, _) = ServisOlustur();
        var acilan = ((Basarili<HataKaydi>)await servis.HataAcAsync("Mantık Hatası", "Hesap yanlış", HataTuru.Mantik, OnemDerecesi.Orta)).Deger;

        var sonuc = await servis.DurumGuncelleAsync(acilan.Id, HataDurumu.Cozuldu);

        Assert.IsType<Hatali<HataKaydi>>(sonuc);
    }

    [Fact]
    public async Task DurumGuncelle_InceleniyorSonrasiCozuldu_KapanmaTarihiniSahteSaattenAlir()
    {
        var (servis, _, _, saat) = ServisOlustur();
        var acilan = ((Basarili<HataKaydi>)await servis.HataAcAsync("Runtime Hatası", "Timeout", HataTuru.Runtime, OnemDerecesi.Yuksek)).Deger;

        await servis.DurumGuncelleAsync(acilan.Id, HataDurumu.Inceleniyor);
        saat.Ilerlet(TimeSpan.FromHours(3));
        var cozumSonucu = await servis.DurumGuncelleAsync(acilan.Id, HataDurumu.Cozuldu);

        var cozulen = Assert.IsType<Basarili<HataKaydi>>(cozumSonucu);
        Assert.Equal(TimeSpan.FromHours(3), cozulen.Deger.KapanmaTarihi - cozulen.Deger.OlusturmaTarihi);
    }

    [Fact]
    public async Task HataAc_BosBaslik_HataliDoner()
    {
        var (servis, _, _, _) = ServisOlustur();

        var sonuc = await servis.HataAcAsync("   ", "Açıklama var", HataTuru.Mantik, OnemDerecesi.Dusuk);

        Assert.IsType<Hatali<HataKaydi>>(sonuc);
    }
}