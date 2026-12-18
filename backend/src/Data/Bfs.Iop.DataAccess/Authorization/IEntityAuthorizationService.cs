using Bfs.Iop.Infrastructure.Security;

namespace Bfs.Iop.DataAccess.Authorization;

internal interface IEntityAuthorizationService
{
    void EnsureUserHasRoleToCreateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity);

    void EnsureUserCanCreateEntity(
        string entityPublisherIdentifier,
        IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity);

    void EnsureUserHasRoleToUpdateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity);

    void EnsureUserCanUpdateEntity(
        object entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity);

    void EnsureUserHasRoleToDeleteEntities(IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity);

    void EnsureUserCanDeleteEntity(
        object entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity);
}
