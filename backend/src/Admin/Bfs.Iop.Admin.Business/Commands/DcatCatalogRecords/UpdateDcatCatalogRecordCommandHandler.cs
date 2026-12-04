using Bfs.Iop.Admin.Commands.DcatCatalogRecords;
using Bfs.Iop.Core.Abstractions.Models;
using Bfs.Iop.Core.ApiClient;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Cerise;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bfs.Iop.Admin.Business.Commands.DcatCatalogRecords;

internal class UpdateDcatCatalogRecordCommandHandler : AsyncRequestHandler<UpdateDcatCatalogRecordCommand>
{
    private readonly IIopCoreApiClient _apiClient;  

    public UpdateDcatCatalogRecordCommandHandler(IIopCoreApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    protected override async Task Handle(UpdateDcatCatalogRecordCommand request, CancellationToken cancellationToken)
    {
        // This endpoint will replace a resource for another in the dcatCatalog

        var response = await _apiClient.GetDcatCatalogsByIdAsync(request.Model.CatalogId, cancellationToken);

        if (!response.Result.DataServices.Any(x => x.Id == request.Model.Id) &&
            !response.Result.Datasets.Any(x => x.Id == request.Model.Id))
        {
            throw new NotFoundException($"The resource with id '{request.Model.Id}' was not found in the catalog with id '{request.Model.CatalogId}'.");
        }

        var datasets = response.Result.Datasets.Where(x => x.Id != request.Model.Id).ToList();
        var dataServices = response.Result.DataServices.Where(x => x.Id != request.Model.Id).ToList();

        if (request.Model.PrimaryTopic.ResourceType.Equals(DcatCatalogType.DataService.ToString(), StringComparison.InvariantCultureIgnoreCase))
        {
            dataServices.Add(new() { Id = request.Model.PrimaryTopic.ResourceId });
        }
        else if (request.Model.PrimaryTopic.ResourceType.Equals(DcatCatalogType.Dataset.ToString(), StringComparison.InvariantCultureIgnoreCase))
        {
            datasets.Add(new() { Id = request.Model.PrimaryTopic.ResourceId });
        }
        else
        {
            throw new NotSupportedException($"The resource type '{request.Model.PrimaryTopic.ResourceType}' is not supported.");
        }

        var resourcesModel = new DcatCatalogDataServicesDatasetsInputModel()
        {
            DataServices = [.. dataServices],
            Datasets = [.. datasets]
        };

        await _apiClient.PutDcatCatalogsResourcesByIdAndBodyAsync(request.Model.CatalogId, resourcesModel, cancellationToken);
    }
}