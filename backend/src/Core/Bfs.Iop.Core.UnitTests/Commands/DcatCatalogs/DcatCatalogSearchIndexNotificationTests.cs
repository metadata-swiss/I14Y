using Bfs.Iop.Core.Abstractions.Commands.DcatCatalogs;
using Bfs.Iop.Core.CommandHandlers.DcatCatalogs;
using Bfs.Iop.Core.Messaging.AuditTrail;
using Bfs.Iop.Core.Messaging.SearchIndex;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Contracts;
using Cerise;
using NSubstitute;

namespace Bfs.Iop.Core.UnitTests.Commands.DcatCatalogs;

[TestFixture]
internal sealed class DcatCatalogSearchIndexNotificationTests
{
    private static readonly Guid CatalogId = Guid.NewGuid();

    private IDcatCatalogsService _dcatCatalogsService = null!;
    private IAuditTrailNotifierService _auditTrail = null!;
    private ISearchIndexNotifierService _searchIndex = null!;
    private ISearchIndexProviderService _searchIndexProvider = null!;

    [SetUp]
    public void SetUp()
    {
        _dcatCatalogsService = Substitute.For<IDcatCatalogsService>();
        _auditTrail = Substitute.For<IAuditTrailNotifierService>();
        _searchIndex = Substitute.For<ISearchIndexNotifierService>();
        _searchIndexProvider = Substitute.For<ISearchIndexProviderService>();
    }

    private static DcatCatalogResourceModel Topic(Guid id, DcatCatalogType type = DcatCatalogType.Dataset) =>
        new() { ResourceId = id, ResourceType = type };

    [Test]
    public async Task Deleting_a_catalogue_reindexes_every_resource_it_recorded_after_the_delete()
    {
        var dataset = Guid.NewGuid();
        var dataService = Guid.NewGuid();

        _searchIndexProvider.GetDcatCatalogResources(CatalogId, Arg.Any<CancellationToken>())
            .Returns([Topic(dataset), Topic(dataService, DcatCatalogType.DataService)]);

        IRequestHandler<DeleteDcatCatalogCommand> handler =
            new DeleteDcatCatalogCommandHandler(_dcatCatalogsService, _auditTrail, _searchIndex, _searchIndexProvider);

        await handler.Handle(new DeleteDcatCatalogCommand(CatalogId), CancellationToken.None);

        Received.InOrder(() =>
        {
            _dcatCatalogsService.DeleteDcatCatalog(CatalogId, Arg.Any<CancellationToken>());
            _searchIndex.NotifyResourceChangedAsync(SearchResourceType.Dataset, dataset, Arg.Any<CancellationToken>());
            _searchIndex.NotifyResourceChangedAsync(SearchResourceType.DataService, dataService, Arg.Any<CancellationToken>());
        });
    }
}
