using Bfs.Iop.Core.Messaging.SearchIndex;
using Bfs.Iop.DataAccess.Abstractions;

namespace Bfs.Iop.Core.Extensions;

internal static class DcatCatalogSearchIndexExtensions
{
    public static async Task NotifyDcatCatalogResourcesChangedAsync(
        this ISearchIndexNotifierService searchIndexNotifier,
        IEnumerable<Guid> datasets,
        IEnumerable<Guid> dataServices,
        CancellationToken cancellationToken)
    {
        foreach (var dataset in datasets.Distinct())
        {
            await searchIndexNotifier.NotifyResourceChangedAsync(
                SearchResourceType.Dataset,
                dataset,
                cancellationToken);
        }

        foreach (var dataService in dataServices.Distinct())
        {
            await searchIndexNotifier.NotifyResourceChangedAsync(
                SearchResourceType.DataService,
                dataService,
                cancellationToken);
        }
    }
}
