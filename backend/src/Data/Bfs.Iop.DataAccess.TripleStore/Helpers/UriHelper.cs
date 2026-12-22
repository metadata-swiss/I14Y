using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Helpers;

internal static class UriHelper
{
    public static UriRef CreateUriForResource<TResource>(Guid id) where TResource : MainResource, IRdfDataResource
    {
        var ns = RdfOntology.MdsData.Namespace.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{TResource.DataPathSegment}/{id}");
    }

    public static UriRef CreateUriForResource(UriRef baseUri, string uriSegment)
    {
        ArgumentNullException.ThrowIfNull(baseUri, nameof(baseUri));
        ArgumentException.ThrowIfNullOrWhiteSpace(uriSegment, nameof(uriSegment));

        var ns = baseUri.AbsoluteUri.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{uriSegment.ToLowerInvariant()}");
    }

    public static UriRef CreateUriForCodeListEntry(Guid conceptId, string codeListEntryCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codeListEntryCode, nameof(codeListEntryCode));

        var conceptUri = CreateUriForResource<IopConcept>(conceptId);
        return new UriRef($"{conceptUri.AbsoluteUri}/{Uri.EscapeDataString(codeListEntryCode)}");
    }
}
