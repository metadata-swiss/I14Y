using Bfs.Iop.DataAccess.Authorization;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

internal abstract partial class MainResource : Resource, IAuthorizableResource
{
    protected MainResource(UriRef uri) : base(uri)
    { }

    public Guid Id => Guid.Parse(Uri.Segments.Last());

    [RdfProperty(RdfOntology.Dct.Created)]
    public partial DateTime CreatedAt { get; set; }

    [RdfProperty(RdfOntology.Dct.Modified)]
    public partial DateTime? ModifiedAt { get; set; }

    [RdfProperty(RdfOntology.Mds.CreationType)]
    public partial UriRef? CreationType { get; set; }
}
