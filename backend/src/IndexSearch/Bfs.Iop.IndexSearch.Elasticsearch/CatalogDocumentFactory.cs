using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.IndexSearch.Contracts.Indexing;

namespace Bfs.Iop.IndexSearch.Elasticsearch;

internal static class CatalogDocumentFactory
{
    internal const int TitleSortMaxLength = 512;

    internal const string NameOnlyPublisherKeyPrefix = "name:";

    private const int VersionSegmentWidth = 10;

    /// <summary>
    ///     "2024.1.0" becomes "0000002024.0000000001.0000000000", so comparing the keys as text compares
    ///     each part of the version as a number and 2022.10 sorts above 2022.9. Each part counts by its
    ///     first run of digits ("v2" is 2, "0-beta" is 0), a part without digits counts as 0, and a
    ///     version with no digits at all has no key and sorts last.
    /// </summary>
    internal static string? VersionSortKey(string? version)
    {
        if (string.IsNullOrWhiteSpace(version) || !version.Any(char.IsAsciiDigit))
        {
            return null;
        }

        var segments = version.Trim().Split('.').Select(segment =>
        {
            var digits = new string([.. segment.SkipWhile(x => !char.IsAsciiDigit(x)).TakeWhile(char.IsAsciiDigit)])
                .TrimStart('0');

            return digits.PadLeft(VersionSegmentWidth, '0');
        });

        return string.Join('.', segments);
    }

    public static IndexRequest Build(CatalogIndexDocument entry, CatalogScoring scoring)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(scoring);

        var doc = new Dictionary<string, object?>
        {
            [EsCatalogFields.Id] = entry.Id.ToString(),
            [EsCatalogFields.Type] = entry.Type.ToString(),
            [EsCatalogFields.PublicationLevel] = entry.PublicationLevel.ToString(),
            [EsCatalogFields.RegistrationStatus] = entry.RegistrationStatus.ToString(),
            [EsCatalogFields.RegistrationStatusWeight] = scoring.WeightOf(entry.RegistrationStatus),
            [EsCatalogFields.CreationType] = entry.CreationType.ToString(),
            [EsCatalogFields.Tenant] = entry.TenantId.ToString(),
        };

        SetIfPresent(doc, EsCatalogFields.Identifier, entry.Identifiers);
        SetIfPresent(doc, EsCatalogFields.Version, entry.Version);
        SetIfPresent(doc, EsCatalogFields.VersionSort, VersionSortKey(entry.Version));
        SetIfPresent(doc, EsCatalogFields.DataOwner, entry.DataOwner);
        SetIfPresent(doc, EsCatalogFields.AccessRights, entry.AccessRights);

        if (!string.IsNullOrWhiteSpace(entry.TenantIdentifier))
        {
            doc[EsCatalogFields.TenantIdentifier] = entry.TenantIdentifier.ToLowerInvariant();
            doc[EsCatalogFields.TenantIdentifierLabel] = entry.TenantIdentifier;
        }

        if (!string.IsNullOrWhiteSpace(entry.PublisherIdentifier))
        {
            doc[EsCatalogFields.PublisherIdentifier] = entry.PublisherIdentifier.ToLowerInvariant();
            doc[EsCatalogFields.PublisherIdentifierLabel] = entry.PublisherIdentifier;
        }

        SetIfPresent(doc, EsCatalogFields.PublisherName, entry.PublisherName);

        if (PublisherKey(entry.PublisherIdentifier, entry.PublisherName) is { } publisherKey)
        {
            doc[EsCatalogFields.PublisherKey] = publisherKey.ToLowerInvariant();
            doc[EsCatalogFields.PublisherKeyLabel] = publisherKey;
        }

        SetIfPresent(doc, EsCatalogFields.PublicationLevelProposal, entry.PublicationLevelProposal?.ToString());
        SetIfPresent(doc, EsCatalogFields.RegistrationStatusProposal, entry.RegistrationStatusProposal?.ToString());
        SetIfPresent(doc, EsCatalogFields.ConceptType, entry.ConceptType?.ToString());

        SetIfPresent(doc, EsCatalogFields.CreatedAt, entry.CreatedAt);
        SetIfPresent(doc, EsCatalogFields.ModifiedAt, entry.ModifiedAt);
        SetIfPresent(doc, EsCatalogFields.ValidFrom, entry.ValidFrom);
        SetIfPresent(doc, EsCatalogFields.ValidTo, entry.ValidTo);

        SetIfPresent(doc, EsCatalogFields.Themes, entry.Themes);
        SetIfPresent(doc, EsCatalogFields.AttributedAgentIdentifiers, entry.AttributedAgentIdentifiers);
        SetIfPresent(doc, EsCatalogFields.DcatCatalogs, entry.DcatCatalogs.Select(x => x.ToString()).ToArray());
        SetIfPresent(doc, EsCatalogFields.Formats, entry.Formats);
        SetIfPresent(doc, EsCatalogFields.Licenses, entry.Licenses);

        SetIfPresent(doc, EsCatalogFields.BusinessEvents, entry.BusinessEvents);
        SetIfPresent(doc, EsCatalogFields.LifeEvents, entry.LifeEvents);

        if (entry.HasStructure.HasValue)
        {
            doc[EsCatalogFields.HasStructure] = entry.HasStructure.Value;
        }

        // Written only when the type has a reuse notion. Absent and zero mean different things: the
        // sort puts absent last, so a dataset is not ranked against a concept nobody reuses.
        if (entry.ReuseCount.HasValue)
        {
            doc[EsCatalogFields.ReuseCount] = entry.ReuseCount.Value;
        }

