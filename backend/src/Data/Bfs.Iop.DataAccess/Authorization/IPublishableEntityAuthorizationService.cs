using Bfs.Iop.DataAccess.Abstractions;
using System.Linq.Expressions;

namespace Bfs.Iop.DataAccess.Authorization;

internal interface IPublishableEntityAuthorizationService : IEntityAuthorizationService
{
    IQueryable<T> AppendUserReadAuthorizationCondition<T>(
        IQueryable<T> query,
        Expression<Func<T, string>> ownerIdentifierSelector) where T : IPublishableOwnedResource;

    void EnsureUserCanReadPublishableEntity(IPublishableOwnedResource entity);

    void EnsureRegistrationStatusProposalCanBeUpdated(IPublishableOwnedResource entity, RegistrationStatus? proposal);

    void EnsureRegistrationStatusCanBeUpdated(IPublishableOwnedResource entity, RegistrationStatus status);

    void EnsurePublicationLevelProposalCanBeUpdated(IPublishableOwnedResource entity, PublicationLevel? proposal);

    void EnsurePublicationLevelCanBeUpdated(IPublishableOwnedResource entity, PublicationLevel level);
}
