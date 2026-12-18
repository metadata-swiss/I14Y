using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Authorization;

namespace Bfs.Iop.DataAccess.Relational.Entities;

public abstract class EntityBase : IAuthorizableResource
{
    public DateTimeOffset CreatedAt { get; set; }

    public CreationType? CreationType { get; set; }

    public Guid Id { get; set; }

    public DateTimeOffset? ModifiedAt { get; set; }
}
