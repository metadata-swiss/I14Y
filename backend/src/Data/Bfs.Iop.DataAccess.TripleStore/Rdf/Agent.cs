using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass($"{RdfOntology.Mds.Namespace}{RdfResourceName}")]
internal partial class Agent : MainResource
{
    public const string RdfNamespace = RdfOntology.MdsData.Namespace;
    public const string RdfResourceName = "Organization";

    public Agent(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Adms.Identifier)]
    public partial List<AdmsIdentifier> AdmsIdentifiers { get; set; }

    [RdfProperty(RdfOntology.Org.Classification)]
    public partial UriRef? Classification { get; set; }

    [RdfProperty(RdfOntology.Dcat.ContactPoint)]
    public partial VCard ContactPoint { get; set; }

    [RdfProperty(RdfOntology.Dct.Description)]
    public partial LocalizedString Description { get; }

    // Todo: Check if this property is needed in the database model. It will only be necessary for the export file. 
    ////[RdfProperty(RdfOntology.Org.HasSubOrganization)]
    ////public partial List<UriRef> HasSubOrganizations { get; set; }

    [RdfProperty(RdfOntology.Foaf.HomePage)]
    public partial UriRef? HomePage { get; set; }

    [RdfProperty(RdfOntology.Dct.Identifier)]
    public partial string Identifier { get; set; }

    [RdfProperty(RdfOntology.Schema.Image)]
    public partial List<UriRef> Images { get; set; }

    [RdfProperty(RdfOntology.Foaf.Name)]
    public partial LocalizedString Name { get; }

    [RdfProperty($"{RdfOntology.Skos.PrefLabel}")]
    public partial LocalizedString PrefLabel { get; }

    [RdfProperty($"{RdfOntology.Dct.Spatial}")]
    public partial List<string> Spatial { get; set; }

    [RdfProperty($"{RdfOntology.Mds.SpatialCH}")]
    public partial List<UriRef> SpatialCH { get; set; }

    [RdfProperty($"{RdfOntology.Org.SubOrganizationOf}")]
    public partial UriRef? SubOrganizationOf { get; set; }
}
