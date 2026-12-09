using Microsoft.Extensions.Logging;

namespace Cekirdek;

public sealed class GelistiriciServisi
{
    private readonly IDepo<Gelistirici> _depo;
    private readonly ILogger<GelistiriciServisi> _gunluk;

    public GelistiriciServisi(IDepo<Gelistirici> depo, ILogger<GelistiriciServisi> gunluk)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _gunluk = gunluk ?? throw new ArgumentNullException(nameof(gunluk));
    }

    public async Task<Sonuc<Gelistirici>> EkleAsync(
        string adSoyad,
        HataTuru uzmanlikAlani,
        CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            return new Hatali<Gelistirici>("Geliştirici adı boş olamaz.");

        var mevcutlar = (await _depo.OkuAsync(iptal)).ToList();

        if (mevcutlar.Any(g => g.AdSoyad.Equals(adSoyad.Trim(), StringComparison.OrdinalIgnoreCase)))
            return new Hatali<Gelistirici>("Bu isimde bir geliştirici zaten kayıtlı.");

        var yeni = Gelistirici.YeniOlustur(adSoyad, uzmanlikAlani);
        mevcutlar.Add(yeni);
        await _depo.YazAsync(mevcutlar, iptal);

        _gunluk.LogInformation("Yeni geliştirici eklendi: {AdSoyad} ({Uzmanlik})", yeni.AdSoyad, yeni.UzmanlikAlani);
        return new Basarili<Gelistirici>(yeni);
    }

    public async Task<IReadOnlyList<Gelistirici>> TumunuGetirAsync(CancellationToken iptal = default)
    {
        return await _depo.OkuAsync(iptal);
    }
}