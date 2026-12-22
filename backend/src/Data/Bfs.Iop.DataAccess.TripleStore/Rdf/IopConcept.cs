using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfOntology.Mds.Namespace}{RdfResourceName}")]
internal partial class IopConcept : MainResource
{
    public const string RdfNamespace = RdfOntology.MdsData.Namespace;
    public const string RdfResourceName = "Concept";

    public IopConcept(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.CodeListEntries)]
    public partial List<CodeListEntry> CodeListEntries { get; set; }

    [RdfProperty(RdfOntology.Dct.Identifier)]
    public partial List<string> Identifiers { get; set; }
}
