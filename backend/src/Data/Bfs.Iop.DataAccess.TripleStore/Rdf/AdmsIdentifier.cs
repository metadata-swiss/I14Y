using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Adms.IdentifierClass)]
internal partial class AdmsIdentifier : Resource
{
    public const string UriSegment = "identifier";

    public AdmsIdentifier(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Skos.Notation)]
    public partial string Notation { get; set; }

    [RdfProperty(RdfOntology.Adms.SchemeAgency)]
    public partial string? SchemaAgency { get; set; }
}
