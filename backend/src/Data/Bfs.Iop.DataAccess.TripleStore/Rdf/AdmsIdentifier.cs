using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class AdmsIdentifier : Resource
{
    public const string RdfNamespace = RdfOntology.Adms.Namespace;
    public const string RdfResourceName = "admsIdentifier";

    public AdmsIdentifier(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Skos.Notation)]
    public partial string Notation { get; set; }

    [RdfProperty(RdfOntology.Adms.SchemaAgency)]
    public partial string? SchemaAgency { get; set; }
}
