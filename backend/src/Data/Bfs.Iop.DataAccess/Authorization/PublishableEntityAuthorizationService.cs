using Bfs.Iop.Common.Extensions;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using System.Linq.Expressions;

namespace Bfs.Iop.DataAccess.Authorization;

internal sealed class PublishableEntityAuthorizationService : EntityAuthorizationService, IPublishableEntityAuthorizationService
{
    private readonly IPublicationLevelPolicyService _publicationLevelPolicyService;
    private readonly IRegistrationStatusPolicyService _registrationStatusPolicyService;

    public PublishableEntityAuthorizationService(
        IUserContextService userContextService,
        IPublicationLevelPolicyService publicationLevelPolicyService,
        IRegistrationStatusPolicyService registrationStatusPolicyService) : base(userContextService)
    {
        _publicationLevelPolicyService = publicationLevelPolicyService ??
            throw new ArgumentNullException(nameof(publicationLevelPolicyService));

        _registrationStatusPolicyService = registrationStatusPolicyService ??
            throw new ArgumentNullException(nameof(registrationStatusPolicyService));
    }

    public IQueryable<T> AppendUserReadAuthorizationCondition<T>(
        IQueryable<T> query,
        Expression<Func<T, string>> ownerIdentifierSelector) where T : IPublishableOwnedResource
    {
        ArgumentNullException.ThrowIfNull(query, nameof(query));
        ArgumentNullException.ThrowIfNull(ownerIdentifierSelector, nameof(ownerIdentifierSelector));

        var userBusinessRole = _userContextService.GetUserBusinessRole();
        var userAgencies = _userContextService.GetUserAgencies();

        return userBusinessRole switch
        {
            BusinessRole.SwissDataSteward or
            BusinessRole.InteroperabilityService => query,

            BusinessRole.Unknown => query.Where(CreatePublicCondition(ownerIdentifierSelector)),

            BusinessRole.StewardshipOrganisationViewer or
            BusinessRole.LocalDataSteward or
            BusinessRole.Submitter => query.Where(CreatePublicOrInternalOfUserAgenciesCondition(ownerIdentifierSelector, userAgencies)),

            _ => throw new NotSupportedException($"The business role '{userBusinessRole}' is not supported."),
        };
    }

    public void EnsureUserCanReadPublishableEntity(IPublishableOwnedResource entity)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        var userBusinessRole = _userContextService.GetUserBusinessRole();

        if (entity.PublicationLevel is PublicationLevel.Public ||
            userBusinessRole is BusinessRole.InteroperabilityService or BusinessRole.SwissDataSteward)
        {
            return;
        }

        if (userBusinessRole is BusinessRole.Unknown)
        {
            throw new UnauthorizedException($"No authorization to read the resource.");
        }

