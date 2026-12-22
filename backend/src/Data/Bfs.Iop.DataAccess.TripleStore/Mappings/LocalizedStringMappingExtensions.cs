using Bfs.Iop.DataAccess.Abstractions;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Mappings;

internal static class LocalizedStringMappingExtensions
{
    public static void MapFromMultiLanguageModel(
        this LocalizedString localizedString, 
        MultiLanguageModel? multiLanguage)
    {
        ArgumentNullException.ThrowIfNull(localizedString, nameof(localizedString));

        localizedString.Clear();

        if (multiLanguage is null || multiLanguage.IsContentNullOrWhiteSpace())
        {
            return;
        }
        
        AddIfNotEmpty(localizedString, multiLanguage.De, MultiLanguageModel.GermanKey);
        AddIfNotEmpty(localizedString, multiLanguage.En, MultiLanguageModel.EnglishKey);
        AddIfNotEmpty(localizedString, multiLanguage.Fr, MultiLanguageModel.FrenchKey);
        AddIfNotEmpty(localizedString, multiLanguage.It, MultiLanguageModel.ItalianKey);
        AddIfNotEmpty(localizedString, multiLanguage.Rm, MultiLanguageModel.RomanshKey);
    }

    private static void AddIfNotEmpty(LocalizedString target, string? value, string language)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            target.Set(language, value);
        }
    }
}
