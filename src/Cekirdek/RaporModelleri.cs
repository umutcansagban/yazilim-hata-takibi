namespace Cekirdek;

public sealed record GelistiriciIsYukuRaporu(
    Guid GelistiriciId,
    string AdSoyad,
    HataTuru UzmanlikAlani,
    int AktifHataSayisi,
    int CozulenHataSayisi);

public sealed record HataTurDagilimiRaporu(
    HataTuru Tur,
    int ToplamSayi,
    int AcikSayi,
    double Yuzde);

public sealed record CozumSuresiOzeti(
    int CozulenToplamHata,
    double OrtalamaSaat,
    string PerformansDegerlendirmesi);