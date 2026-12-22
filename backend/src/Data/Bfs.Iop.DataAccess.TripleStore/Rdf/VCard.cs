using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.VCard.VCardClass)]
internal partial class VCard : Resource
{
    public const string UriSegment = "vcard";

    public VCard(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.VCard.Fn)]
    public partial LocalizedString Fn { get; }

    [RdfProperty(RdfOntology.VCard.HasAddress)]
    public partial VCardAddress? HasAddress { get; set; }

    [RdfProperty(RdfOntology.VCard.HasEmail)]
    public partial string HasEmail { get; set; }

    [RdfProperty(RdfOntology.VCard.HasTelephone)]
    public partial string? HasTelephone { get; set; }

    [RdfProperty(RdfOntology.VCard.Note)]
    public partial LocalizedString Note { get; }
}
