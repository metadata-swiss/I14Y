namespace Bfs.Iop.DataAccess.Relational2TripleStore;

public sealed record ImportResult
{
    public string Section { get; init; } = string.Empty;

    public DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset FinishedAt { get; init; }

    public string? Error { get; init; }

    public int SuccessCount { get; init; }

    public int FailureCount { get; init; }

    public Dictionary<string, string> FailedItems { get; init; } = [];
}
