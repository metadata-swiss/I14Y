using Bfs.Iop.DataAccess.Abstractions;

namespace Bfs.Iop.DataAccess.Authorization;

/// <summary>
/// Owned resource that has a publication level and a registration status.
/// </summary>
internal interface IPublishableOwnedResource : IOwnedResource
{
    PublicationLevel PublicationLevel { get; }

    PublicationLevel? PublicationLevelProposal { get; }

    RegistrationStatus RegistrationStatus { get; }

    RegistrationStatus? RegistrationStatusProposal { get; }
}
