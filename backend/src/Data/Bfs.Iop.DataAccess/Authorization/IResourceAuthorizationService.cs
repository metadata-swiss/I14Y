using Bfs.Iop.Infrastructure.Security;

namespace Bfs.Iop.DataAccess.Authorization;

internal interface IResourceAuthorizationService
{
    void EnsureUserHasRoleToCreateResources(IEnumerable<BusinessRole> allowedBusinessRolesToCreateResource);

    void EnsureUserCanCreateResource(
        string resourceOwnerIdentifier,
        IEnumerable<BusinessRole> allowedBusinessRolesToCreateResource);

    void EnsureUserHasRoleToUpdateResources(IEnumerable<BusinessRole> allowedBusinessRolesToUpdateResource);

    void EnsureUserCanUpdateResource(
        IAuthorizableResource resource,
        IEnumerable<BusinessRole> allowedBusinessRolesToUpdateResource);

    void EnsureUserHasRoleToDeleteResources(IEnumerable<BusinessRole> allowedBusinessRolesToDeleteResource);

    void EnsureUserCanDeleteResource(
        IAuthorizableResource resource,
        IEnumerable<BusinessRole> allowedBusinessRolesToDeleteResource);
}
