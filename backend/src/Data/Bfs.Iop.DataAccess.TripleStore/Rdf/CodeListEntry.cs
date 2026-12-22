using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfOntology.Mds.Namespace}{RdfResourceName}")]
internal sealed partial class CodeListEntry : Resource
{
    public const string RdfNamespace = RdfOntology.MdsData.Namespace;
    public const string RdfResourceName = "CodeListEntry";

    public CodeListEntry(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Mds.Code)]
    public partial string Code { get; set; }

    [RdfProperty(RdfOntology.Mds.Name)]
    public partial LocalizedString Name { get; set; }

    // ToDo: Remaining fields will be added once the concept data model is defined.
}
