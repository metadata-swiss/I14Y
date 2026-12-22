using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Helpers;

internal static class UriHelper
{
    public static UriRef CreateUriForResource<TResource>(Guid id) where TResource : MainResource
    {
        var (baseUri, rdfResourceName) = GetResourceInfo<TResource>();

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

    public static UriRef CreateUriForCodeListEntry(Guid conceptId, string codeListEntryCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codeListEntryCode, nameof(codeListEntryCode));

        var conceptUri = CreateUriForResource<IopConcept>(conceptId);
        return new UriRef($"{conceptUri.AbsoluteUri}/{Uri.EscapeDataString(codeListEntryCode)}");
    }

    private static (string baseUri, string rdfResourceName) GetResourceInfo<TResource>() where TResource : MainResource
    {
        return typeof(TResource) switch
        {
            var type when type == typeof(Agent) => (Agent.RdfNamespace, Agent.RdfResourceName),
            var type when type == typeof(IopConcept) => (IopConcept.RdfNamespace, IopConcept.RdfResourceName),
            var type when type == typeof(VocabularyConfig) => (VocabularyConfig.RdfNamespace, VocabularyConfig.RdfResourceName),
            _ => throw new NotSupportedException($"Creating resources of type {typeof(TResource).Name} is not supported.")
        };
    }
}
