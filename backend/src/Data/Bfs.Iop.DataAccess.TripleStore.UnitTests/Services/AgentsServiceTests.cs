using AwesomeAssertions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.TripleStore.Services;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using NSubstitute;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.UnitTests.Services;

[TestFixture(TestOf = typeof(AgentsService))]
internal sealed class AgentsServiceTests
{
    [Test]
    public async Task Given_user_without_allowed_role_When_DeleteAgent_Then_throws_ForbiddenException()
    {
        // Arrange
        var store = Substitute.For<IStore>();
        var resourceAuthorizationService = Substitute.For<IResourceAuthorizationService>();
        resourceAuthorizationService
            .When(x => x.EnsureUserHasRoleToDeleteResources(Arg.Any<IEnumerable<BusinessRole>>()))
            .Do(_ => throw new ForbiddenException("Business role does not allow the operation."));

        var subject = new AgentsService(store, resourceAuthorizationService, Substitute.For<IUserContextService>());

        // Act
        var action = () => subject.DeleteAgent(Guid.NewGuid());

        // Assert
        await action.Should().ThrowExactlyAsync<ForbiddenException>();
        store.DidNotReceiveWithAnyArgs().RemoveModel(Arg.Any<Uri>());
    }

    [Test]
    public async Task Given_user_with_allowed_role_When_DeleteAgent_Then_model_is_removed()
    {
        // Arrange
        var store = Substitute.For<IStore>();
        var resourceAuthorizationService = Substitute.For<IResourceAuthorizationService>();

        var subject = new AgentsService(store, resourceAuthorizationService, Substitute.For<IUserContextService>());

        // Act
        await subject.DeleteAgent(Guid.NewGuid());

        // Assert
        resourceAuthorizationService.Received(1).EnsureUserHasRoleToDeleteResources(
            Arg.Is<IEnumerable<BusinessRole>>(x => x.SequenceEqual(new[] { BusinessRole.InteroperabilityService })));
        store.Received(1).RemoveModel(Arg.Any<Uri>());
    }
}
