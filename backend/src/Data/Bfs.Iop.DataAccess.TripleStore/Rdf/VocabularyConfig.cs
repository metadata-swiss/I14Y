using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfOntology.Mds.Namespace}{RdfResourceName}")]
internal sealed partial class VocabularyConfig : MainResource
{
    public const string RdfNamespace = RdfOntology.MdsData.Namespace;
    public const string RdfResourceName = "VocabularyConfig";

    public VocabularyConfig(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.Concept)]
    public partial UriRef Concept { get; set; }

    [RdfProperty(RdfOntology.Mds.VocabularyIdentifier)]
    public required partial string VocabularyIdentifier { get; set; }
}
