using Bfs.Iop.Admin.Commands.DcatCatalogRecords;
using Bfs.Iop.Core.Abstractions.Models;
using Bfs.Iop.Core.ApiClient;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Cerise;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bfs.Iop.Admin.Business.Commands.DcatCatalogRecords;

internal class DeleteDcatCatalogRecordCommandHandler : AsyncRequestHandler<DeleteDcatCatalogRecordCommand>
{
    private readonly IIopCoreApiClient _apiClient;

    public DeleteDcatCatalogRecordCommandHandler(IIopCoreApiClient client) => _apiClient = client;

    protected override async Task Handle(DeleteDcatCatalogRecordCommand request, CancellationToken cancellationToken)
    {
        var response = await _apiClient.GetDcatCatalogsByIdAsync(request.CatalogId, cancellationToken);

        if (!response.Result.DataServices.Any(x => x.Id == request.CatalogRecordId) &&
            !response.Result.Datasets.Any(x => x.Id == request.CatalogRecordId))
        {
            throw new NotFoundException($"The resource with id '{request.CatalogRecordId}' was not found in the catalog with id '{request.CatalogId}'.");
        }

        var inputModel = new DcatCatalogDataServicesDatasetsInputModel()
        {
            DataServices = [.. response.Result.DataServices.Where(x => x.Id != request.CatalogRecordId)],
            Datasets = [.. response.Result.Datasets.Where(x => x.Id != request.CatalogRecordId)]
        };

        await _apiClient.PutDcatCatalogsResourcesByIdAndBodyAsync(request.CatalogId, inputModel, cancellationToken);
    }
}