using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Extensions;

internal static class StoreExtensions
{
    public static TResource CreateResource<TResource>(this IStore store, Guid? id = null) where TResource : MainResource
    {
        ArgumentNullException.ThrowIfNull(store, nameof(store));

        var uri = UriHelper.CreateUriForMainResource(Agent.RdfNamespace, Agent.RdfResourceName, id ?? Guid.NewGuid());
        var model = store.GetModel(uri);

        return model.CreateResource<TResource>(uri);
    }
}