        SetIfPresent(doc, EsCatalogFields.Title, entry.Title);
        SetTitleSort(doc, entry.Title);
        SetIfPresent(doc, EsCatalogFields.Name, entry.Name);
        SetIfPresent(doc, EsCatalogFields.Description, entry.Description);
        SetIfPresent(doc, EsCatalogFields.Keyword, entry.Keywords);
        SetIfPresent(doc, EsCatalogFields.KeywordFilter,
            entry.Keywords
                .SelectMany(x => x.ToDictionary())
                .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .Select(x => $"{x.Key}:{x.Value.Trim()}")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray());

        SetPerson(doc, entry.ResponsiblePerson, EsCatalogFields.ResponsiblePersonName, EsCatalogFields.ResponsiblePersonEmail);
        SetPerson(doc, entry.ResponsibleDeputy, EsCatalogFields.ResponsibleDeputyName, EsCatalogFields.ResponsibleDeputyEmail);

        SetContactPoints(doc, entry.ContactPoints);
        SetIfPresent(doc, EsCatalogFields.ChannelEmail,
            [.. entry.ChannelEmails.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.ToLowerInvariant())]);

        return new IndexRequest(entry.Id.ToString(), doc);
    }

    private static string? PublisherKey(string? identifier, MultiLanguageModel? name)
    {
        if (!string.IsNullOrWhiteSpace(identifier))
        {
            return identifier;
        }

        var names = name?.ToDictionary() ?? [];

        var firstName = EsCatalogFields.Languages
            .Select(names.GetValueOrDefault)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
            ?.Trim();

        return firstName is null ? null : NameOnlyPublisherKeyPrefix + firstName;
    }

    private static void SetTitleSort(Dictionary<string, object?> doc, MultiLanguageModel? title)
    {
        var titles = (title?.ToDictionary() ?? []).ToDictionary(x => x.Key, x => TitleSortKey(x.Value));

        if (titles.Count == 0)
        {
            return;
        }

        var fallback = EsCatalogFields.Languages.Select(titles.GetValueOrDefault).First(x => x is not null);

        doc[EsCatalogFields.TitleSort] = EsCatalogFields.Languages.ToDictionary(
            language => language,
            language => (object?)(titles.GetValueOrDefault(language) ?? fallback));
    }

    private static string TitleSortKey(string title)
    {
        var trimmed = title.Trim();

        if (trimmed.Length <= TitleSortMaxLength)
        {
            return trimmed;
        }

        var length = char.IsHighSurrogate(trimmed[TitleSortMaxLength - 1]) ? TitleSortMaxLength - 1 : TitleSortMaxLength;

        return trimmed[..length];
    }

    private static void SetIfPresent(Dictionary<string, object?> doc, string field, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            doc[field] = value;
        }
    }

    private static void SetIfPresent(Dictionary<string, object?> doc, string field, DateTimeOffset? value)
    {
        if (value.HasValue)
        {
            doc[field] = value.Value.UtcDateTime;
        }
    }

    private static void SetIfPresent(Dictionary<string, object?> doc, string field, IReadOnlyList<string> values)
    {
        var present = values.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();

        if (present.Length > 0)
        {
            doc[field] = present;
        }
    }

    private static void SetIfPresent(Dictionary<string, object?> doc, string field, MultiLanguageModel? text)
    {
        if (text is null || text.IsContentNullOrWhiteSpace())
        {
            return;
        }

        doc[field] = text.ToDictionary().ToDictionary(x => x.Key, x => (object?)x.Value);
    }

    private static void SetIfPresent(
        Dictionary<string, object?> doc,
        string field,
        IReadOnlyList<MultiLanguageModel> texts)
    {
        var byLanguage = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var text in texts)
        {
            foreach (var (language, value) in text.ToDictionary())
            {
                if (!byLanguage.TryGetValue(language, out var values))
                {
                    values = [];
                    byLanguage[language] = values;
                }

                values.Add(value);
            }
        }

        if (byLanguage.Count > 0)
        {
            doc[field] = byLanguage.ToDictionary(x => x.Key, x => (object?)x.Value.ToArray());
        }
    }

    private static void SetPerson(
        Dictionary<string, object?> doc,
        IndexPerson? person,
        string nameField,
        string emailField)
    {
        if (person is null)
        {
            return;
        }

        var name = string.Join(' ', new[] { person.GivenName, person.FamilyName }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

        SetIfPresent(doc, nameField, name);
        SetIfPresent(doc, emailField, person.Email?.ToLowerInvariant());
    }

    private static void SetContactPoints(Dictionary<string, object?> doc, IReadOnlyList<IndexContactPoint> contactPoints)
    {
        if (contactPoints.Count == 0)
        {
            return;
        }

        SetIfPresent(doc, EsCatalogFields.ContactPointFn,
            [.. contactPoints.Select(x => x.Fn).OfType<MultiLanguageModel>()]);
        SetIfPresent(doc, EsCatalogFields.ContactPointHasAddress,
            [.. contactPoints.Select(x => x.HasAddress).OfType<MultiLanguageModel>()]);
        SetIfPresent(doc, EsCatalogFields.ContactPointNote,
            [.. contactPoints.Select(x => x.Note).OfType<MultiLanguageModel>()]);

        SetIfPresent(doc, EsCatalogFields.ContactPointHasEmail,
            [.. contactPoints.Select(x => x.HasEmail).OfType<string>().Select(x => x.ToLowerInvariant())]);

        SetIfPresent(doc, EsCatalogFields.ContactPointHasTelephone,
            [.. contactPoints.Select(x => x.HasTelephone).OfType<string>()]);
    }
}
