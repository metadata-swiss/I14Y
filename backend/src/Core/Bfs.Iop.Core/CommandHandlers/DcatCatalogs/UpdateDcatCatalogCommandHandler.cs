using Bfs.Iop.AuditTrail.Abstractions.Models;
using Bfs.Iop.Core.Abstractions.Commands.DcatCatalogs;
using Bfs.Iop.Core.Extensions;
using Bfs.Iop.Core.Messaging.AuditTrail;
using Bfs.Iop.Core.Messaging.SearchIndex;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;

namespace Bfs.Iop.Core.CommandHandlers.DcatCatalogs;

internal sealed class UpdateDcatCatalogCommandHandler : AsyncRequestHandler<UpdateDcatCatalogCommand>
{
    private readonly IDcatCatalogsService _dcatCatalogsService;
    private readonly IAuditTrailNotifierService _auditTrailNotifierService;

    private readonly ISearchIndexNotifierService _searchIndexNotifier;

    public UpdateDcatCatalogCommandHandler(
        IDcatCatalogsService dcatCatalogsService,
        IAuditTrailNotifierService auditTrailNotifierService,
        ISearchIndexNotifierService searchIndexNotifier)
    {
        _dcatCatalogsService = dcatCatalogsService ?? throw new ArgumentNullException(nameof(dcatCatalogsService));
        _auditTrailNotifierService = auditTrailNotifierService ?? throw new ArgumentNullException(nameof(auditTrailNotifierService));
        _searchIndexNotifier = searchIndexNotifier ?? throw new ArgumentNullException(nameof(searchIndexNotifier));
    }

    protected override async Task Handle(UpdateDcatCatalogCommand request, CancellationToken cancellationToken)
    {
        var previousCatalog = await _dcatCatalogsService.GetDcatCatalog(request.Id, cancellationToken);

        await _dcatCatalogsService.UpdateDcatCatalog(request.Id, request.UpdateModel, cancellationToken);

        await _auditTrailNotifierService.NotifyResourceUpdatedAsync(AuditTrailResourceType.DcatCatalog, request.Id, cancellationToken);

        await _searchIndexNotifier.NotifyDcatCatalogResourcesChangedAsync(
            request.UpdateModel.Datasets.Select(x => x.Id).Concat(previousCatalog.Datasets.Select(x => x.Id)),
            request.UpdateModel.DataServices.Select(x => x.Id).Concat(previousCatalog.DataServices.Select(x => x.Id)),
            cancellationToken);
    }
}
