using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using NSubstitute;

namespace Bfs.Iop.DataAccess.UnitTests.Authorization;

[TestFixture(TestOf = typeof(AuthorizedResourceServiceBase<>))]
internal sealed class AuthorizedResourceServiceBaseTests
{
    private IResourceAuthorizationService _resourceAuthorizationService = null!;
    private TestAuthorizedResourceService _subject = null!;

    [SetUp]
    public void SetUp()
    {
        _resourceAuthorizationService = Substitute.For<IResourceAuthorizationService>();
        _subject = new TestAuthorizedResourceService(_resourceAuthorizationService, Substitute.For<IUserContextService>());
    }

    [Test]
    public async Task Given_entity_not_found_When_GetUserAllowActionInfo_Then_all_actions_denied()
    {
        // Arrange
        _subject.EntityToReturn = null;

        // Act
        var result = (await _subject.GetUserAllowActionInfo(Guid.NewGuid())).ToList();

        // Assert
        using (new AssertionScope())
        {
            result.Should().HaveCount(3);
            result.Should().OnlyContain(x => !x.Value);
            result.Select(x => x.ActionType).Should().BeEquivalentTo(
                [AllowActionType.Read, AllowActionType.Edit, AllowActionType.Delete]);
        }
    }

    [Test]
    public async Task Given_update_not_allowed_When_GetUserAllowActionInfo_Then_read_allowed_and_edit_denied()
    {
        // Arrange
        _resourceAuthorizationService
            .When(x => x.EnsureUserCanUpdateResource(Arg.Any<IAuthorizableResource>(), Arg.Any<IEnumerable<BusinessRole>>()))
            .Do(_ => throw new ForbiddenException("forbidden"));

        // Act
        var result = (await _subject.GetUserAllowActionInfo(Guid.NewGuid())).ToList();

        // Assert
        using (new AssertionScope())
        {
            result.Single(x => x.ActionType == AllowActionType.Read).Value.Should().BeTrue();
            result.Single(x => x.ActionType == AllowActionType.Edit).Value.Should().BeFalse();
            result.Single(x => x.ActionType == AllowActionType.Delete).Value.Should().BeTrue();
        }
    }

    [Test]
    public async Task Given_all_allowed_When_GetUserAllowActionInfo_Then_all_actions_allowed()
    {
        // Arrange

        // Act
        var result = await _subject.GetUserAllowActionInfo(Guid.NewGuid());

        // Assert
        result.Should().OnlyContain(x => x.Value);
    }

    [Test]
    public async Task Given_cancellation_token_When_GetUserAllowActionInfo_Then_token_is_passed_to_entity_loading()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        // Act
        await _subject.GetUserAllowActionInfo(Guid.NewGuid(), cancellationTokenSource.Token);

        // Assert
        _subject.ReceivedCancellationToken.Should().Be(cancellationTokenSource.Token);
    }

    [Test]
    public async Task Given_user_can_create_When_GetUserAllowCreateInfo_Then_create_allowed()
    {
        // Arrange

        // Act
        var result = await _subject.GetUserAllowCreateInfo();

        // Assert
        using (new AssertionScope())
        {
            result.ActionType.Should().Be(AllowActionType.Create);
            result.Value.Should().BeTrue();
        }
    }

    [Test]
    public async Task Given_user_cannot_create_When_GetUserAllowCreateInfo_Then_create_denied_with_message_code()
    {
        // Arrange
        _resourceAuthorizationService
            .When(x => x.EnsureUserHasRoleToCreateResources(Arg.Any<IEnumerable<BusinessRole>>()))
            .Do(_ => throw new ForbiddenException("forbidden"));

        // Act
        var result = await _subject.GetUserAllowCreateInfo();

        // Assert
        using (new AssertionScope())
        {
            result.Value.Should().BeFalse();
            result.Message.Should().Be("forbidden");
            result.MessageDetailsCode.Should().Be((int)AllowActionMessageCode.UserHasNotEnoughRights);
        }
    }

    internal sealed class TestResource : IAuthorizableResource
    { }

    private sealed class TestAuthorizedResourceService(
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService)
        : AuthorizedResourceServiceBase<TestResource>(resourceAuthorizationService, userContextService)
    {
        public TestResource? EntityToReturn { get; set; } = new();

        public CancellationToken ReceivedCancellationToken { get; private set; }

        protected override Task<TestResource> GetEnsuredResourceForAuthorization(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            ReceivedCancellationToken = cancellationToken;

            return EntityToReturn is null
                ? throw new NotFoundException("No resource has been found.")
                : Task.FromResult(EntityToReturn);
        }
    }
}
