namespace Bfs.Iop.DataAccess.Relational2TripleStore;

public sealed record ImportResult
{
    public int SuccessCount { get; init; }

    public int FailureCount { get; init; }

    public Dictionary<string, string> FailedItems { get; init; } = [];
}
