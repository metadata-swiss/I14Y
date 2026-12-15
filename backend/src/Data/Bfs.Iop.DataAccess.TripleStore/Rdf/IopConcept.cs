using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class IopConcept : MainResource
{
    public const string RdfNamespace = RdfOntology.Mds.Namespace;
    public const string RdfResourceName = "Concept";

    public IopConcept(UriRef uri) : base(uri)
    { }
}
