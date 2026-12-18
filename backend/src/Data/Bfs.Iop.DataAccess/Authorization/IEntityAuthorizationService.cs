using Bfs.Iop.Infrastructure.Security;

namespace Bfs.Iop.DataAccess.Authorization;

internal interface IEntityAuthorizationService
{
    void EnsureUserHasRoleToCreateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity);

    void EnsureUserCanCreateEntity(
        string resourceOwnerIdentifier,
        IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity);

    void EnsureUserHasRoleToUpdateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity);

    void EnsureUserCanUpdateEntity(
        IAuthorizableResource entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity);

    void EnsureUserHasRoleToDeleteEntities(IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity);

    void EnsureUserCanDeleteEntity(
        IAuthorizableResource entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity);
}
