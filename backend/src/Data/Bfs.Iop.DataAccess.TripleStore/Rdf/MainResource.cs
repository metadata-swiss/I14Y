using Bfs.Iop.DataAccess.Authorization;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

internal abstract partial class MainResource : Resource, IAuthorizableResource
{
    protected MainResource(UriRef uri) : base(uri)
    { }

    public Guid Id => Guid.TryParse(Uri.Segments.Last().TrimEnd('/'), out var id)
        ? id
        : throw new InvalidOperationException($"The URI '{Uri}' does not end with a valid resource id.");

    [RdfProperty(RdfOntology.Dct.Properties.Created)]
    public partial DateTime CreatedAt { get; set; }

    [RdfProperty(RdfOntology.Dct.Properties.Modified)]
    public partial DateTime? ModifiedAt { get; set; }

    [RdfProperty(RdfOntology.Mds.Properties.CreationType)]
    public partial UriRef? CreationType { get; set; }
}
