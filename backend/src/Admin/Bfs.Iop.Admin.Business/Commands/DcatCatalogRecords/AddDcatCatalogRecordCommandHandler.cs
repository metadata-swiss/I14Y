using Bfs.Iop.Admin.Commands.DcatCatalogRecords;
using Bfs.Iop.Admin.Models;
using Bfs.Iop.Core.Abstractions.Models;
using Bfs.Iop.Core.ApiClient;
using Bfs.Iop.DataAccess.Abstractions;
using Cerise;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bfs.Iop.Admin.Business.Commands.DcatCatalogRecords;

internal class AddDcatCatalogRecordCommandHandler : IRequestHandler<AddDcatCatalogRecordCommand, DcatCatalogRecordInput>
{
    private readonly IIopCoreApiClient _apiClient;

    public AddDcatCatalogRecordCommandHandler(IIopCoreApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<DcatCatalogRecordInput> Handle(AddDcatCatalogRecordCommand request, CancellationToken cancellationToken)
    {
        var response = await _apiClient.GetDcatCatalogsByIdAsync(request.Model.CatalogId, cancellationToken);

        var datasets = response.Result.Datasets.ToList();
        var dataServices = response.Result.DataServices.ToList();

        if (request.Model.PrimaryTopic.ResourceType.Equals(DcatCatalogType.Dataset.ToString(), StringComparison.InvariantCultureIgnoreCase))
        {
            datasets.Add(new IdModel() { Id = request.Model.PrimaryTopic.ResourceId });
        }
        else if (request.Model.PrimaryTopic.ResourceType.Equals(DcatCatalogType.DataService.ToString(), StringComparison.InvariantCultureIgnoreCase))
        {
            dataServices.Add(new IdModel() { Id = request.Model.PrimaryTopic.ResourceId });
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

        return request.Model;
    }
}