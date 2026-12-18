using Bfs.Iop.DataAccess.Abstractions;
using System.Linq.Expressions;

namespace Bfs.Iop.DataAccess.Authorization;

internal interface IPublishableEntityAuthorizationService : IEntityAuthorizationService
{
    IQueryable<T> AppendUserReadAuthorizationCondition<T>(
        IQueryable<T> query,
        Expression<Func<T, string>> ownerIdentifierSelector) where T : IPublishableResource;

    void EnsureUserCanReadPublishableEntity(IPublishableResource entity);

    void EnsureRegistrationStatusProposalCanBeUpdated(IPublishableResource entity, RegistrationStatus? proposal);

    void EnsureRegistrationStatusCanBeUpdated(IPublishableResource entity, RegistrationStatus status);

    void EnsurePublicationLevelProposalCanBeUpdated(IPublishableResource entity, PublicationLevel? proposal);

    void EnsurePublicationLevelCanBeUpdated(IPublishableResource entity, PublicationLevel level);
}
