using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Mds.VocabularyConfigClass)]
internal sealed partial class VocabularyConfig : MainResource, IRdfDataResource
{
    public static string DataPathSegment => "vocabularyconfig";

    public VocabularyConfig(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.Concept)]
    public partial UriRef Concept { get; set; }

    [RdfProperty(RdfOntology.Mds.VocabularyIdentifier)]
    public required partial string VocabularyIdentifier { get; set; }
}
