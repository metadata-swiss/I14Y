using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Microsoft.AspNetCore.Http;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Helpers;

internal static class UriHelper
{
    public static UriRef CreateUriForMainResource(string baseUri, string rdfResourceName, Guid id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUri, nameof(baseUri));
        ArgumentException.ThrowIfNullOrWhiteSpace(rdfResourceName, nameof(rdfResourceName));

        var ns = baseUri.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{rdfResourceName.ToLowerInvariant()}/{id}");
    }

    public static UriRef CreateUriForResource(UriRef baseUri, string rdfResourceName)
    {
        ArgumentNullException.ThrowIfNull(baseUri, nameof(baseUri));
        ArgumentException.ThrowIfNullOrWhiteSpace(rdfResourceName, nameof(rdfResourceName));

        var ns = baseUri.AbsoluteUri.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{rdfResourceName.ToLowerInvariant()}");
    }

    public static UriRef CreateUriForCodeListEntry(Guid conceptId, string codeListEntryValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codeListEntryValue, nameof(codeListEntryValue));

        var conceptUri = CreateUriForMainResource(IopConcept.RdfNamespace, IopConcept.RdfResourceName, conceptId);
        return new UriRef($"{conceptUri.AbsoluteUri}/{Uri.EscapeDataString(codeListEntryValue)}");
    }
}
