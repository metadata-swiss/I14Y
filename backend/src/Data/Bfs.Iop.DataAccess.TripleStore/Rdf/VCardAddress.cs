using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.VCard.Classes.Address)]
internal partial class VCardAddress : Resource
{
    public const string UriSegment = "address";

    public VCardAddress(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.VCard.Properties.StreetAddress)]
    public partial string? StreetAddress { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.PostalCode)]
    public partial string? PostalCode { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.Locality)]
    public partial string? Locality { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.Region)]
    public partial string? Region { get; set; }

    [RdfProperty(RdfOntology.VCard.Properties.CountryName)]
    public partial string? CountryName { get; set; }
}
