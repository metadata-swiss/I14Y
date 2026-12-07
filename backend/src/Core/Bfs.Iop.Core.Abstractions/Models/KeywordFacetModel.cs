namespace Bfs.Iop.Core.Abstractions.Models;

/// <summary>
///     A keyword as counted by the search: keywords have no identity across languages, so each one is
///     counted in the language it was entered in.
/// </summary>
public sealed record KeywordFacetModel
{
    /// <summary>The language of the keyword, "de", "fr", "it", "en" or "rm".</summary>
    public required string Language { get; init; }

    /// <summary>The keyword as it was entered.</summary>
    public required string Text { get; init; }
}
