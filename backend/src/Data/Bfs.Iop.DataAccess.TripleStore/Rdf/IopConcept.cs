using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Mds.Classes.Concept)]
internal partial class IopConcept : MainResource, IRdfDataResource
{
    public static string DataPathSegment => "concept";

    public IopConcept(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.Properties.CodeListEntries)]
    public partial List<CodeListEntry> CodeListEntries { get; set; }

    [RdfProperty(RdfOntology.Dct.Properties.Identifier)]
    public partial List<string> Identifiers { get; set; }
}
