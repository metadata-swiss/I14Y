using Bfs.Iop.Core.Abstractions.Commands.DcatCatalogs;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;

namespace Bfs.Iop.Core.CommandHandlers.DcatCatalogs;

internal sealed class GetDcatCatalogRecordsCommandHandler : IRequestHandler<GetDcatCatalogRecordsCommand, PagedResult<DcatCatalogRecordModel>>
{
    private readonly IDcatCatalogsService _dcatCatalogsService;

    public GetDcatCatalogRecordsCommandHandler(IDcatCatalogsService dcatCatalogsService) => 
        _dcatCatalogsService = dcatCatalogsService ?? throw new ArgumentNullException(nameof(dcatCatalogsService));

    public async Task<PagedResult<DcatCatalogRecordModel>> Handle(GetDcatCatalogRecordsCommand request, CancellationToken cancellationToken)
    {
        (var page, var pageSize) = request.Page.HasValue && request.PageSize.HasValue
           ? (request.Page.Value, request.PageSize.Value)
           : (1, int.MaxValue);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page, nameof(page));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize, nameof(pageSize));

        var dcatCatalog = await _dcatCatalogsService.GetDcatCatalog(request.DcatCatalogId, cancellationToken);

        var resources = dcatCatalog.DataServices
            .Concat(dcatCatalog.Datasets)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var pagedResult = new PagedResult<DcatCatalogRecordModel>
        {
            Page = page,
            PageSize = pageSize is int.MaxValue ? dcatCatalog.DataServices.Count + dcatCatalog.Datasets.Count : pageSize,
            TotalCount = dcatCatalog.DataServices.Count + dcatCatalog.Datasets.Count,
            Results = [.. resources.Select(r => new DcatCatalogRecordModel
            {
                Id = r.Id,
                DcatCatalogId = dcatCatalog.Id,
                PrimaryTopic = new DcatCatalogResourceModel
                {
                    ResourceId = r.Id,
                    ResourceType = dcatCatalog.Datasets.Any(x => x.Id == r.Id) ? DcatCatalogType.Dataset : DcatCatalogType.DataService
                }
            })]
        };

        return pagedResult;
    }
}
