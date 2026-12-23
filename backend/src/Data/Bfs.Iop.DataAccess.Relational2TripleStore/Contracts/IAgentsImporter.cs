namespace Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;

public interface IAgentsImporter
{
    Task<ImportResult> ImportAgentAsync(Guid id, CancellationToken cancellationToken);

    Task<ImportResult> ImportAgentsAsync(CancellationToken cancellationToken);

    string ExportAgent(Guid id);
}
