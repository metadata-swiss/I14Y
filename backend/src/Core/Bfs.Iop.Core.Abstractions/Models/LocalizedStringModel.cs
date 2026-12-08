namespace Bfs.Iop.Core.Abstractions.Models;

/// <summary>
///     A text in one language. A keyword count uses it because keywords have no identity across
///     languages, so each one is counted in the language it was entered in.
/// </summary>
public sealed record LocalizedStringModel
{
    /// <summary>The language of the text, "de", "fr", "it", "en" or "rm".</summary>
    public required string Language { get; init; }

    /// <summary>The text as it was entered.</summary>
    public required string Text { get; init; }
}
