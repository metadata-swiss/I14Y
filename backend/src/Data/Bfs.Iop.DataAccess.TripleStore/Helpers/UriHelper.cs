using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Helpers;

internal static class UriHelper
{
    public static UriRef CreateUri(string baseUri, string rdfResourceName, Guid id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUri, nameof(baseUri));
        ArgumentException.ThrowIfNullOrWhiteSpace(rdfResourceName, nameof(rdfResourceName));

        var ns = baseUri.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{rdfResourceName.ToLowerInvariant()}/{id}");
    }

    public static UriRef CreateUri(UriRef baseUri, string rdfResourceName)
    {
        ArgumentNullException.ThrowIfNull(baseUri, nameof(baseUri));
        ArgumentException.ThrowIfNullOrWhiteSpace(rdfResourceName, nameof(rdfResourceName));

        var ns = baseUri.AbsoluteUri.TrimEnd("#").TrimEnd("/");

        return new UriRef($"{ns}/{rdfResourceName.ToLowerInvariant()}");
    }
}
