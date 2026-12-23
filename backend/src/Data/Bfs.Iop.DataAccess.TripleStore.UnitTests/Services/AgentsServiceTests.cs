using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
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
        var id = Guid.NewGuid();
        var store = CreateStoreContainingAgent(id);
        var resourceAuthorizationService = Substitute.For<IResourceAuthorizationService>();
        resourceAuthorizationService
            .When(x => x.EnsureUserCanDeleteResource(Arg.Any<IAuthorizableResource>(), Arg.Any<IEnumerable<BusinessRole>>()))
            .Do(_ => throw new ForbiddenException("Business role does not allow the operation."));

        var subject = new AgentsService(store, resourceAuthorizationService, Substitute.For<IUserContextService>());

        // Act
        var action = () => subject.DeleteAgent(id);

        // Assert
        await action.Should().ThrowExactlyAsync<ForbiddenException>();
        store.DidNotReceiveWithAnyArgs().RemoveModel(Arg.Any<Uri>());
    }

    [Test]
    public async Task Given_user_with_allowed_role_When_DeleteAgent_Then_model_is_removed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var store = CreateStoreContainingAgent(id);
        var resourceAuthorizationService = Substitute.For<IResourceAuthorizationService>();

        var subject = new AgentsService(store, resourceAuthorizationService, Substitute.For<IUserContextService>());

        // Act
        await subject.DeleteAgent(id);

        // Assert
        using (new AssertionScope())
        {
            resourceAuthorizationService.Received(1).EnsureUserCanDeleteResource(
                Arg.Is<IAuthorizableResource>(x => x is Agent),
                Arg.Is<IEnumerable<BusinessRole>>(x => x.SequenceEqual(new[] { BusinessRole.InteroperabilityService })));
            store.Received(1).RemoveModel(Arg.Any<Uri>());
        }
    }

    private static IStore CreateStoreContainingAgent(Guid id)
    {
        var uri = UriHelper.CreateUriForResource<Agent>(id);
        var model = Substitute.For<IModel>();
        model.Uri.Returns(uri);
        model.ContainsResource(Arg.Any<Uri>(), Arg.Any<ITransaction>()).Returns(true);
        model.GetResource<Agent>(Arg.Any<Uri>(), Arg.Any<ITransaction>()).Returns(new Agent(uri) { Model = model });

        var store = Substitute.For<IStore>();
        store.GetModel(Arg.Any<Uri>()).Returns(model);

        return store;
    }
}