using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfNamespace}{RdfResourceName}")]
internal partial class VCardAddress : Resource
{
    public const string RdfNamespace = RdfOntology.VCard.Namespace;
    public const string RdfResourceName = "Address";

    public VCardAddress(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.VCard.StreetAddress)]
    public partial string? StreetAddress { get; set; }

    [RdfProperty(RdfOntology.VCard.PostalCode)]
    public partial string? PostalCode { get; set; }

    [RdfProperty(RdfOntology.VCard.Locality)]
    public partial string? Locality { get; set; }

    [RdfProperty(RdfOntology.VCard.Region)]
    public partial string? Region { get; set; }

    [RdfProperty(RdfOntology.VCard.CountryName)]
    public partial string? CountryName { get; set; }
}
