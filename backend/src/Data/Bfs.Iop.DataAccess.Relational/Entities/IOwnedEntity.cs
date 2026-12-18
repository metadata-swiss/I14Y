using Bfs.Iop.DataAccess.Authorization;

namespace Bfs.Iop.DataAccess.Relational.Entities;

/// <summary>
/// Entity that is owned by a Publisher (Agent).
/// </summary>
internal interface IOwnedEntity : IOwnedResource
{
    Agent Tenant { get; }

    Guid TenantId { get; }

    string IOwnedResource.OwnerIdentifier => Tenant.Identifier;
}
