using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.UnitTests.Extensions;

[TestFixture]
public class MainResourceExtensionsTests
{
    private static readonly UriRef AgentUri = new("urn:test:agent:00000000-0000-0000-0000-000000000001");

    [Test]
    public void Given_AgentWithContactPoint_When_GetResourceProperties_Then_ContainsContactPoint()
    {
        // Arrange
        var vCard = new VCard(new UriRef("urn:test:vcard:1"));
        var agent = new Agent(AgentUri) { ContactPoint = vCard };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        result.Should().ContainSingle(x => ReferenceEquals(x, vCard));
    }

    [Test]
    public void Given_AgentWithTwoAdmsIdentifiers_When_GetResourceProperties_Then_ContainsBothIdentifiers()
    {
        // Arrange
        var identifier1 = new AdmsIdentifier(new UriRef("urn:test:identifier:1"));
        var identifier2 = new AdmsIdentifier(new UriRef("urn:test:identifier:2"));
        var agent = new Agent(AgentUri)
        {
            ContactPoint = new VCard(new UriRef("urn:test:vcard:1")),
            AdmsIdentifiers = [identifier1, identifier2]
        };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        using var scope = new AssertionScope();
        result.Should().Contain(x => ReferenceEquals(x, identifier1));
        result.Should().Contain(x => ReferenceEquals(x, identifier2));
    }

    [Test]
    public void Given_AgentWithContactPointAndTwoIdentifiers_When_GetResourceProperties_Then_ReturnsThreeResources()
    {
        // Arrange
        var vCard = new VCard(new UriRef("urn:test:vcard:1"));
        var identifier1 = new AdmsIdentifier(new UriRef("urn:test:identifier:1"));
        var identifier2 = new AdmsIdentifier(new UriRef("urn:test:identifier:2"));
        var agent = new Agent(AgentUri)
        {
            ContactPoint = vCard,
            AdmsIdentifiers = [identifier1, identifier2]
        };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        using var scope = new AssertionScope();
        result.Should().HaveCount(3);
        result.Should().Contain(x => ReferenceEquals(x, vCard), "the ContactPoint must be found");
        result.Should().Contain(x => ReferenceEquals(x, identifier1), "the first AdmsIdentifiers item must be found");
        result.Should().Contain(x => ReferenceEquals(x, identifier2), "the second AdmsIdentifiers item must be found");
    }

    [Test]
    public void Given_AgentWithUriRefAndStringCollections_When_GetResourceProperties_Then_TheyAreNotReturned()
    {
        // Arrange
        var agent = new Agent(AgentUri)
        {
            ContactPoint = new VCard(new UriRef("urn:test:vcard:1")),
            AdmsIdentifiers = [],
            Images = [new UriRef("urn:test:image:1")],
            Spatial = ["CH"],
            SpatialCH = [new UriRef("urn:test:spatial:1")]
        };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        result.Should().ContainSingle();
    }

    [Test]
    public void Given_AgentWithSameIdentifierTwice_When_GetResourceProperties_Then_ItIsReturnedOnce()
    {
        // Arrange
        var identifier = new AdmsIdentifier(new UriRef("urn:test:identifier:1"));
        var agent = new Agent(AgentUri)
        {
            ContactPoint = new VCard(new UriRef("urn:test:vcard:1")),
            AdmsIdentifiers = [identifier, identifier]
        };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        result.Count(x => ReferenceEquals(x, identifier)).Should().Be(1);
    }

    [Test]
    public void Given_AgentWithContactPointAddress_When_GetResourceProperties_Then_ContainsNestedAddress()
    {
        // Arrange
        var address = new VCardAddress(new UriRef("urn:test:address:1"));
        var vCard = new VCard(new UriRef("urn:test:vcard:1")) { HasAddress = address };
        var agent = new Agent(AgentUri) { ContactPoint = vCard };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        using var scope = new AssertionScope();
        result.Should().HaveCount(2);
        result.Should().Contain(x => ReferenceEquals(x, address));
    }

    [Test]
    public void Given_AgentWithContactPointAddress_When_GetResourceProperties_Then_AddressIsReturnedBeforeContactPoint()
    {
        // Arrange
        var address = new VCardAddress(new UriRef("urn:test:address:1"));
        var vCard = new VCard(new UriRef("urn:test:vcard:1")) { HasAddress = address };
        var agent = new Agent(AgentUri) { ContactPoint = vCard };

        // Act
        var result = agent.GetResourceProperties().ToList();

        // Assert
        using var scope = new AssertionScope();
        result.Should().HaveCount(2);
        ReferenceEquals(result[0], address).Should().BeTrue();
        ReferenceEquals(result[1], vCard).Should().BeTrue();
    }

    [Test]
    public void Given_NullResource_When_GetResourceProperties_Then_ThrowsArgumentNullException()
    {
        // Arrange
        Agent agent = null!;

        // Act
        var act = () => agent.GetResourceProperties();

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}
