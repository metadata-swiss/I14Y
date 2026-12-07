using Bfs.Iop.Core.Abstractions.Commands.AllowActions;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;

namespace Bfs.Iop.Core.CommandHandlers.AllowActions;

internal sealed class GetAllowActionCommandHandler : IRequestHandler<GetAllowActionCommand, IEnumerable<AllowActionResult>>
{
    private readonly IDataServicesService _dataServicesService;
    private readonly IDatasetsService _datasetsService;
    private readonly IIopConceptsService _conceptsService;
    private readonly IPublicServicesService _publicServicesService;
    private readonly IMappingTablesService _mappingTablesService;

    private readonly IDcatCatalogsService _dcatCatalogsService;

    public GetAllowActionCommandHandler(
        IDataServicesService dataServicesService,
        IDatasetsService datasetsService,
        IIopConceptsService conceptsService,
        IPublicServicesService publicServicesService,
        IMappingTablesService mappingTablesService,
        IDcatCatalogsService dcatCatalogsService)
    {
        _conceptsService = conceptsService ?? throw new ArgumentNullException(nameof(conceptsService));
        _dataServicesService = dataServicesService ?? throw new ArgumentNullException(nameof(dataServicesService));
        _datasetsService = datasetsService ?? throw new ArgumentNullException(nameof(datasetsService));
        _publicServicesService = publicServicesService ?? throw new ArgumentNullException(nameof(publicServicesService));
        _dcatCatalogsService = dcatCatalogsService ?? throw new ArgumentNullException(nameof(dcatCatalogsService));
        _mappingTablesService = mappingTablesService ?? throw new ArgumentNullException(nameof(mappingTablesService));
    }

    public Task<IEnumerable<AllowActionResult>> Handle(GetAllowActionCommand request, CancellationToken cancellationToken)
    {
        var task = request.ResourceType switch
        {
            AllowActionResourceType.Dataset => _datasetsService.GetUserAllowActionInfo(request.ResourceId, cancellationToken),
            AllowActionResourceType.DataService => _dataServicesService.GetUserAllowActionInfo(request.ResourceId, cancellationToken),
            AllowActionResourceType.DcatCatalogRecord => HandleDcatCatalogRecord(request.ResourceId, cancellationToken),
            AllowActionResourceType.Concept => _conceptsService.GetUserAllowActionInfo(request.ResourceId, cancellationToken),
            AllowActionResourceType.PublicService => _publicServicesService.GetUserAllowActionInfo(request.ResourceId, cancellationToken),
            AllowActionResourceType.MappingTable => _mappingTablesService.GetUserAllowActionInfo(request.ResourceId, cancellationToken),
            _ => throw new NotSupportedException($"The resource type '{request.ResourceType}' is not supported.")
        };

        return task;
    }

    private async Task<IEnumerable<AllowActionResult>> HandleDcatCatalogRecord(Guid resourceId, CancellationToken cancellationToken)
    { 
        return await IsDataset(resourceId, cancellationToken)
            ? await _datasetsService.GetUserAllowActionInfo(resourceId, cancellationToken)
            : await _dataServicesService.GetUserAllowActionInfo(resourceId, cancellationToken);
    }

    private async Task<bool> IsDataset(Guid resourceId, CancellationToken cancellationToken)
    {
        try
        {
            await _datasetsService.GetDataset(resourceId, cancellationToken);
            return true;
        }
        catch (Exception ex) when (ex is ForbiddenException or UnauthorizedException)
        {
            return true;
        }
        catch (NotFoundException)
        {
            return false;
        }
    }
}
