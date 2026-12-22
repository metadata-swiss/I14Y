using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Extensions;

internal static class StoreExtensions
{
    public static TResource CreateResource<TResource>(this IStore store, Guid id) where TResource : MainResource
    {
        ArgumentNullException.ThrowIfNull(store, nameof(store));

        var uri = UriHelper.CreateUriForResource<TResource>(id);
        var model = store.GetModel(uri);

        return model.CreateResource<TResource>(uri);
    }

    public static bool ResourceExists<TResource>(this IStore store, Guid id) where TResource : MainResource
    {
        ArgumentNullException.ThrowIfNull(store, nameof(store));

        var uri = UriHelper.CreateUriForResource<TResource>(id);
        var model = store.GetModel(uri);

        return model is not null && !model.IsEmpty;
    }
}
