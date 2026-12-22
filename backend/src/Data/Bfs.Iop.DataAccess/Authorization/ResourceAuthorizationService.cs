using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;

namespace Bfs.Iop.DataAccess.Authorization;

internal class ResourceAuthorizationService : IResourceAuthorizationService
{
    protected readonly IUserContextService _userContextService;

    public ResourceAuthorizationService(IUserContextService userContextService) =>
        _userContextService = userContextService ?? throw new ArgumentNullException(nameof(userContextService));

    public void EnsureUserHasRoleToCreateResources(IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToCreateEntity, nameof(allowedBusinessRolesToCreateEntity));

        EnsureUserHasRole(allowedBusinessRolesToCreateEntity);
    }

    public virtual void EnsureUserCanCreateResource(
        string resourceOwnerIdentifier,
        IEnumerable<BusinessRole> allowedBusinessRolesToCreateResource)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceOwnerIdentifier, nameof(resourceOwnerIdentifier));

        EnsureUserHasRoleToCreateResources(allowedBusinessRolesToCreateResource);

        EnsureUserBelongsToOwner(resourceOwnerIdentifier);
    }

    public void EnsureUserHasRoleToUpdateResources(IEnumerable<BusinessRole> allowedBusinessRolesToUpdateResource)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToUpdateResource, nameof(allowedBusinessRolesToUpdateResource));

        EnsureUserHasRole(allowedBusinessRolesToUpdateResource);
    }

    public virtual void EnsureUserCanUpdateResource(
        IAuthorizableResource resource,
        IEnumerable<BusinessRole> allowedBusinessRolesToUpdateResource)
    {
        ArgumentNullException.ThrowIfNull(resource, nameof(resource));

        EnsureUserHasRoleToUpdateResources(allowedBusinessRolesToUpdateResource);

        if (resource is IOwnedResource ownedResource)
        {
            EnsureUserBelongsToOwner(ownedResource.OwnerIdentifier);
        }
    }

    public void EnsureUserHasRoleToDeleteResources(IEnumerable<BusinessRole> allowedBusinessRolesToDeleteResource)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToDeleteResource, nameof(allowedBusinessRolesToDeleteResource));

        EnsureUserHasRole(allowedBusinessRolesToDeleteResource);
    }

    public virtual void EnsureUserCanDeleteResource(
        IAuthorizableResource resource,
        IEnumerable<BusinessRole> allowedBusinessRolesToDeleteResource)
    {
        ArgumentNullException.ThrowIfNull(resource, nameof(resource));

        EnsureUserHasRoleToDeleteResources(allowedBusinessRolesToDeleteResource);

        if (resource is IOwnedResource ownedResource)
        {
            EnsureUserBelongsToOwner(ownedResource.OwnerIdentifier);
        }
    }

    protected void EnsureUserBelongsToOwner(string ownerIdentifier)
    {
        const string unauthorizedExceptionMessage = "Must have a valid token.";
        var forbiddenExceptionMessage = $"User does not belong to organisation '{ownerIdentifier}'";

        var userBelongsToPublisher = _userContextService.UserBelongsToAgency(ownerIdentifier);

        if (!userBelongsToPublisher)
        {
            var userHasValidToken = _userContextService.IsUserTokenValid();

            throw userHasValidToken
                ? new ForbiddenException(forbiddenExceptionMessage)
                : new UnauthorizedException(unauthorizedExceptionMessage);
        }
    }

    protected void EnsureUserHasRole(IEnumerable<BusinessRole> allowedRoles)
    {
        const string forbiddenExceptionMessage = "Business role does not allow the operation.";
        const string unauthorizedExceptionMessage = "Must have a valid token.";

        var userBusinessRole = _userContextService.GetUserBusinessRole();

        var userHasBusinessRole = allowedRoles.Contains(userBusinessRole);

        if (!userHasBusinessRole)
        {
            var userHasValidToken = _userContextService.IsUserTokenValid();

            throw userHasValidToken
                ? new ForbiddenException(forbiddenExceptionMessage)
                : new UnauthorizedException(unauthorizedExceptionMessage);
        }
    }
}
