using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.VCard.Classes.VCard)]
internal partial class VCard : Resource
{
    public const string UriSegment = "vcard";

    public VCard(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.VCard.Properties.Fn)]
    public partial LocalizedString Fn { get; }

    [RdfProperty(RdfOntology.VCard.Properties.HasAddress)]
    public partial VCardAddress? HasAddress { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.HasEmail)]
    public partial string HasEmail { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.HasTelephone)]
    public partial string? HasTelephone { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.Note)]
    public partial LocalizedString Note { get; }
}
