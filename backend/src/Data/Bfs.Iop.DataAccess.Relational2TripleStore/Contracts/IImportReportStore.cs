namespace Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;

public interface IImportReportStore
{
    void Save(ImportReport report);

    ImportReport? Get();
}
