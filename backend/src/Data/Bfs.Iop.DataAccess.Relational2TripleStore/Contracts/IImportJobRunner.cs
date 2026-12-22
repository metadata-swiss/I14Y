namespace Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;

public interface IImportJobRunner
{
    /// <summary>
    /// Queues a full import. Returns false when an import is already running.
    /// </summary>
    bool TryStart();
}
