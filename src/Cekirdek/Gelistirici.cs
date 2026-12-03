namespace Cekirdek;

public sealed record Gelistirici
{
    public Guid Id { get; init; }
    public string AdSoyad { get; init; }
    public HataTuru UzmanlikAlani { get; init; }
    public bool AktifMi { get; init; }

    public Gelistirici(Guid id, string adSoyad, HataTuru uzmanlikAlani, bool aktifMi = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(adSoyad, nameof(adSoyad));
        if (id == Guid.Empty)
            throw new ArgumentException("Geliştirici kimliği boş olamaz.", nameof(id));

        Id = id;
        AdSoyad = adSoyad.Trim();
        UzmanlikAlani = uzmanlikAlani;
        AktifMi = aktifMi;
    }

    public static Gelistirici YeniOlustur(string adSoyad, HataTuru uzmanlikAlani) =>
        new(Guid.NewGuid(), adSoyad, uzmanlikAlani, true);
}