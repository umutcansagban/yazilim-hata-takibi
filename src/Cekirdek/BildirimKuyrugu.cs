using System.Threading.Channels;

namespace Cekirdek;

public sealed record HataBildirimi(
    Guid HataId,
    string Baslik,
    Oncelik Oncelik,
    DateTimeOffset Zaman);

public sealed class BildirimKuyrugu
{
    private readonly Channel<HataBildirimi> _kanal;

    public BildirimKuyrugu(int kapasite = 100)
    {
        var secenekler = new BoundedChannelOptions(kapasite)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        };

        _kanal = Channel.CreateBounded<HataBildirimi>(secenekler);
    }

    public bool Ekle(HataBildirimi bildirim)
        => _kanal.Writer.TryWrite(bildirim);

    public IAsyncEnumerable<HataBildirimi> TumunuOkuAsync(CancellationToken iptal = default)
        => _kanal.Reader.ReadAllAsync(iptal);

    public void Tamamla()
        => _kanal.Writer.TryComplete();
}