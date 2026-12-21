using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;

namespace Bfs.Iop.DataAccess.Authorization;

internal abstract class AuthorizedResourceServiceBase<T> : IAuthorizedResourceService where T : class, IAuthorizableResource
{
    protected readonly IResourceAuthorizationService _resourceAuthorizationService;
    protected readonly IUserContextService _userContextService;

    protected virtual IEnumerable<BusinessRole> AllowedBusinessRolesToCreateUpdateDeleteResource =>
        [
        BusinessRole.Submitter,
        BusinessRole.LocalDataSteward,
        BusinessRole.InteroperabilityService,
        BusinessRole.SwissDataSteward
        ];

    protected AuthorizedResourceServiceBase(
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService)
    {
        _resourceAuthorizationService = resourceAuthorizationService ?? 
            throw new ArgumentNullException(nameof(resourceAuthorizationService));

        _userContextService = userContextService ??
            throw new ArgumentNullException(nameof(userContextService));
    }

    public virtual async Task<IEnumerable<AllowActionResult>> GetUserAllowActionInfo(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        T? entity;
        AllowActionResult readAllowResult;
        AllowActionResult updateAllowResult;
        AllowActionResult deleteAllowResult;

        try
        {
            entity = await GetEnsuredResourceForAuthorization(id, cancellationToken);
            readAllowResult = new() 
            {
                ActionType = AllowActionType.Read,
                Value = true
            };
        }
        catch (Exception exception) 
        when (exception is IAllowActionInfoException ex)
        {
            readAllowResult = new()
            {
                ActionType = AllowActionType.Read,
                Value = false,
                Message = exception.Message,
                MessageDetailsCode = (int)ex.AllowActionMessageCode
            };

            entity = null;
        }

        if (entity is not null)
        {
            try
            {
                EnsureUserCanUpdateResource(entity);
                updateAllowResult = new() 
                {
                    ActionType = AllowActionType.Edit,
                    Value = true 
                };
            }
            catch (Exception exception)
            when (exception is IAllowActionInfoException ex)
            {
                updateAllowResult = new()
                {
                    ActionType = AllowActionType.Edit,
                    Value = false,
                    Message = exception.Message,
                    MessageDetailsCode = (int)ex.AllowActionMessageCode
                };
            }

            try
            {
                EnsureUserCanDeleteResource(entity);
                deleteAllowResult = new()
                {
                    ActionType = AllowActionType.Delete,
                    Value = true 
                };
            }
            catch (Exception exception) 
            when (exception is IAllowActionInfoException ex)
            {
                deleteAllowResult = new()
                {
                    ActionType = AllowActionType.Delete,
                    Value = false,
                    Message = ex.Message,
                    MessageDetailsCode = (int)ex.AllowActionMessageCode
                };
            }
        }
        else
        {
            updateAllowResult = readAllowResult with { ActionType = AllowActionType.Edit };
            deleteAllowResult = readAllowResult with { ActionType = AllowActionType.Delete };
        }

        return [
            readAllowResult,
            updateAllowResult, 
            deleteAllowResult
            ]
        ;
    }

    public virtual Task<AllowActionResult> GetUserAllowCreateInfo(
        CancellationToken cancellationToken = default)
    {
        AllowActionResult allowCreateResult;

        try
        {
            EnsureUserCanCreateResources();

            allowCreateResult = new()
            {
                ActionType = AllowActionType.Create,
                Value = true 
            };
        }
        catch (Exception exception)
        when (exception is IAllowActionInfoException ex)
        {
            allowCreateResult = new()
            {
                ActionType = AllowActionType.Create,
                Message = ex.Message,
                Value = false,
                MessageDetailsCode = (int)ex.AllowActionMessageCode
            };
        }

        return Task.FromResult(allowCreateResult);
    }

    protected virtual void EnsureUserCanCreateResources() =>
        _resourceAuthorizationService.EnsureUserHasRoleToCreateResources(AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected virtual void EnsureUserCanCreateResource(string resourceOwnerIdentifier) =>
        _resourceAuthorizationService.EnsureUserCanCreateResource(resourceOwnerIdentifier, AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected virtual void EnsureUserCanUpdateResources() =>
        _resourceAuthorizationService.EnsureUserHasRoleToUpdateResources(AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected virtual void EnsureUserCanUpdateResource(T resource) =>
        _resourceAuthorizationService.EnsureUserCanUpdateResource(resource, AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected virtual void EnsureUserCanDeleteResources() =>
        _resourceAuthorizationService.EnsureUserHasRoleToDeleteResources(AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected virtual void EnsureUserCanDeleteResource(T resource) =>
        _resourceAuthorizationService.EnsureUserCanDeleteResource(resource, AllowedBusinessRolesToCreateUpdateDeleteResource);

    protected abstract Task<T> GetEnsuredResourceForAuthorization(
        Guid id,
        CancellationToken cancellationToken = default);
}
