using Bfs.Iop.Core.Abstractions.Commands.DcatCatalogs;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;

namespace Bfs.Iop.Core.CommandHandlers.DcatCatalogs;

internal sealed class GetDcatCatalogRecordsFromResourceCommandHandler : IRequestHandler<GetDcatCatalogRecordsFromResourceCommand, PagedResult<DcatCatalogRecordModel>>
{
    private readonly IDcatCatalogsService _dcatCatalogsService;

    public GetDcatCatalogRecordsFromResourceCommandHandler(IDcatCatalogsService dcatCatalogsService) => 
        _dcatCatalogsService = dcatCatalogsService ?? throw new ArgumentNullException(nameof(dcatCatalogsService));

    public async Task<PagedResult<DcatCatalogRecordModel>> Handle(GetDcatCatalogRecordsFromResourceCommand request, CancellationToken cancellationToken)
    {
        (var page, var pageSize) = request.Page.HasValue && request.PageSize.HasValue
            ? (request.Page.Value, request.PageSize.Value)
            : (1, int.MaxValue);

        var catalogs = await _dcatCatalogsService.GetDcatCatalogsFromResource(request.ResourceId, page, pageSize, cancellationToken);

        var results = catalogs.Results.Select(x =>
        {
            return new DcatCatalogRecordModel
            {
                Id = request.ResourceId,
                DcatCatalogId = x.Id,
                PrimaryTopic = new DcatCatalogResourceModel
                {
                    ResourceId = request.ResourceId,
                    ResourceType = x.Datasets.Any(ds => ds.Id == request.ResourceId) ? DcatCatalogType.Dataset : DcatCatalogType.DataService
                }
            };
        }).ToList();

        return new PagedResult<DcatCatalogRecordModel>
        {
            Page = catalogs.Page,
            PageSize = catalogs.PageSize,
            Results = results.AsReadOnly(),
            TotalCount = catalogs.TotalCount
        };
    }
}
