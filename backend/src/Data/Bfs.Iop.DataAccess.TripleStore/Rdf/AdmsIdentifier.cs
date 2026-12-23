using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Adms.Classes.Identifier)]
internal partial class AdmsIdentifier : Resource
{
    public const string UriSegment = "identifier";

    public AdmsIdentifier(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Skos.Properties.Notation)]
    public partial string Notation { get; set; }

    [RdfProperty(RdfOntology.Adms.Properties.SchemeAgency)]
    public partial string? SchemaAgency { get; set; }
}
