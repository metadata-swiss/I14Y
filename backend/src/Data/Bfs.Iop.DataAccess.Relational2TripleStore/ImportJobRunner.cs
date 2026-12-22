using Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;
using System.Threading.Channels;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

internal sealed class ImportJobRunner : IImportJobRunner
{
    private readonly Channel<bool> _channel = Channel.CreateBounded<bool>(1);
    private int _isRunning;

    public ChannelReader<bool> Reader => _channel.Reader;

    public bool TryStart()
    {
        if (Interlocked.CompareExchange(ref _isRunning, 1, 0) != 0)
        {
            return false;
        }

        if (!_channel.Writer.TryWrite(true))
        {
            Complete();
            return false;
        }

        return true;
    }

    public void Complete() => Interlocked.Exchange(ref _isRunning, 0);
}
