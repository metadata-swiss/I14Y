using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

[RdfClass(RdfOntology.Mds.Classes.Organization)]
internal partial class Agent : MainResource, IRdfDataResource
{
    public static string DataPathSegment => "organization";

    public Agent(UriRef uri) : base(uri)
    { }

    [RdfProperty(RdfOntology.Adms.Properties.Identifier)]
    public partial List<AdmsIdentifier> AdmsIdentifiers { get; set; }

    [RdfProperty(RdfOntology.Org.Properties.Classification)]
    public partial UriRef? Classification { get; set; }

    [RdfProperty(RdfOntology.Dcat.Properties.ContactPoint)]
    public partial VCard ContactPoint { get; set; }

    [RdfProperty(RdfOntology.Dct.Properties.Description)]
    public partial LocalizedString Description { get; }

    // Todo: Check if this property is needed in the database model. It will only be necessary for the export file. 
    ////[RdfProperty(RdfOntology.Org.Properties.HasSubOrganization)]
    ////public partial List<UriRef> HasSubOrganizations { get; set; }

    [RdfProperty(RdfOntology.Foaf.Properties.HomePage)]
    public partial UriRef? HomePage { get; set; }

    [RdfProperty(RdfOntology.Dct.Properties.Identifier)]
    public partial string Identifier { get; set; }

    [RdfProperty(RdfOntology.Schema.Properties.Image)]
    public partial List<UriRef> Images { get; set; }

    [RdfProperty(RdfOntology.Foaf.Properties.Name)]
    public partial LocalizedString Name { get; }

    [RdfProperty($"{RdfOntology.Skos.Properties.PrefLabel}")]
    public partial LocalizedString PrefLabel { get; }

    [RdfProperty($"{RdfOntology.Dct.Properties.Spatial}")]
    public partial List<string> Spatial { get; set; }

    [RdfProperty($"{RdfOntology.Mds.Properties.SpatialCH}")]
    public partial List<UriRef> SpatialCH { get; set; }

    [RdfProperty($"{RdfOntology.Org.Properties.SubOrganizationOf}")]
    public partial UriRef? SubOrganizationOf { get; set; }
}
