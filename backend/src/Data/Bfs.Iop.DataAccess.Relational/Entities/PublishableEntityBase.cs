using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Authorization;

namespace Bfs.Iop.DataAccess.Relational.Entities;

internal abstract class PublishableEntityBase : EntityBase, IMainEntity, IOwnedEntity, IPublishableOwnedResource
{
    public PublicationLevel PublicationLevel { get; set; } = PublicationLevel.Internal;

    public PublicationLevel? PublicationLevelProposal { get; set; }

    public Guid? PublisherId { get; set; }

    public Agent? Publisher { get; set; }

    public string? ExternalPublisherIdentifier { get; set; }

    public MultiLanguage? ExternalPublisherName { get; set; }

    public RegistrationStatus RegistrationStatus { get; set; } = RegistrationStatus.Incomplete;

    public RegistrationStatus? RegistrationStatusProposal { get; set; }

    public Agent Tenant { get; set; } = null!;

    public Guid TenantId { get; set; }
}