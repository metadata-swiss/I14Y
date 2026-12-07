using Bfs.Iop.Admin.Commands.DcatCatalogRecords;
using Bfs.Iop.Admin.Models;
using Bfs.Iop.Core.Abstractions.Models;
using Bfs.Iop.Core.ApiClient;
using Bfs.Iop.DataAccess.Abstractions;
using Cerise;
using MapsterMapper;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bfs.Iop.Admin.Business.Commands.DcatCatalogRecords;

internal class AddDcatCatalogRecordCommandHandler : IRequestHandler<AddDcatCatalogRecordCommand, DcatCatalogRecordInput>
{
    private readonly IIopCoreApiClient _apiClient;
    private readonly IMapper _mapper;

    public AddDcatCatalogRecordCommandHandler(IIopCoreApiClient apiClient, IMapper mapper)
    {
        _apiClient = apiClient;
        _mapper = mapper;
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

        request.Model.Id = request.Model.PrimaryTopic.ResourceId;
        request.Model.CatalogTitle = _mapper.Map<MultiLanguage>(response.Result.Title);

        return request.Model;
    }
}