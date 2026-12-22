using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Mds.ConceptClass)]
internal partial class IopConcept : MainResource, IRdfDataResource
{
    public static string DataPathSegment => "concept";

    public IopConcept(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.CodeListEntries)]
    public partial List<CodeListEntry> CodeListEntries { get; set; }

    [RdfProperty(RdfOntology.Dct.Identifier)]
    public partial List<string> Identifiers { get; set; }
}
