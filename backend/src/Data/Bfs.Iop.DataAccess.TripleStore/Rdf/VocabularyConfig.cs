using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Mds.Classes.VocabularyConfig)]
internal sealed partial class VocabularyConfig : MainResource, IRdfDataResource
{
    public static string DataPathSegment => "vocabularyconfig";

    public VocabularyConfig(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.Properties.Concept)]
    public partial UriRef Concept { get; set; }

    [RdfProperty(RdfOntology.Mds.Properties.VocabularyIdentifier)]
    public required partial string VocabularyIdentifier { get; set; }
}
