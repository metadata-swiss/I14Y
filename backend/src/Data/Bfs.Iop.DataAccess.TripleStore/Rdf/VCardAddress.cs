using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class VCardAddress : Resource
{
    public const string RdfNamespace = $"{VCard.RdfNamespace}/{VCard.RdfResourceName}";
    public const string RdfResourceName = "address";

    public VCardAddress(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Vcard.StreetAddress)]
    public partial string? StreetAddress { get; set; }

    [RdfProperty(RdfOntology.Vcard.PostalCode)]
    public partial string? PostalCode { get; set; }

    [RdfProperty(RdfOntology.Vcard.Locality)]
    public partial string? Locality { get; set; }

    [RdfProperty(RdfOntology.Vcard.Region)]
    public partial string? Region { get; set; }

    [RdfProperty(RdfOntology.Vcard.CountryName)]
    public partial string? CountryName { get; set; }
}
