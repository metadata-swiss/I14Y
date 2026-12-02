namespace Bfs.Iop.DataAccess.Abstractions;

public sealed record IdTitleModel : IdModel
{
    public MultiLanguageModel? Title { get; init; }
}

