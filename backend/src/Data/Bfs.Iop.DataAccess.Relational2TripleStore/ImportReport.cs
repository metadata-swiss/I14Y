namespace Bfs.Iop.DataAccess.Relational2TripleStore;

public sealed record ImportReport
{
    public ImportStatus Status { get; set; }

    public DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? FinishedAt { get; set; }

    public string? Error { get; set; }

    public List<ImportResult> Sections { get; init; } = [];
}
