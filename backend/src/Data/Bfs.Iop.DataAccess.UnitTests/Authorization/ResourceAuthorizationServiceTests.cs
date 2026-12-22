using AwesomeAssertions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.UnitTests.Helpers;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Helpers;
using System.Security.Claims;

namespace Bfs.Iop.DataAccess.UnitTests.Authorization;

[TestFixture(TestOf = typeof(ResourceAuthorizationService))]
internal sealed class ResourceAuthorizationServiceTests
{
    private readonly IEnumerable<BusinessRole> _allowedBusinessRoles =
        [
        BusinessRole.Submitter,
        BusinessRole.LocalDataSteward,
        BusinessRole.InteroperabilityService,
        BusinessRole.SwissDataSteward
        ];

    [TestCase(IopClaimsHelper.Roles.BusinessRoles.StewardshipOrganizationViewer, false)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.Submitter, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.LocalDataSteward, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.InteroperabilityService, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.SwissDataSteward, true)]
    public void Given_user_with_BusinessRole_When_EnsureUserHasRoleToCreateEntities_Then_expected(
        string userBusinessRole,
        bool isAuthorizedExpected)
    {
        // Arrange
        var claims = new Claim[]
        {
            new(IopClaimsHelper.ClaimTypes.RoleClaimType, userBusinessRole)
        };

        var subject = new ResourceAuthorizationService(TestHelper.CreateFakeUserContextService(claims));

        // Act
        var action = () => subject.EnsureUserHasRoleToCreateResources(_allowedBusinessRoles);

        // Assert
        if (isAuthorizedExpected)
        {
            action.Should().NotThrow();
        }
        else
        {
            action.Should().ThrowExactly<ForbiddenException>();
        }
    }

    [TestCase(IopClaimsHelper.Roles.BusinessRoles.StewardshipOrganizationViewer, false)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.Submitter, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.LocalDataSteward, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.InteroperabilityService, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.SwissDataSteward, true)]
    public void Given_user_with_BusinessRole_When_EnsureUserHasRoleToUpdateEntities_Then_expected(
        string userBusinessRole,
        bool isAuthorizedExpected)
    {
        // Arrange
        var claims = new Claim[]
        {
            new(IopClaimsHelper.ClaimTypes.RoleClaimType, userBusinessRole)
        };

        var subject = new ResourceAuthorizationService(TestHelper.CreateFakeUserContextService(claims));

        // Act
        var action = () => subject.EnsureUserHasRoleToUpdateResources(_allowedBusinessRoles);

        // Assert
        if (isAuthorizedExpected)
        {
            action.Should().NotThrow();
        }
        else
        {
            action.Should().ThrowExactly<ForbiddenException>();
        }
    }

    [TestCase(IopClaimsHelper.Roles.BusinessRoles.StewardshipOrganizationViewer, false)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.Submitter, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.LocalDataSteward, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.InteroperabilityService, true)]
    [TestCase(IopClaimsHelper.Roles.BusinessRoles.SwissDataSteward, true)]
    public void Given_user_with_BusinessRole_When_EnsureUserHasRoleToDeleteEntities_Then_expected(
        string userBusinessRole,
        bool isAuthorizedExpected)
    {
        // Arrange
        var claims = new Claim[]
        {
            new(IopClaimsHelper.ClaimTypes.RoleClaimType, userBusinessRole)
        };

        var subject = new ResourceAuthorizationService(TestHelper.CreateFakeUserContextService(claims));

        // Act
        var action = () => subject.EnsureUserHasRoleToDeleteResources(_allowedBusinessRoles);

        // Assert
        if (isAuthorizedExpected)
        {
            action.Should().NotThrow();
        }
        else
        {
            action.Should().ThrowExactly<ForbiddenException>();
        }
    }
}
