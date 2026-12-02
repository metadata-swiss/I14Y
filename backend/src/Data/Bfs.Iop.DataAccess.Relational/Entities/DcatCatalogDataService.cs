namespace Bfs.Iop.DataAccess.Relational.Entities;

internal sealed class DcatCatalogDataService : EntityBase
{
    public Guid DcatCatalogId { get; set; }

    public DcatCatalog? DcatCatalog { get; set; }

    public Guid DataServiceId { get; set; }

    public DataService? DataService { get; set; }
}
