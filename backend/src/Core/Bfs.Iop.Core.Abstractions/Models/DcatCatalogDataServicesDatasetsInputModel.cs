using Bfs.Iop.DataAccess.Abstractions;

namespace Bfs.Iop.Core.Abstractions.Models;

public sealed record DcatCatalogDataServicesDatasetsInputModel
{
    public IReadOnlyCollection<IdModel> DataServices { get; init; } = [];

    public IReadOnlyCollection<IdModel> Datasets { get; init; } = [];
}
