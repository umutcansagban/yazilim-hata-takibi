using Cekirdek;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Uygulama;

public sealed class BildirimIsleyicisi(
    BildirimKuyrugu kuyruk,
    ILogger<BildirimIsleyicisi> gunluk) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        gunluk.LogInformation("Arka plan bildirim kuyruğu başlatıldı");

        try
        {
            await foreach (var bildirim in kuyruk.TumunuOkuAsync(stoppingToken))
            {
                gunluk.LogWarning(
                    "[ARKA PLAN BİLDİRİM] Kritik hata kuyruktan işlendi: {HataId} - {Baslik} ({Oncelik}) @ {Zaman:HH:mm:ss}",
                    bildirim.HataId,
                    bildirim.Baslik,
                    bildirim.Oncelik,
                    bildirim.Zaman);
            }
        }
        catch (OperationCanceledException)
        {
            // Uygulama kapanırken normal çıkış
        }
        finally
        {
            kuyruk.Tamamla();
            gunluk.LogInformation("Arka plan bildirim kuyruğu durduruldu");
        }
    }
}