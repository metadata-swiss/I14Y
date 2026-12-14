using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class VCard : Resource
{
    public const string RdfNamespace = RdfOntology.Mds.Namespace;
    public const string RdfResourceName = "vcard";

    public VCard(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Vcard.Fn)]
    public partial LocalizedString Fn { get; }

    [RdfProperty(RdfOntology.Vcard.HasAddress)]
    public partial VCardAddress? HasAddress { get; set; }

    [RdfProperty(RdfOntology.Vcard.HasEmail)]
    public partial string HasEmail { get; set; }

    [RdfProperty(RdfOntology.Vcard.HasTelephone)]
    public partial string? HasTelephone { get; set; }

    [RdfProperty(RdfOntology.Vcard.Note)]
    public partial LocalizedString Note { get; }
}
