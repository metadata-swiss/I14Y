using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Rdf;

internal static class RdfOntology
{
    public static NamespaceMap NamespaceMapper => new()
    {
        { Adms.Prefix, new Uri(Adms.Namespace) },
        { Dcat.Prefix, new Uri(Dcat.Namespace) },
        { Dct.Prefix, new Uri(Dct.Namespace) },
        { Foaf.Prefix, new Uri(Foaf.Namespace) },
        { Mds.Prefix, new Uri(Mds.Namespace) },
        { MdsData.Prefix, new Uri(MdsData.Namespace) },
        { Org.Prefix, new Uri(Org.Namespace) },
        { Schema.Prefix, new Uri(Schema.Namespace) },
        { Skos.Prefix, new Uri(Skos.Namespace) },
        { VCard.Prefix, new Uri(VCard.Namespace) }
    };

    public static class Adms
    {
        public const string Prefix = "adms";
        public const string Namespace = "http://www.w3.org/ns/adms#";

        public static class Classes
        {
            public const string Identifier = $"{Namespace}Identifier";
        }

        public static class Properties
        {
            public const string Identifier = $"{Namespace}identifier";
            public const string SchemeAgency = $"{Namespace}schemeAgency";
        }
    }

    public static class Dcat
    {
        public const string Prefix = "dcat";
        public const string Namespace = "http://www.w3.org/ns/dcat#";

        public static class Properties
        {
            public const string ContactPoint = $"{Namespace}contactPoint";
        }
    }

    public static class Dct
    {
        public const string Prefix = "dct";
        public const string Namespace = "http://purl.org/dc/terms/";

        public static class Properties
        {
            public const string Created = $"{Namespace}created";
            public const string Description = $"{Namespace}description";
            public const string Identifier = $"{Namespace}identifier";
            public const string Modified = $"{Namespace}modified";
            public const string Spatial = $"{Namespace}spatial";
        }
    }

    public static class Foaf
    {
        public const string Prefix = "foaf";
        public const string Namespace = "http://xmlns.com/foaf/0.1/";

        public static class Properties
        {
            public const string HomePage = $"{Namespace}homepage";
            public const string Name = $"{Namespace}name";
        }
    }

    public static class Mds
    {
        public const string Prefix = "mds";
        public const string Namespace = "https://schema.ld.admin.ch/mds/";

        public static class Classes
        {
            public const string CodeListEntry = $"{Namespace}CodeListEntry";
            public const string Concept = $"{Namespace}Concept";
            public const string Organization = $"{Namespace}Organization";
            public const string VocabularyConfig = $"{Namespace}VocabularyConfig";
        }

        public static class Properties
        {
            public const string Code = $"{Namespace}code";
            public const string CodeListEntries = $"{Namespace}codeListEntries";
            public const string Concept = $"{Namespace}concept";
            public const string CreationType = $"{Namespace}creationType";
            public const string Name = $"{Namespace}name";
            public const string SpatialCH = $"{Namespace}spatialCH";
            public const string VocabularyIdentifier = $"{Namespace}vocabularyIdentifier";
        }
    }

    public static class MdsData
    {
        public const string Prefix = "mdsdata";
        public const string Namespace = "https://register.ld.admin.ch/mds/";
    }

    public static class Org
    {
        public const string Prefix = "org";
        public const string Namespace = "http://www.w3.org/ns/org#";

        public static class Properties
        {
            public const string Classification = $"{Namespace}classification";
            public const string HasSubOrganization = $"{Namespace}hasSubOrganization";
            public const string SubOrganizationOf = $"{Namespace}subOrganizationOf";
        }
    }

    public static class Schema
    {
        public const string Prefix = "schema";
        public const string Namespace = "http://schema.org/";

        public static class Properties
        {
            public const string Image = $"{Namespace}image";
        }
    }

    public static class Skos
    {
        public const string Prefix = "skos";
        public const string Namespace = "http://www.w3.org/2004/02/skos/core#";

        public static class Properties
        {
            public const string Notation = $"{Namespace}notation";
            public const string PrefLabel = $"{Namespace}prefLabel";
        }
    }

    public static class VCard
    {
        public const string Prefix = "vcard";
        public const string Namespace = "http://www.w3.org/2006/vcard/ns#";

        public static class Classes
        {
            public const string Address = $"{Namespace}Address";
            public const string VCard = $"{Namespace}VCard";
        }

        public static class Properties
        {
            public const string CountryName = $"{Namespace}country-name";
            public const string Fn = $"{Namespace}fn";
            public const string HasAddress = $"{Namespace}hasAddress";
            public const string HasEmail = $"{Namespace}hasEmail";
            public const string HasTelephone = $"{Namespace}hasTelephone";
            public const string Locality = $"{Namespace}locality";
            public const string Note = $"{Namespace}note";
            public const string PostalCode = $"{Namespace}postal-code";
            public const string Region = $"{Namespace}region";
            public const string StreetAddress = $"{Namespace}street-address";
        }
    }
}
