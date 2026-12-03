namespace Bfs.Iop.DataAccess.Relational.Entities;

internal sealed class DcatCatalogDataset : EntityBase
{
    public Guid DcatCatalogId { get; set; }

    public DcatCatalog? DcatCatalog { get; set; }

    public Guid DatasetId { get; set; }

    public Dataset? Dataset { get; set; }
}
