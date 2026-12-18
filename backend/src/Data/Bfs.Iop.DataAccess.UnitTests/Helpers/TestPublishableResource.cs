using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Authorization;

namespace Bfs.Iop.DataAccess.UnitTests.Helpers;

internal sealed class TestPublishableResource : IPublishableOwnedResource
{
    public const string DefaultOwnerIdentifier = "test_agency";

    public string OwnerIdentifier { get; set; } = DefaultOwnerIdentifier;

    public PublicationLevel PublicationLevel { get; set; } = PublicationLevel.Internal;

    public PublicationLevel? PublicationLevelProposal { get; set; }

    public RegistrationStatus RegistrationStatus { get; set; } = RegistrationStatus.Incomplete;

    public RegistrationStatus? RegistrationStatusProposal { get; set; }
}
