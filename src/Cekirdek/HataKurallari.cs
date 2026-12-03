namespace Cekirdek;

public static class HataKurallari
{
    // Hata türü ve önem derecesine göre otomatik öncelik belirleme (Tuple Pattern)
    public static Oncelik OncelikBelirle(HataTuru tur, OnemDerecesi onem) => (tur, onem) switch
{
    (_, OnemDerecesi.Kritik) => Oncelik.Acil,
    (HataTuru.Derleme, OnemDerecesi.Yuksek) => Oncelik.Acil,
    (HataTuru.Runtime, OnemDerecesi.Yuksek) => Oncelik.Yuksek,
    (HataTuru.Mantik, OnemDerecesi.Yuksek) => Oncelik.Normal,
    (_, OnemDerecesi.Orta) => Oncelik.Normal,
    _ => Oncelik.Dusuk
};

    // Durum geçiş kuralları (State Machine - Tuple Pattern)
    public static Sonuc<HataDurumu> DurumGecisiniDogrula(HataDurumu mevcut, HataDurumu hedef)
    {
        if (mevcut == hedef)
            return new Hatali<HataDurumu>($"Hata zaten '{mevcut}' durumunda.");

        return (mevcut, hedef) switch
        {
            (HataDurumu.Acik, HataDurumu.Inceleniyor) => new Basarili<HataDurumu>(hedef),
            (HataDurumu.Acik, HataDurumu.Cozuldu) => new Hatali<HataDurumu>("Açık bir hata incelenmeden doğrudan çözüldü yapılamaz."),
            (HataDurumu.Inceleniyor, HataDurumu.Cozuldu or HataDurumu.Acik) => new Basarili<HataDurumu>(hedef),
            (HataDurumu.Cozuldu, HataDurumu.Kapali or HataDurumu.YenidenAcildi) => new Basarili<HataDurumu>(hedef),
            (HataDurumu.YenidenAcildi, HataDurumu.Inceleniyor) => new Basarili<HataDurumu>(hedef),
            (HataDurumu.Kapali, _) => new Hatali<HataDurumu>("Kapatılmış bir hatanın durumu değiştirilemez."),
            _ => new Hatali<HataDurumu>($"'{mevcut}' durumundan '{hedef}' durumuna geçişe izin verilmiyor.")
        };
    }

    // İlişkisel desen (Relational Pattern) örneği: Çözüm süresi performans değerlendirmesi
    public static string CozumSuresiDegerlendir(TimeSpan sure) => sure.TotalHours switch
    {
        < 0 => "Geçersiz süre",
        <= 2 => "Çok Hızlı (SLA İçi)",
        <= 24 => "Normal (1 Gün İçi)",
        <= 72 => "Gecikmeli",
        _ => "Kritik Gecikme"
    };
}