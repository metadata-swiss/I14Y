using Bfs.Iop.Core.Abstractions.Commands.DcatCatalogs;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;

namespace Bfs.Iop.Core.CommandHandlers.DcatCatalogs;

internal sealed class GetDcatCatalogRecordCommandHandler : IRequestHandler<GetDcatCatalogRecordCommand, DcatCatalogRecordModel>
{
    private readonly IDcatCatalogsService _dcatCatalogsService;

    public GetDcatCatalogRecordCommandHandler(IDcatCatalogsService dcatCatalogsService) =>
        _dcatCatalogsService = dcatCatalogsService ?? throw new ArgumentNullException(nameof(dcatCatalogsService));

    public async Task<DcatCatalogRecordModel> Handle(GetDcatCatalogRecordCommand request, CancellationToken cancellationToken)
    {
        var dcatCatalog = await _dcatCatalogsService.GetDcatCatalog(request.DcatCatalogId, cancellationToken);

        if (!dcatCatalog.DataServices.Any(x => x.Id == request.DcatCatalogRecordId) &&
            !dcatCatalog.Datasets.Any(x => x.Id == request.DcatCatalogRecordId))
        {
            throw new NotFoundException($"The resource with id '{request.DcatCatalogRecordId}' was not found in the catalog with id '{request.DcatCatalogId}'.");
        }

        return new()
        {
            Id = request.DcatCatalogRecordId,
            DcatCatalogId = dcatCatalog.Id,
            PrimaryTopic = new DcatCatalogResourceModel
            {
                ResourceId = request.DcatCatalogRecordId,
                ResourceType = dcatCatalog.Datasets.Any(x => x.Id == request.DcatCatalogRecordId) ? DcatCatalogType.Dataset : DcatCatalogType.DataService
            }
        };
    }
}