        EnsureUserBelongsToPublisher(entity.OwnerIdentifier);
    }

    public override void EnsureUserCanUpdateEntity(IAuthorizableResource entity, IEnumerable<BusinessRole> allowedBusinessRolesToUpdateEntity)
    {
        base.EnsureUserCanUpdateEntity(entity, allowedBusinessRolesToUpdateEntity);

        EnsureAuthorizedUserCanUpdateEntity((IPublishableOwnedResource)entity);
    }

    public override void EnsureUserCanDeleteEntity(IAuthorizableResource entity, IEnumerable<BusinessRole> allowedBusinessRolesToDeleteEntity)
    {
        base.EnsureUserCanDeleteEntity(entity, allowedBusinessRolesToDeleteEntity);

        var publishableEntity = (IPublishableOwnedResource)entity;

        EnsureAuthorizedUserCanUpdateEntity(publishableEntity);

        if (publishableEntity.PublicationLevel is not PublicationLevel.Internal)
        {
            throw new MethodNotAllowedException(
                $"The resource cannot be deleted. " +
                $"The publication level must be '{PublicationLevel.Internal}'.", AllowActionMessageCode.ResourceIsPublic);
        }
    }

    public void EnsureRegistrationStatusProposalCanBeUpdated(IPublishableOwnedResource entity, RegistrationStatus? proposal)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));
        proposal?.EnsureValueIsValid();

        if (entity.RegistrationStatusProposal == proposal)
        {
            throw new MethodNotAllowedException(proposal is null
                ? "The resource has no registration status proposal to revert."
                : $"The resource already has its registration status proposal set to '{proposal}'.");
        }

        if (entity.RegistrationStatus == proposal)
        {
            throw new MethodNotAllowedException(
                $"The resource already has its registration status set to '{proposal}'.");
        }

        var publisherIdentifier = entity.OwnerIdentifier;

        var allowedProposals = _registrationStatusPolicyService.GetUserAllowedProposals(
            entity.RegistrationStatus,
            entity.RegistrationStatusProposal,
            publisherIdentifier,
            out var canUserRevertProposal);

        if (proposal is null && !canUserRevertProposal)
        {
            throw new ForbiddenException(
                "No authorization to revert the registration status proposal of the resource.");
        }

        var isValidProposal = proposal is null || allowedProposals.Contains(proposal.Value);

        if (!isValidProposal)
        {
            throw new ForbiddenException(
                $"No authorization to set registration status proposal of the resource to '{proposal}'.");
        }
    }

    public void EnsureRegistrationStatusCanBeUpdated(IPublishableOwnedResource entity, RegistrationStatus status)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));
        status.EnsureValueIsValid();

        if (entity.RegistrationStatus == status)
        {
            throw new MethodNotAllowedException(
                $"The resource already has its registration status set to '{status}'.");
        }

        var publisherIdentifier = entity.OwnerIdentifier;

        var isValidStatus = _registrationStatusPolicyService
            .GetUserAllowedValidations(entity.RegistrationStatus, entity.PublicationLevel, publisherIdentifier)
            .Contains(status);

        if (!isValidStatus)
        {
            throw new ForbiddenException(
                $"No authorization to set registration status of the resource to '{status}'.");
        }
    }

    public void EnsurePublicationLevelProposalCanBeUpdated(IPublishableOwnedResource entity, PublicationLevel? proposal)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));
        proposal?.EnsureValueIsValid();

        if (entity.PublicationLevelProposal == proposal)
        {
            throw new MethodNotAllowedException(proposal is null
                ? "The resource has no publication level proposal to revert."
                : $"The resource already has its publication level proposal set to '{proposal}'.");
        }

        if (entity.PublicationLevel == proposal)
        {
            throw new MethodNotAllowedException(
                $"The resource already has its publication level set to '{proposal}'.");
        }

        var publisherIdentifier = entity.OwnerIdentifier;

        var allowedProposals = _publicationLevelPolicyService.GetUserAllowedProposals(
            entity.PublicationLevel,
            entity.PublicationLevelProposal,
            publisherIdentifier,
            out var canUserRevertProposal);

        var isValidProposal = proposal is null || allowedProposals.Contains(proposal.Value);

        if (proposal is null && !canUserRevertProposal)
        {
            throw new ForbiddenException(
                "No authorization to revert the publication level proposal of the resource.");
        }

        if (!isValidProposal)
        {
            throw new ForbiddenException(
                $"No authorization to set publication level proposal of the resource to '{proposal}'.");
        }
    }

    public void EnsurePublicationLevelCanBeUpdated(IPublishableOwnedResource entity, PublicationLevel level)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));
        level.EnsureValueIsValid();

        if (entity.PublicationLevel == level)
        {
            throw new MethodNotAllowedException(
                $"The resource already has its publication level set to '{level}'.");
        }

        var publisherIdentifier = entity.OwnerIdentifier;

        var isValidLevel = _publicationLevelPolicyService
            .GetUserAllowedValidations(entity.PublicationLevel, publisherIdentifier)
            .Contains(level);

        if (!isValidLevel)
        {
            throw new ForbiddenException(
                $"No authorization to set publication level of the resource to '{level}'.");
        }
    }

    private void EnsureAuthorizedUserCanUpdateEntity(IPublishableOwnedResource entity)
    {
        var resourceOwnerIdentifier = entity.OwnerIdentifier;

        EnsureUserBelongsToPublisher(resourceOwnerIdentifier);

        var userBusinessRole = _userContextService.GetUserBusinessRole();

        if (userBusinessRole is BusinessRole.Submitter)
        {
            EnsureAuthorizedSubmitterCanUpdateDeletePublishableEntity(entity);
        }
    }

    private static void EnsureAuthorizedSubmitterCanUpdateDeletePublishableEntity(IPublishableOwnedResource entity)
    {
        var isEntityEditable = entity.RegistrationStatus is RegistrationStatus.Incomplete or RegistrationStatus.Candidate;

        if (!isEntityEditable)
        {
            throw new ForbiddenException($"No authorization to update or delete the resource " +
                $"due to its registration status '{entity.RegistrationStatus}'.");
        }
    }

    // The conditions are built with the property names of the concrete type, so that query providers
    // (e.g. Entity Framework) can translate them in the same way as a lambda written on the concrete type.

    // x => x.PublicationLevel == PublicationLevel.Public
    private static Expression<Func<T, bool>> CreatePublicCondition<T>(Expression<Func<T, string>> ownerIdentifierSelector)
    {
        var parameter = ownerIdentifierSelector.Parameters[0];

        var isPublic = CreatePublicationLevelEqualsExpression(parameter, PublicationLevel.Public);

        return Expression.Lambda<Func<T, bool>>(isPublic, parameter);
    }

    // x => x.PublicationLevel == PublicationLevel.Public ||
    //     (x.PublicationLevel == PublicationLevel.Internal && userAgencies.Contains(ownerIdentifier))
    private static Expression<Func<T, bool>> CreatePublicOrInternalOfUserAgenciesCondition<T>(
        Expression<Func<T, string>> ownerIdentifierSelector,
        IReadOnlyList<string> userAgencies)
    {
        var parameter = ownerIdentifierSelector.Parameters[0];

        // Captured in a closure so that the list is sent as a query parameter and not as a constant.
        Expression<Func<IEnumerable<string>>> userAgenciesAccessor = () => userAgencies;

        var isPublic = CreatePublicationLevelEqualsExpression(parameter, PublicationLevel.Public);
        var isInternal = CreatePublicationLevelEqualsExpression(parameter, PublicationLevel.Internal);

        var ownerBelongsToUserAgencies = Expression.Call(
            typeof(Enumerable),
            nameof(Enumerable.Contains),
            [typeof(string)],
            userAgenciesAccessor.Body,
            ownerIdentifierSelector.Body);

        var condition = Expression.OrElse(isPublic, Expression.AndAlso(isInternal, ownerBelongsToUserAgencies));

        return Expression.Lambda<Func<T, bool>>(condition, parameter);
    }

    private static BinaryExpression CreatePublicationLevelEqualsExpression(ParameterExpression parameter, PublicationLevel level) =>
        Expression.Equal(
            Expression.Property(parameter, nameof(IPublishableOwnedResource.PublicationLevel)),
            Expression.Constant(level));
}
