using Bfs.Iop.DataAccess.Abstractions;

namespace Bfs.Iop.DataAccess.Contracts;

public interface IDcatCatalogsService : IAuthorizedResourceService
{
    Task<DcatCatalogModel> GetDcatCatalog(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<DcatCatalogModel>> GetDcatCatalogs(
        string? publisherIdentifier, 
        string? tenantIdentifier,
        int page, 
        int pageSize, 
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<DcatCatalogModel>> GetDcatCatalogs(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    Task<PagedResult<DcatCatalogModel>> GetDcatCatalogsFromTenants(
        IEnumerable<string> tenantIdentifiers,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Guid> AddDcatCatalog(DcatCatalogInputModel inputModel, CancellationToken cancellationToken = default);

    Task UpdateDcatCatalog(Guid id, DcatCatalogInputModel updateModel, CancellationToken cancellationToken = default);

    Task DeleteDcatCatalog(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<DcatCatalogModel>> GetDcatCatalogsFromResource(Guid resourceId, int page, int pageSize, CancellationToken cancellationToken = default);
}
