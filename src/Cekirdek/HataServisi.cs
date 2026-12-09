using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cekirdek;

public sealed class HataServisi
{
    private readonly IDepo<HataKaydi> _hataDepo;
    private readonly IDepo<Gelistirici> _gelistiriciDepo;
    private readonly HataYonetimiAyarlari _ayarlar;
    private readonly TimeProvider _saat;
    private readonly ILogger<HataServisi> _gunluk;

    public event Action<HataKaydi>? KritikHataAcildi;
    public event Action<Gelistirici, int>? GelistiriciKapasitesiDoldu;

    public HataServisi(
        IDepo<HataKaydi> hataDepo,
        IDepo<Gelistirici> gelistiriciDepo,
        IOptions<HataYonetimiAyarlari> ayarlar,
        TimeProvider saat,
        ILogger<HataServisi> gunluk)
    {
        _hataDepo = hataDepo ?? throw new ArgumentNullException(nameof(hataDepo));
        _gelistiriciDepo = gelistiriciDepo ?? throw new ArgumentNullException(nameof(gelistiriciDepo));
        _ayarlar = ayarlar?.Value ?? throw new ArgumentNullException(nameof(ayarlar));
        _saat = saat ?? throw new ArgumentNullException(nameof(saat));
        _gunluk = gunluk ?? throw new ArgumentNullException(nameof(gunluk));
    }

    public async Task<Sonuc<HataKaydi>> HataAcAsync(
        string baslik,
        string aciklama,
        HataTuru tur,
        OnemDerecesi onem,
        CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            return new Hatali<HataKaydi>("Hata başlığı boş olamaz.");
        if (string.IsNullOrWhiteSpace(aciklama))
            return new Hatali<HataKaydi>("Hata açıklaması boş olamaz.");

        var oncelik = HataKurallari.OncelikBelirle(tur, onem);
        var kayit = new HataKaydi(
            id: Guid.NewGuid(),
            baslik: baslik,
            aciklama: aciklama,
            tur: tur,
            onem: onem,
            onc: oncelik,
            durum: HataDurumu.Acik,
            atananGelistiriciId: null,
            olusturmaTarihi: _saat.GetUtcNow().UtcDateTime);

        var hatalar = (await _hataDepo.OkuAsync(iptal)).ToList();
        hatalar.Add(kayit);
        await _hataDepo.YazAsync(hatalar, iptal);

        _gunluk.LogInformation("Hata açıldı: {Id} - {Baslik} [{Oncelik}]", kayit.Id, kayit.Baslik, kayit.Oncelik);

        if (kayit.Onem == OnemDerecesi.Kritik)
        {
            KritikHataAcildi?.Invoke(kayit);
        }

        return new Basarili<HataKaydi>(kayit);
    }

    public async Task<Sonuc<HataKaydi>> GelistiriciAtaAsync(
        Guid hataId,
        Guid gelistiriciId,
        CancellationToken iptal = default)
    {
        var hatalar = (await _hataDepo.OkuAsync(iptal)).ToList();
        var indeks = hatalar.FindIndex(h => h.Id == hataId);
        if (indeks < 0)
            return new Hatali<HataKaydi>("Belirtilen hata kaydı bulunamadı.");

        var gelistiriciler = await _gelistiriciDepo.OkuAsync(iptal);
        var gelistirici = gelistiriciler.FirstOrDefault(g => g.Id == gelistiriciId);
        if (gelistirici is null)
            return new Hatali<HataKaydi>("Belirtilen geliştirici bulunamadı.");

        var aktifHataSayisi = hatalar.Count(h =>
            h.AtananGelistiriciId == gelistiriciId &&
            h.Durum is HataDurumu.Acik or HataDurumu.Inceleniyor or HataDurumu.YenidenAcildi);

        if (aktifHataSayisi >= _ayarlar.GelistiriciMaxAktifHata)
            return new Hatali<HataKaydi>(
                $"Geliştirici maksimum aktif hata sınırına ({_ayarlar.GelistiriciMaxAktifHata}) ulaştı.");

        var atamaSonucu = hatalar[indeks].GelistiriciAta(gelistirici);
        if (atamaSonucu is Hatali<HataKaydi> hata)
            return hata;

        var guncelHata = ((Basarili<HataKaydi>)atamaSonucu).Deger;
        hatalar[indeks] = guncelHata;
        await _hataDepo.YazAsync(hatalar, iptal);

        _gunluk.LogInformation("Hata ({HataId}) geliştiriciye ({Gelistirici}) atandı.", hataId, gelistirici.AdSoyad);

        if (aktifHataSayisi + 1 == _ayarlar.GelistiriciMaxAktifHata)
        {
            GelistiriciKapasitesiDoldu?.Invoke(gelistirici, aktifHataSayisi + 1);
        }

        return new Basarili<HataKaydi>(guncelHata);
    }

    public async Task<Sonuc<HataKaydi>> DurumGuncelleAsync(
        Guid hataId,
        HataDurumu yeniDurum,
        CancellationToken iptal = default)
    {
        var hatalar = (await _hataDepo.OkuAsync(iptal)).ToList();
        var indeks = hatalar.FindIndex(h => h.Id == hataId);
        if (indeks < 0)
            return new Hatali<HataKaydi>("Belirtilen hata kaydı bulunamadı.");

        var gecisSonucu = hatalar[indeks].DurumDegistir(yeniDurum);
        if (gecisSonucu is Hatali<HataKaydi> hata)
            return hata;

        var guncel = ((Basarili<HataKaydi>)gecisSonucu).Deger;
        if (yeniDurum is HataDurumu.Cozuldu or HataDurumu.Kapali)
        {
            guncel = guncel with { KapanmaTarihi = _saat.GetUtcNow().UtcDateTime };
        }

        hatalar[indeks] = guncel;
        await _hataDepo.YazAsync(hatalar, iptal);

        _gunluk.LogInformation("Hata ({HataId}) durumu güncellendi: {Durum}", hataId, yeniDurum);
        return new Basarili<HataKaydi>(guncel);
    }

    public async Task<IReadOnlyList<HataKaydi>> TumHatalariGetirAsync(CancellationToken iptal = default)
    {
        return await _hataDepo.OkuAsync(iptal);
    }
}