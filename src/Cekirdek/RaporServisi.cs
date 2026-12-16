namespace Cekirdek;

public sealed class RaporServisi
{
    private readonly IDepo<HataKaydi> _hataDepo;
    private readonly IDepo<Gelistirici> _gelistiriciDepo;

    public RaporServisi(IDepo<HataKaydi> hataDepo, IDepo<Gelistirici> gelistiriciDepo)
    {
        _hataDepo = hataDepo ?? throw new ArgumentNullException(nameof(hataDepo));
        _gelistiriciDepo = gelistiriciDepo ?? throw new ArgumentNullException(nameof(gelistiriciDepo));
    }

    // 1. LINQ Sorgusu: Filtreleme (Where) + Çoklu Sıralama (OrderByDescending, ThenBy)
    public async Task<IReadOnlyList<HataKaydi>> OncelikliBekleyenHatalarAsync(CancellationToken iptal = default)
    {
        var hatalar = await _hataDepo.OkuAsync(iptal);

        return hatalar
            .Where(h => h.Durum is not (HataDurumu.Cozuldu or HataDurumu.Kapali))
            .OrderByDescending(h => h.Oncelik)
            .ThenBy(h => h.OlusturmaTarihi)
            .ToList();
    }

    // 2. LINQ Sorgusu: Gruplama (GroupBy) + Birleştirme
    public async Task<IReadOnlyList<GelistiriciIsYukuRaporu>> GelistiriciIsYukuRaporuAsync(CancellationToken iptal = default)
    {
        var hatalar = await _hataDepo.OkuAsync(iptal);
        var gelistiriciler = await _gelistiriciDepo.OkuAsync(iptal);

        var hataGruplari = hatalar
            .Where(h => h.AtananGelistiriciId.HasValue)
            .GroupBy(h => h.AtananGelistiriciId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        return gelistiriciler
            .Select(g =>
            {
                var kayitlar = hataGruplari.GetValueOrDefault(g.Id, []);
                var aktifSayi = kayitlar.Count(h => h.Durum is HataDurumu.Acik or HataDurumu.Inceleniyor or HataDurumu.YenidenAcildi);
                var cozulenSayi = kayitlar.Count(h => h.Durum is HataDurumu.Cozuldu or HataDurumu.Kapali);

                return new GelistiriciIsYukuRaporu(g.Id, g.AdSoyad, g.UzmanlikAlani, aktifSayi, cozulenSayi);
            })
            .OrderByDescending(r => r.AktifHataSayisi)
            .ThenBy(r => r.AdSoyad)
            .ToList();
    }

    // 3. LINQ Sorgusu: Hata Türüne Göre Gruplama ve Yüzde Hesabı
    public async Task<IReadOnlyList<HataTurDagilimiRaporu>> HataTurDagilimiAsync(CancellationToken iptal = default)
    {
        var hatalar = await _hataDepo.OkuAsync(iptal);
        if (hatalar.Count == 0)
            return [];

        double toplam = hatalar.Count;

        return hatalar
            .GroupBy(h => h.Tur)
            .Select(g => new HataTurDagilimiRaporu(
                Tur: g.Key,
                ToplamSayi: g.Count(),
                AcikSayi: g.Count(h => h.Durum is not (HataDurumu.Cozuldu or HataDurumu.Kapali)),
                Yuzde: Math.Round((g.Count() / toplam) * 100, 1)))
            .OrderByDescending(r => r.ToplamSayi)
            .ToList();
    }

    // 4. LINQ Sorgusu: Çözülen Hataların Ortalama Çözüm Süresi (Average)
    public async Task<CozumSuresiOzeti> OrtalamaCozumSuresiAsync(CancellationToken iptal = default)
    {
        var hatalar = await _hataDepo.OkuAsync(iptal);

        var cozulenler = hatalar
            .Where(h => h.Durum is HataDurumu.Cozuldu or HataDurumu.Kapali && h.KapanmaTarihi.HasValue)
            .ToList();

        if (cozulenler.Count == 0)
            return new CozumSuresiOzeti(0, 0, "Henüz çözülen hata yok");

        var ortalamaSaat = cozulenler
            .Average(h => (h.KapanmaTarihi!.Value - h.OlusturmaTarihi).TotalHours);

        var yuvarlanmis = Math.Round(ortalamaSaat, 2);
        var yorum = HataKurallari.CozumSuresiDegerlendir(TimeSpan.FromHours(ortalamaSaat));

        return new CozumSuresiOzeti(cozulenler.Count, yuvarlanmis, yorum);
    }
}