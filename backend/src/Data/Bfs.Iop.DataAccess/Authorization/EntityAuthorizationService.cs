using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;

namespace Bfs.Iop.DataAccess.Authorization;

internal class EntityAuthorizationService : IEntityAuthorizationService
{
    protected readonly IUserContextService _userContextService;

    public EntityAuthorizationService(IUserContextService userContextService) =>
        _userContextService = userContextService ?? throw new ArgumentNullException(nameof(userContextService));

    public void EnsureUserHasRoleToCreateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToCreateEntity, nameof(allowedBusinessRolesToCreateEntity));

        EnsureUserHasRole(allowedBusinessRolesToCreateEntity);
    }

    public virtual void EnsureUserCanCreateEntity(
        string resourceOwnerIdentifier,
        IEnumerable<BusinessRole> allowedBusinessRolesToCreateEntity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceOwnerIdentifier, nameof(resourceOwnerIdentifier));

        EnsureUserHasRoleToCreateEntities(allowedBusinessRolesToCreateEntity);

        EnsureUserBelongsToPublisher(resourceOwnerIdentifier);
    }

    public void EnsureUserHasRoleToUpdateEntities(IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToUpdateEntity, nameof(allowedBusinessRolesToUpdateEntity));

        EnsureUserHasRole(allowedBusinessRolesToUpdateEntity);
    }

    public virtual void EnsureUserCanUpdateEntity(
        IAuthorizableResource entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        EnsureUserHasRoleToUpdateEntities(allowedBusinessRolesToUpdateEntity);

        if (entity is IOwnedResource ownedResource)
        {
            EnsureUserBelongsToPublisher(ownedResource.OwnerIdentifier);
        }
    }

    public void EnsureUserHasRoleToDeleteEntities(IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity)
    {
        ArgumentNullException.ThrowIfNull(allowedBusinessRolesToDeleteEntity, nameof(allowedBusinessRolesToDeleteEntity));

        EnsureUserHasRole(allowedBusinessRolesToDeleteEntity);
    }

    public virtual void EnsureUserCanDeleteEntity(
        IAuthorizableResource entity,
        IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        EnsureUserHasRoleToDeleteEntities(allowedBusinessRolesToDeleteEntity);

        if (entity is IOwnedResource ownedResource)
        {
            EnsureUserBelongsToPublisher(ownedResource.OwnerIdentifier);
        }
    }

    protected void EnsureUserBelongsToPublisher(string publisherIdentifier)
    {
        const string unauthorizedExceptionMessage = "Must have a valid token.";
        var forbiddenExceptionMessage = $"User does not belong to organisation '{publisherIdentifier}'";

        var userBelongsToPublisher = _userContextService.UserBelongsToAgency(publisherIdentifier);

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
