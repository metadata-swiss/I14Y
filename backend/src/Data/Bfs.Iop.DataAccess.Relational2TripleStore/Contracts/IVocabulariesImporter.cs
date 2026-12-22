namespace Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;

public interface IVocabulariesImporter
{
    Task<ImportResult> ImportVocabulariesAsync(CancellationToken cancellationToken = default);
}
