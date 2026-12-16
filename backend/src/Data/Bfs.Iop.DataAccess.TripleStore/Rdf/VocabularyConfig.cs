using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal sealed partial class VocabularyConfig : MainResource
{
    public const string RdfNamespace = RdfOntology.Mds.Namespace;
    public const string RdfResourceName = "VocabularyConfig";

    public VocabularyConfig(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.ConceptId)]
    public partial Guid ConceptId { get; set; }

    [RdfProperty(RdfOntology.Mds.VocabularyIdentifier)]
    public required partial string VocabularyIdentifier { get; set; }
}
