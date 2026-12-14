using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class AdmsIdentifier : Resource
{
    public const string RdfNamespace = RdfOntology.Adms.Namespace;
    public const string RdfResourceName = "Identifier";

    public AdmsIdentifier(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Skos.Notation)]
    public partial string Notation { get; set; }

    [RdfProperty(RdfOntology.Adms.SchemeAgency)]
    public partial string? SchemaAgency { get; set; }
}
