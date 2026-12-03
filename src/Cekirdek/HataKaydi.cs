namespace Cekirdek;

public sealed record HataKaydi
{
    public Guid Id { get; init; }
    public string Baslik { get; init; }
    public string Aciklama { get; init; }
    public HataTuru Tur { get; init; }
    public OnemDerecesi Onem { get; init; }
    public Oncelik Oncelik { get; init; }
    public HataDurumu Durum { get; init; }
    public Guid? AtananGelistiriciId { get; init; }
    public DateTime OlusturmaTarihi { get; init; }
    public DateTime? KapanmaTarihi { get; init; }

    public HataKaydi(
        Guid id,
        string baslik,
        string aciklama,
        HataTuru tur,
        OnemDerecesi onem,
        Oncelik onc,
        HataDurumu durum,
        Guid? atananGelistiriciId,
        DateTime olusturmaTarihi,
        DateTime? kapanmaTarihi = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baslik, nameof(baslik));
        ArgumentException.ThrowIfNullOrWhiteSpace(aciklama, nameof(aciklama));
        if (id == Guid.Empty)
            throw new ArgumentException("Hata kimliği boş olamaz.", nameof(id));

        Id = id;
        Baslik = baslik.Trim();
        Aciklama = aciklama.Trim();
        Tur = tur;
        Onem = onem;
        Oncelik = onc;
        Durum = durum;
        AtananGelistiriciId = atananGelistiriciId;
        OlusturmaTarihi = olusturmaTarihi;
        KapanmaTarihi = kapanmaTarihi;
    }

    public static HataKaydi YeniAc(string baslik, string aciklama, HataTuru tur, OnemDerecesi onem)
    {
        var hesaplananOncelik = HataKurallari.OncelikBelirle(tur, onem);
        return new HataKaydi(
            id: Guid.NewGuid(),
            baslik: baslik,
            aciklama: aciklama,
            tur: tur,
            onem: onem,
            onc: hesaplananOncelik,
            durum: HataDurumu.Acik,
            atananGelistiriciId: null,
            olusturmaTarihi: DateTime.UtcNow,
            kapanmaTarihi: null);
    }

    public Sonuc<HataKaydi> GelistiriciAta(Gelistirici gelistirici)
    {
        ArgumentNullException.ThrowIfNull(gelistirici);

        if (!gelistirici.AktifMi)
            return new Hatali<HataKaydi>("Pasif durumdaki geliştiriciye hata atanamaz.");

        if (Durum is HataDurumu.Cozuldu or HataDurumu.Kapali)
            return new Hatali<HataKaydi>("Çözülmüş veya kapatılmış hataya yeni atama yapılamaz.");

        // Açık durumdaki hataya geliştirici atanırsa otomatik 'Inceleniyor'a çekilir
        var yeniDurum = Durum == HataDurumu.Acik ? HataDurumu.Inceleniyor : Durum;

        return new Basarili<HataKaydi>(this with
        {
            AtananGelistiriciId = gelistirici.Id,
            Durum = yeniDurum
        });
    }

    public Sonuc<HataKaydi> DurumDegistir(HataDurumu hedefDurum)
    {
        var dogrulama = HataKurallari.DurumGecisiniDogrula(Durum, hedefDurum);

        return dogrulama switch
        {
            Hatali<HataDurumu>(var neden) => new Hatali<HataKaydi>(neden),
            Basarili<HataDurumu> => new Basarili<HataKaydi>(this with
            {
                Durum = hedefDurum,
                KapanmaTarihi = hedefDurum is HataDurumu.Cozuldu or HataDurumu.Kapali
                    ? DateTime.UtcNow
                    : null
            }),
            _ => throw new InvalidOperationException()
        };
    } 
}