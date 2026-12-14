using AwesomeAssertions;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.TripleStore.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.UnitTests.Mappings;

[TestFixture]
public class VCardMappingExtensionsTests
{
    private static readonly UriRef TestUri = new("urn:test:vcard:1");

    [Test]
    public void Given_ModelWithEmailAndTelephone_When_MapFromVCardModel_Then_ScalarPropertiesAreCopied()
    {
        // Arrange
        var vCard = CreateVCard();
        var model = new VCardModel
        {
            HasEmail = "info@example.ch",
            HasTelephone = "+41 58 000 00 00"
        };

        // Act
        vCard.MapFromVCardModel(model);

        // Assert
        vCard.HasEmail.Should().Be("info@example.ch");
        vCard.HasTelephone.Should().Be("+41 58 000 00 00");
    }

    [Test]
    public void Given_ModelWithoutTelephone_When_MapFromVCardModel_Then_TelephoneIsNull()
    {
        // Arrange
        var vCard = CreateVCard();
        var model = new VCardModel { HasEmail = "info@example.ch" };

        // Act
        vCard.MapFromVCardModel(model);

        // Assert
        vCard.HasTelephone.Should().BeNull();
    }

    [Test]
    public void Given_ModelWithFnInTwoLanguages_When_MapFromVCardModel_Then_FnContainsBothTranslations()
    {
        // Arrange
        var vCard = CreateVCard();
        var model = new VCardModel
        {
            HasEmail = "info@example.ch",
            Fn = new MultiLanguageModel { De = "Kontakt", Fr = "Contact" }
        };

        // Act
        vCard.MapFromVCardModel(model);

        // Assert
        vCard.Fn.Count.Should().Be(2);
    }

    [Test]
    public void Given_ModelWithoutNote_When_MapFromVCardModel_Then_NoteIsEmpty()
    {
        // Arrange
        var vCard = CreateVCard();
        var model = new VCardModel { HasEmail = "info@example.ch" };

        // Act
        vCard.MapFromVCardModel(model);

        // Assert
        vCard.Note.Count.Should().Be(0);
    }

    [Test]
    public void Given_NullModel_When_MapFromVCardModel_Then_ThrowsArgumentNullException()
    {
        // Arrange
        var vCard = CreateVCard();
        VCardModel model = null!;

        // Act
        var act = () => vCard.MapFromVCardModel(model);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    private static VCard CreateVCard() => new(TestUri);
}
