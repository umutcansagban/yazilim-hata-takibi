namespace Cekirdek;

public readonly record struct AyristirilmisEtiket(string Modul, int Kod);

public static class EtiketAyristirici
{
    // Örnek girdi: "[API-404] Kullanici bulunamadi" -> Modul: "API", Kod: 404
    public static bool TryAyristir(ReadOnlySpan<char> metin, out AyristirilmisEtiket sonuc)
    {
        sonuc = default;

        metin = metin.TrimStart();
        if (metin.Length < 5 || metin[0] != '[')
            return false;

        int kapanisIndeksi = metin.IndexOf(']');
        if (kapanisIndeksi <= 2)
            return false;

        ReadOnlySpan<char> etiketIci = metin.Slice(1, kapanisIndeksi - 1);
        int tireIndeksi = etiketIci.IndexOf('-');
        if (tireIndeksi <= 0 || tireIndeksi >= etiketIci.Length - 1)
            return false;

        ReadOnlySpan<char> modulSpan = etiketIci.Slice(0, tireIndeksi).Trim();
        ReadOnlySpan<char> kodSpan = etiketIci.Slice(tireIndeksi + 1).Trim();

        if (modulSpan.IsEmpty || !int.TryParse(kodSpan, out int kod) || kod <= 0)
            return false;

        sonuc = new AyristirilmisEtiket(modulSpan.ToString(), kod);
        return true;
    }
}